using System.Linq;
using CaveOfGold.Combat;
using CaveOfGold.Hook;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace CaveOfGold.EditorTools
{
    public sealed class DevelopmentMenu : EditorWindow
    {
        [MenuItem("Tools/Cave of Gold/Development Menu")]
        public static void Open() => GetWindow<DevelopmentMenu>("Cave of Gold");

        private TokenHealth token;
        private PlayerWeapons weapons;
        private HookSwing hook;
        private VisualElement controls;
        private Label status;
        private Toggle smg, grapple, pull;

        public void CreateGUI()
        {
            var root = rootVisualElement;
            root.Clear();
            var panel = new ScrollView();
            root.Add(panel);
            panel.style.paddingLeft = panel.style.paddingRight = 10;
            panel.style.paddingTop = 8;
            status = new Label();
            panel.Add(status);
            controls = new VisualElement();
            panel.Add(controls);
            Refresh();
            root.schedule.Execute(Refresh).Every(250);
        }

        private void Refresh()
        {
            if (!EditorApplication.isPlaying || !token || !token.isActiveAndEnabled)
            {
                token = EditorApplication.isPlaying ? FindFirstObjectByType<TokenHealth>() : null;
                controls.Clear();
                if (token && token.TryGetComponent(out weapons) && token.TryGetComponent(out hook))
                    Bind();
            }

            bool ready = token && weapons && hook && weapons.isActiveAndEnabled && hook.isActiveAndEnabled;
            status.text = !token ? "Enter Play Mode in a gameplay scene."
                : ready ? "Play Mode only  •  Unlocks" : "Waiting for player controls…";
            controls.SetEnabled(ready);
            if (!ready) return;
            smg.SetValueWithoutNotify(weapons.EditorSmg);
            grapple.SetValueWithoutNotify(hook.EditorHook);
            pull.SetValueWithoutNotify(hook.EditorEnemyPull);
        }

        private void Bind()
        {
            smg = new Toggle("SMG");
            grapple = new Toggle("Hook");
            pull = new Toggle("Enemy pull");
            smg.RegisterValueChangedCallback(e => weapons.EditorSmg = e.newValue);
            grapple.RegisterValueChangedCallback(e => hook.EditorHook = e.newValue);
            pull.RegisterValueChangedCallback(e => hook.EditorEnemyPull = e.newValue);
            controls.Add(smg);
            controls.Add(grapple);
            controls.Add(pull);
            controls.Add(new HelpBox("Enemy pull requires the hook. Starting at a checkpoint keeps your unlocks and resets its encounter.", HelpBoxMessageType.Info));
            controls.Add(new Label("Start at"));
            controls.Add(new Button(() => token.StartAtCheckpoint(null)) { text = "Initial spawn" });
            foreach (var zone in FindObjectsByType<RetryZone>(FindObjectsSortMode.None)
                .Where(z => z.IsStartPoint && z.gameObject.scene == token.gameObject.scene)
                .OrderBy(z => z.transform.position.x))
            {
                controls.Add(new Button(() => token.StartAtCheckpoint(zone))
                    { text = $"{zone.name}   (X {zone.transform.position.x:0.##})" });
            }
        }
    }
}
