using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using R3;
using TapEmpire.Level;
using TapEmpire.Services;
using TapEmpire.Utility;
using UnityEngine;
using Zenject;

namespace TapEmpire.CoreSystems
{
    [Serializable]
    public class CameraCoreSystem : Initializable, ICameraCoreSystem
    {
        [SerializeField] private CameraAnchor _anchor;
        [SerializeField] private float _worldInset;
        [SerializeField] private float _uiInset;
        [SerializeField] private bool _alwaysReserveBannerSpace = false;
        [SerializeField] private float _minOrthographicSize = 10.0f;

        private ILevelExecutionCoreSystem _levelExecutionCoreSystem;
        private IAdsService _adsService;

        private const float BannerHeight = 175.0f;
        private CompositeDisposable _disposables = new();

        [Inject]
        private void Construct(ILevelExecutionCoreSystem levelExecutionCoreSystem, IAdsService adsService)
        {
            _levelExecutionCoreSystem = levelExecutionCoreSystem;
            _adsService = adsService;
        }

        protected override UniTask OnInitializeAsync(CancellationToken cancellationToken)
        {
            _levelExecutionCoreSystem.ExecutionData.Subscribe(_ => Adjust()).AddTo(_disposables);
            _adsService.AdsEnabled.Subscribe(_ => Adjust()).AddTo(_disposables);
            return base.OnInitializeAsync(cancellationToken);
        }

        protected override void OnRelease()
        {
            _disposables.Dispose();
        }

        public void Adjust()
        {
            var executionData = _levelExecutionCoreSystem.ExecutionData.Value;
            if (executionData == null) return;

            var levelView = executionData.LevelView;
            var camera = levelView.Camera;
            var bounds = levelView.GetLevelReference<BoundsProvider>("Geometry").Bounds;

            var aspect = (float)Screen.width / Screen.height;
            var orthographicSize = Mathf.Max(bounds.size.x * 0.5f / aspect, _minOrthographicSize);

            var inset = _worldInset + ToWorldHeight(levelView, _uiInset, orthographicSize);
            var bannerSpace = (_alwaysReserveBannerSpace || _adsService.AdsEnabled.CurrentValue) //  && _adsService.Settings.EnableBanner
                ? ToWorldHeight(levelView, BannerHeight, orthographicSize)
                : 0f;

            var y = _anchor switch
            {
                CameraAnchor.Top =>
                    levelView.GetLevelReference<Transform>("TopAnchor").position.y + inset - orthographicSize,
                CameraAnchor.Center =>
                    levelView.GetLevelReference<Transform>("TopAnchor").position.y + inset - _minOrthographicSize,
                _ => bounds.min.y - inset - bannerSpace + orthographicSize,
            };

            camera.orthographicSize = orthographicSize;
            camera.transform.position = new Vector3(bounds.center.x, y, camera.transform.position.z);
        }

        private static float ToWorldHeight(LevelView levelView, float referencePixels, float orthographicSize)
        {
            var canvas = levelView.GetLevelReference<Canvas>("Canvas");
            return referencePixels * canvas.scaleFactor / Screen.height * orthographicSize * 2.0f;
        }
    }

    public enum CameraAnchor
    {
        Bottom,
        Top,
        Center,
    }
}
