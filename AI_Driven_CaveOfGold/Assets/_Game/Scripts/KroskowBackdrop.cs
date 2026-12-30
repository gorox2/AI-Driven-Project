using UnityEngine;
using UnityEngine.Rendering;

namespace CaveOfGold
{
    [DisallowMultipleComponent]
    public sealed class KroskowBackdrop : MonoBehaviour
    {
        public const float NearSpeed = .6f;
        public const float MiddleSpeed = .3f;
        public const float FarSpeed = .1f;

        [SerializeField] private Camera view;
        [SerializeField] private Transform near;
        [SerializeField] private Transform middle;
        [SerializeField] private Transform far;
        [SerializeField] private Vector3 origin;

        private void OnEnable() => RenderPipelineManager.beginCameraRendering += Align;
        private void OnDisable() => RenderPipelineManager.beginCameraRendering -= Align;

        private void Align(ScriptableRenderContext context, Camera camera)
        {
            if (camera != view) return;
            Vector3 travel = camera.transform.position - origin;
            // Screen travel is camera travel minus the layer's world offset.
            near.localPosition = new Vector3(travel.x * (1f - NearSpeed), travel.y * .1f, 0);
            middle.localPosition = new Vector3(travel.x * (1f - MiddleSpeed), travel.y * .2f, 0);
            far.localPosition = new Vector3(travel.x * (1f - FarSpeed), travel.y * .3f, 0);
        }
    }
}
