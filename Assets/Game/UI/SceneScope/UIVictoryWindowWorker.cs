using R3;
using VContainer;
using ZE.UiService;
using ZE.Workers;

namespace ZE.MechBattle
{
    public class UIVictoryWindowWorker : Worker
    {
        public Observable<SceneCompleteOption> CompleteOptionSelectedProperty { get; private set; }

        private UIVictoryWindow _uiWindow;
        private readonly WindowsManager _windowsManager;

        [Inject]
        public UIVictoryWindowWorker(WindowsManager windowsManager)
        {
            _windowsManager = windowsManager;
        }

        public override void Start()
        {
            base.Start();
            _uiWindow = _windowsManager.ShowWindow<UIVictoryWindow>();
            CompleteOptionSelectedProperty = _uiWindow.OptionSelectedCommand;
        }

        public override void Dispose()
        {
            base.Dispose();
            _windowsManager.HideWindow<UIVictoryWindow>(_uiWindow);
            CompleteOptionSelectedProperty = null;
        }
    }
}
