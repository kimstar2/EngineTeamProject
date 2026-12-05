using _TevLib.ServiceLocatorSystem;
using Members.KJY.Scripts.Core.Services;
using UnityEngine;

namespace Members.JJW._01.Code
{
    [DefaultExecutionOrder(100)]
    [RequireComponent(typeof(ParticleSystem))]
    public class RainViewportJJW : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float dropsPerUnit = 9f;

        private Camera _mapCamera;
        private ParticleSystem _rain;
        private ParticleSystemRenderer _renderer;
        private Vector2 _viewportSize;
        private float _prefabStartLifetime;
        private IMapManager _mapManager;
        private bool _audible;

        private void Awake()
        {
            _mapCamera = GetComponentInParent<Camera>();
            _rain = GetComponent<ParticleSystem>();
            _renderer = GetComponent<ParticleSystemRenderer>();
            _prefabStartLifetime = _rain.main.startLifetime.constant;
        }

        private void LateUpdate()
        {
            bool hasMapView = _mapCamera != null && _mapCamera.enabled && _mapCamera.targetTexture != null;
            SetAudible(hasMapView);
            _renderer.forceRenderingOff = !hasMapView;
            if (!hasMapView)
                return;

            float height = _mapCamera.orthographicSize * 2f;
            var viewportSize = new Vector2(height * _mapCamera.aspect, height);
            if (_viewportSize == viewportSize)
                return;
            bool firstView = _viewportSize == Vector2.zero;
            _viewportSize = viewportSize;

            const float margin = 0.2f;
            var velocity = _rain.velocityOverLifetime;
            float travelTime = (height + margin * 2f) / Mathf.Max(0.1f, -velocity.y.constant);
            float horizontalTravel = velocity.x.constant * travelTime;

            var shape = _rain.shape;
            Vector3 cameraCenter = transform.InverseTransformPoint(_mapCamera.transform.position);
            shape.position = new Vector3(
                cameraCenter.x - horizontalTravel * 0.5f,
                cameraCenter.y + height * 0.5f + margin,
                0f);
            shape.scale = new Vector3(viewportSize.x + Mathf.Abs(horizontalTravel) + margin * 2f, 0.1f, 0.01f);

            var main = _rain.main;
            main.startLifetime = Mathf.Max(_prefabStartLifetime, travelTime);

            var emission = _rain.emission;
            emission.rateOverTime = shape.scale.x * dropsPerUnit;

            if (firstView)
                _rain.Play();
        }

        private void OnDisable() => SetAudible(false);

        private void SetAudible(bool audible)
        {
            if (_audible == audible) return;
            _mapManager ??= ServiceLocator.GetService<IMapManager>();
            if (_mapManager is not Object manager || !manager) return;
            _audible = audible;
            _mapManager.SetRainWindowVisible(audible);
        }
    }
}
