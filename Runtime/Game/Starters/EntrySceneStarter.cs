using System;
using System.Collections;
using System.ComponentModel.Design;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using TapEmpire.Services;
using TapEmpire.UI;
using TapEmpire.Utility;
using Zenject;
using TapEmpire.Settings;
using Sirenix.OdinInspector;

namespace TapEmpire.Game
{
    public class EntrySceneStarter : MonoBehaviour
    {
        [Header("Load scene")]
        [SerializeField][ShowIf("@_sceneSelector == null")]
        private SceneName _sceneName;

        [SerializeReference] ISceneSelector _sceneSelector;

        [SerializeField]
        private bool _autoLoadSceneOnStart = true;

        [SerializeField] private bool _shouldManualClose = false;

        [Header("Settings")]
        [SerializeField]
        private SystemSettings _systemSettings;

        [SerializeField]
        private float _stuckStartupDelay = 20f;

        [Header("Actions")]
        [SerializeReference]
        private IStartAction[] _startActions;
        
        private SceneLoadingUIViewModel _sceneLoadingUIViewModel;
        private CancellationTokenSource _cancellationTokenSource;
        private bool _isInitialized = false;

        private DiContainer _diContainer;
        private ServicesContainer _servicesContainer;
        private ISceneManagementService _sceneManagementService;
        
        [Inject]
        private void Construct(DiContainer diContainer, ServicesContainer servicesContainer, ISceneManagementService sceneManagementService)
        {
            _diContainer = diContainer;
            _servicesContainer = servicesContainer;
            _sceneManagementService = sceneManagementService;

            if (_sceneSelector != null)
            {
                diContainer.Inject(_sceneSelector);
            }
        }

        private void Awake()
        {
            _cancellationTokenSource = new CancellationTokenSource(); // CancellationTokenSource.CreateLinkedTokenSource(Application.exitCancellationToken);
            ReportStuckStartupAsync(_cancellationTokenSource.Token).Forget();
            InstallServices(_cancellationTokenSource.Token).Forget();
        }

        private void OnDestroy()
        {
            if (_cancellationTokenSource != null)
            {
                _cancellationTokenSource.Cancel();
                _cancellationTokenSource.Dispose();
                _cancellationTokenSource = null;
            }
        }

        private async UniTask InstallServices(CancellationToken cancellationToken)
        {
            try
            {
                await _servicesContainer.InitializeAsync(cancellationToken);

                _startActions.ForEach(action => {
                    _diContainer.Inject(action);
                    action.Apply();
                });
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                ReportFailedStartup(exception);
                throw;
            }

            _isInitialized = true;
        }

        private async UniTask ReportStuckStartupAsync(CancellationToken cancellationToken)
        {
            await UniTask.WaitForSeconds(_stuckStartupDelay, cancellationToken: cancellationToken);

            var pendingService = _servicesContainer.FirstPending;
            if (pendingService == null) return;

            AndroidFirebaseAnalytics.LogEvent($"startup_stuck_{pendingService.GetType().Name}");
        }

        private void ReportFailedStartup(Exception exception)
        {
            var failedName = _servicesContainer.FirstPending?.GetType().Name ?? "StartActions";
            AndroidFirebaseAnalytics.LogEvent($"startup_failed_{failedName}");

            if (!FirebaseService.IsInitializedDeprecated)
            {
                AndroidFirebaseCrashlytics.RecordException(exception);
            }
        }

        private void Start()
        {
#if !UNITY_EDITOR
            Application.targetFrameRate = _systemSettings.FrameRate;
#endif
            Debug.unityLogger.filterLogType = (Debug.isDebugBuild || _systemSettings.Debug) ? LogType.Log : LogType.Assert;
            InitializeEntryAsync().Forget();
        }

        private async UniTask InitializeEntryAsync()
        {
            if (_autoLoadSceneOnStart)
            {
                await _sceneManagementService.CreateLoadingScreen(_cancellationTokenSource.Token);
            }
            await UniTask.WaitUntil(() => _isInitialized, cancellationToken: _cancellationTokenSource.Token);
            if (_autoLoadSceneOnStart)
            {
                var (sceneName, shouldManualClose) = _sceneSelector != null ? _sceneSelector.GetNextScene() : (_sceneName, _shouldManualClose);
                _sceneManagementService.LoadSceneAsync(sceneName, _cancellationTokenSource.Token, shouldManualClose).Forget();
            }
        }
    }
}
