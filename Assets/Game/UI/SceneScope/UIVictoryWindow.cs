using R3;
using ZE.UiService;

namespace ZE.MechBattle
{
    public class UIVictoryWindow : UiWindow
    {
        public Observable<SceneCompleteOption> OptionSelectedCommand => _optionSelectedCommand;
        private ReactiveCommand<SceneCompleteOption> _optionSelectedCommand = new();

        public void BUTTON_Restart() => _optionSelectedCommand.Execute(SceneCompleteOption.Restart);

        private void OnDestroy()
        {
            _optionSelectedCommand.Dispose();
        }
    }
}
