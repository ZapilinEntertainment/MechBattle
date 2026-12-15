using UnityEngine;
using ZE.UiService;
using R3;

namespace ZE.MechBattle
{
    public class UIFailWindow : UiWindow
    {
        public Observable<SceneFailOption> OptionSelectedCommand => _optionSelectedCommand;
        private ReactiveCommand<SceneFailOption> _optionSelectedCommand = new();

        public void BUTTON_Restart() => _optionSelectedCommand.Execute(SceneFailOption.Restart);

        private void OnDestroy()
        {
            _optionSelectedCommand.Dispose();
        }
    }
}
