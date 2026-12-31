using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace CaveOfGold.Combat
{
    // One scene-local pool. All particle positions are world-space, including during swings.
    internal sealed class CombatEffects : MonoBehaviour
    {
        internal enum Weapon { Python, Mp5, Rifle, Minigun }
        private enum Mask { Soft, Streak, Spark, Smoke }
        private enum Surface { Masonry, Metal, Wood, Glass, Ground, Generic, Blood }

        private static CombatEffects instance;
        private readonly List<ParticleSystem> pools = new();
        private readonly Dictionary<Collider, Surface> surfaces = new();
        private readonly Light[] lights = new Light[2];
        private readonly float[] lightEnds = new float[2];
        private readonly List<LineRenderer> lines = new();
        private Material lineMaterial;
        private Sprite glint;
        private Sprite anchorGlow;
        private readonly List<Material> particleMaterials = new();
        private const int EffectOrder = 100;
        private Vector3 viewOffset;
        internal static bool Available => instance && !instance.stopped;
        private TokenHealth player;
        private int nextLight;
        private bool stopped;

        internal static void Install(PlayerWeapons weapons)
        {
            if (Application.isPlaying && !instance)
                weapons.gameObject.AddComponent<CombatEffects>();
        }

        private void Awake()
        {
            instance = this;
            player = GetComponent<TokenHealth>();
            // Kroskow's bridge extends in front of the collision plane. Translate
            // along the orthographic view ray so the projected endpoints stay exact.
            var camera = Camera.main;
            if (camera && camera.orthographic) viewOffset = -camera.transform.forward * 2.25f;
            if (player) player.HealthReset += ResetEffects;
            Menu.GameMenu.DefeatStarted += StopEffects;
            Menu.GameMenu.VictoryStarted += StopEffects;

            // Sprites/Default is already included by the project. Its transparent pass
            // supports vertex colors and depth testing in URP without a new shader.
            var shader = Shader.Find("Sprites/Default");
            lineMaterial = new Material(shader) { mainTexture = Texture2D.whiteTexture };
            foreach (Mask mask in System.Enum.GetValues(typeof(Mask)))
                pools.Add(CreatePool(mask, shader));

            for (int i = 0; i < lights.Length; i++)
            {
                var light = new GameObject("Muzzle light").AddComponent<Light>();
                light.transform.SetParent(transform, false);
                light.type = LightType.Point;
                light.shadows = LightShadows.None;
                light.color = new Color(1f, .69f, .32f);
                light.enabled = false;
                lights[i] = light;
            }
        }

        private void OnDestroy()
        {
            Menu.GameMenu.DefeatStarted -= StopEffects;
            Menu.GameMenu.VictoryStarted -= StopEffects;
            if (player) player.HealthReset -= ResetEffects;
            foreach (var material in particleMaterials)
            {
                Destroy(material.mainTexture);
                Destroy(material);
            }
            if (glint)
            {
                Destroy(glint.texture);
                Destroy(glint);
            }
            if (anchorGlow) Destroy(anchorGlow);
            Destroy(lineMaterial);
            if (instance == this) instance = null;
        }

        private void StopEffects()
        {
            stopped = true;
            foreach (var line in lines)
                if (line) line.enabled = false;
            foreach (var pool in pools) if (pool) pool.Clear();
            foreach (var light in lights) if (light) light.enabled = false;
        }

        private void ResetEffects()
        {
            StopEffects();
            stopped = false;
        }

        private void LateUpdate()
        {
            for (int i = 0; i < lights.Length; i++)
                if (lights[i].enabled && Time.time >= lightEnds[i]) lights[i].enabled = false;
        }

        private ParticleSystem CreatePool(Mask mask, Shader shader)
        {
            var obj = new GameObject("FX " + mask);
            obj.transform.SetParent(transform, false);
            var system = obj.AddComponent<ParticleSystem>();
            system.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = system.main;
            main.playOnAwake = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 96;
            main.startSize3D = true;
            main.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;
            var emission = system.emission;
            emission.enabled = false;
            var shape = system.shape;
            shape.enabled = false;
            var fade = system.colorOverLifetime;
            fade.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) },
                new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(.8f, .3f), new GradientAlphaKey(0, 1) });
            fade.color = gradient;
            var renderer = obj.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = new Material(shader) { mainTexture = MakeMask(mask) };
            particleMaterials.Add(renderer.sharedMaterial);
            renderer.sortingOrder = EffectOrder + 1;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.alignment = ParticleSystemRenderSpace.View;
            system.Play(false);
            return system;
        }

        private static Texture2D MakeMask(Mask mask)
        {
            const int size = 128;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                name = "FX " + mask, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear
            };
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float u = (x + .5f) / 64f - 1f;
                float v = (y + .5f) / 64f - 1f;
                float alpha = Mathf.Clamp01(1 - u * u - v * v);
                if (mask == Mask.Spark) alpha = Mathf.Clamp01(1 - Mathf.Abs(u) - Mathf.Abs(v));
                if (mask == Mask.Streak) alpha *= Mathf.Clamp01(1 - Mathf.Abs(v)) * (.65f + .35f * u);
                if (mask == Mask.Smoke) alpha *= .5f + .5f * Mathf.PerlinNoise(u * 3 + 5, v * 3 + 5);
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)(255 * alpha * alpha));
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return texture;
        }

        private void Emit(Mask mask, Vector3 point, Vector3 velocity, Color color, float size,
            float lifetime, float aspect = 1f, float angle = 0f)
        {
            var particle = new ParticleSystem.EmitParams
            {
                position = point + viewOffset, velocity = velocity, startColor = color, startLifetime = lifetime,
                startSize3D = new Vector3(size, size * aspect, size), rotation = angle
            };
            pools[(int)mask].Emit(particle, 1);
        }

        internal static void PrepareLine(LineRenderer line)
        {
            if (!instance || !line) return;
            instance.lines.Add(line);
            line.sharedMaterial = instance.lineMaterial;
            line.sortingOrder = EffectOrder;
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.receiveShadows = false;
            line.widthCurve = AnimationCurve.Constant(0, 1, 1);
        }

        internal static MeshRenderer PickupMesh(GameObject marker)
        {
            foreach (var mesh in marker.GetComponentsInChildren<MeshRenderer>())
                if (mesh.enabled && !mesh.GetComponent<TextMesh>()) return mesh;
            return null;
        }

        internal static SpriteRenderer PickupGlint(Transform parent)
        {
            if (!instance) return null;
            if (!instance.glint)
            {
                const int size = 128;
                var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
                {
                    name = "Gold glint", filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp
                };
                var pixels = new Color32[size * size];
                for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float u = Mathf.Abs((x + .5f) / 64f - 1f);
                    float v = Mathf.Abs((y + .5f) / 64f - 1f);
                    float radius = Mathf.Sqrt(u * u + v * v);
                    float rays = Mathf.Clamp01(1 - Mathf.Sqrt(u) - Mathf.Sqrt(v));
                    float core = Mathf.Clamp01(1 - radius * 4);
                    float glow = Mathf.Clamp01(1 - radius);
                    float alpha = Mathf.Clamp01(rays * 3 + glow * glow * .36f);
                    pixels[y * size + x] = new Color(1, .68f + .31f * core, .17f + .73f * core, alpha);
                }
                texture.SetPixels32(pixels);
                texture.Apply(false, true);
                instance.glint = Sprite.Create(texture, new Rect(0, 0, size, size), Vector2.one * .5f, size);
            }
            return Symbol(parent, instance.glint, "Pickup glint");
        }

        internal static SpriteRenderer AnchorGlow(Transform parent)
        {
            if (!instance) return null;
            if (!instance.anchorGlow)
            {
                var mask = (Texture2D)instance.particleMaterials[(int)Mask.Soft].mainTexture;
                instance.anchorGlow = Sprite.Create(mask, new Rect(0, 0, mask.width, mask.height),
                    Vector2.one * .5f, mask.width, 0, SpriteMeshType.FullRect);
            }
            return Symbol(parent, instance.anchorGlow, "Anchor glow");
        }

        internal static SpriteRenderer Symbol(Transform parent, Sprite sprite, string name)
        {
            if (!instance || !sprite) return null;
            var symbol = new GameObject(name).AddComponent<SpriteRenderer>();
            symbol.transform.SetParent(parent, false);
            symbol.sprite = sprite;
            symbol.sortingOrder = EffectOrder + 2;
            symbol.enabled = false;
            return symbol;
        }

        internal static void ShowSymbol(SpriteRenderer symbol, Vector3 position, float size, float opacity)
        {
            if (!symbol) return;
            symbol.enabled = Available && opacity > 0;
            if (!symbol.enabled) return;
            symbol.transform.SetPositionAndRotation(position + instance.viewOffset, Camera.main.transform.rotation);
            symbol.transform.localScale = Vector3.one * size;
            symbol.color = new Color(1, 1, 1, opacity);
        }

        internal static void Warning(LineRenderer line, Vector3 start, Vector3 end, float progress, bool boss)
        {
            Vector3 offset = instance ? instance.viewOffset : Vector3.zero;
            line.SetPosition(0, start + offset);
            line.SetPosition(1, end + offset);
            line.widthMultiplier = (boss ? .048f : .024f) * Mathf.Lerp(.75f, 1f, progress);
            line.startColor = line.endColor = new Color(.94f, .06f, .19f, Mathf.Lerp(.35f, .95f, progress));
            line.enabled = (end - start).sqrMagnitude > .0001f && (!instance || !instance.stopped);
        }

        internal static void Trace(LineRenderer line, Weapon weapon, Vector3 start, Vector3 end,
            float elapsed, float duration, float length)
        {
            float distance = Vector3.Distance(start, end);
            if (distance < .001f || elapsed >= duration || (instance && instance.stopped))
            {
                line.enabled = false;
                return;
            }

            float progress = Mathf.Clamp01(elapsed / duration);
            float head = Mathf.Min(distance, length + distance * 1.45f * progress);
            float tail = Mathf.Max(0f, head - length);
            Vector3 direction = (end - start) / distance;
            Vector3 offset = instance ? instance.viewOffset : Vector3.zero;
            line.SetPosition(0, start + direction * tail + offset);
            line.SetPosition(1, start + direction * head + offset);
            Color color = weapon == Weapon.Minigun ? new Color(1, .73f, .27f) :
                weapon == Weapon.Rifle ? new Color(1, .49f, .14f) : new Color(1, .86f, .36f);
            color.a = 1 - progress;
            line.endColor = color;
            color.a *= .12f;
            line.startColor = color;
            line.widthMultiplier = weapon == Weapon.Minigun ? .057f : .035f;
            line.enabled = true;
        }

        internal static void Muzzle(Weapon weapon, Vector3 point, Vector3 direction, bool illuminate)
        {
            if (!instance || instance.stopped) return;
            float size = weapon == Weapon.Python ? .39f : weapon == Weapon.Mp5 ? .24f :
                weapon == Weapon.Rifle ? .32f : .48f;
            float angle = -Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            var orange = new Color(1, .48f, .11f, .8f);
            instance.Emit(Mask.Soft, point, Vector3.zero, orange, size, .06f);
            instance.Emit(Mask.Streak, point + direction * (size * .22f), Vector3.zero,
                new Color(1, .98f, .77f), size * Random.Range(1.1f, 1.6f), .052f, .31f, angle);
            instance.Emit(Mask.Streak, point, Vector3.zero, orange, size, .045f, .25f, angle + Random.Range(-65, 65));
            instance.Emit(Mask.Smoke, point, direction * .35f + Vector3.up * .45f,
                new Color(.72f, .71f, .65f, .22f), size * .86f, .24f);
            if (!illuminate) return;
            int slot = instance.nextLight++ % instance.lights.Length;
            var light = instance.lights[slot];
            light.transform.position = point;
            light.range = size * 4;
            light.intensity = 1.4f;
            light.enabled = true;
            instance.lightEnds[slot] = Time.time + .055f;
        }

        internal static void Impact(Collider collider, Vector3 point, Vector3 direction, bool character = false)
        {
            if (!instance || instance.stopped || !collider) return;
            Surface surface = character ? Surface.Blood : instance.Classify(collider);
            instance.Burst(surface, point, -direction, 1);
        }

        private Surface Classify(Collider collider)
        {
            if (surfaces.TryGetValue(collider, out var surface)) return surface;
            string name = collider.name.ToLowerInvariant();
            if (collider.GetComponentInParent<MinigunBoss>() || collider.GetComponentInParent<ShieldSoldier>()
                || name.Contains("gate") || name.Contains("metal")) surface = Surface.Metal;
            else if (name.Contains("wood") || name.Contains("crate")) surface = Surface.Wood;
            else if (name.Contains("glass") || name.Contains("window")) surface = Surface.Glass;
            else if (name.Contains("wall") || name.Contains("cover") || name.Contains("roof"))
                surface = Surface.Masonry;
            else if (name.Contains("floor") || name.Contains("street") || name.Contains("pavement"))
                surface = Surface.Ground;
            else surface = Surface.Generic;
            surfaces.Add(collider, surface);
            return surface;
        }

        private void Burst(Surface surface, Vector3 point, Vector3 outward, int scale)
        {
            bool metal = surface == Surface.Metal;
            bool blood = surface == Surface.Blood;
            bool chips = surface == Surface.Glass || surface == Surface.Wood;
            Color color = metal ? new Color(1, .71f, .25f) : blood ? new Color(.53f, .065f, .05f) :
                surface == Surface.Glass ? new Color(.76f, .91f, 1) :
                surface == Surface.Wood ? new Color(.67f, .43f, .22f) : new Color(.79f, .72f, .6f, .62f);
            if (!blood)
                Emit(Mask.Smoke, point, outward * .32f + Vector3.up * .4f,
                    new Color(.81f, .77f, .68f, metal ? .19f : .44f), .35f * scale, .32f);
            int count = (metal ? 7 : blood ? 3 : 4) * scale;
            for (int i = 0; i < count; i++)
            {
                Vector3 velocity = (outward + (Vector3)Random.insideUnitCircle) * (metal ? 2.8f : 1.35f);
                float angle = -Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg;
                Emit(metal || chips ? Mask.Spark : Mask.Soft, point, velocity, color,
                    metal ? .16f : blood ? .07f : .12f, Random.Range(.12f, .24f),
                    metal || chips ? .22f : 1, angle);
            }
        }

        internal static void Armor(Vector3 point, bool death)
        {
            if (instance && !instance.stopped)
                instance.Burst(Surface.Metal, point, Vector3.up, death ? 1 : 3);
        }

        internal static void Gold(Vector3 point)
        {
            if (instance && !instance.stopped)
                instance.Emit(Mask.Soft, point, Vector3.up * .25f, new Color32(0xd2, 0xa3, 0x54, 148), .65f, .25f);
        }

        internal static void Landing(Vector3 point)
        {
            if (instance && !instance.stopped)
                instance.Emit(Mask.Smoke, point, Vector3.up * .18f, new Color(.77f, .71f, .6f, .28f), .42f, .26f, .44f);
        }
    }
}
