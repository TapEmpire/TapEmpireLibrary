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
        [SerializeField] private float _bottomPadding = 0.0f;
        [SerializeField] private bool _alwaysReserveBannerSpace = false;
        [SerializeField] private float _minOrthographicSize = 10.0f;
        [SerializeField] private bool _anchorToTop;
        [SerializeField] private float _topInset;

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

            var bottomInset = (_alwaysReserveBannerSpace || _adsService.AdsEnabled.CurrentValue) //  && _adsService.Settings.EnableBanner
                ? _bottomPadding + ToWorldHeight(levelView, BannerHeight, orthographicSize)
                : _bottomPadding;

            var y = _anchorToTop
                ? levelView.GetLevelReference<Transform>("TopAnchor").position.y
                  + ToWorldHeight(levelView, _topInset, orthographicSize) - orthographicSize
                : bounds.min.y - bottomInset + orthographicSize;

            camera.orthographicSize = orthographicSize;
            camera.transform.position = new Vector3(bounds.center.x, y, camera.transform.position.z);
        }

        private static float ToWorldHeight(LevelView levelView, float referencePixels, float orthographicSize)
        {
            var canvas = levelView.GetLevelReference<Canvas>("Canvas");
            return referencePixels * canvas.scaleFactor / Screen.height * orthographicSize * 2.0f;
        }
    }
}
