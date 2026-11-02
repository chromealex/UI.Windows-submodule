using UIWSAudioEvent = UnityEngine.UI.Windows.Runtime.Modules.Audio.UIWSAudioEvent;

namespace UnityEngine.UI.Windows {

    [ComponentModuleDisplayName("Play SFX on Click")]
    public class PlaySfxOnClickComponentModule : ButtonComponentModule, IAudioComponentModule {

        public UIWSAudioEvent clip;

        private CallbackHandler clickHandler;

        public override void OnInit() {
            
            if (this.buttonComponent.button is Components.IButtonExtended buttonExtended) {
                this.clickHandler = buttonExtended.AddListener(this, static module => module.OnClick());
            } else {
                this.buttonComponent.button.onClick.AddListener(this.OnClick);
            }
            
            base.OnInit();
            
        }

        public override void OnDeInit() {
            
            if (this.buttonComponent.button is Components.IButtonExtended buttonExtended) {
                buttonExtended.RemoveListener(this.clickHandler);
                this.clickHandler = default;
            } else {
                this.buttonComponent.button.onClick.RemoveListener(this.OnClick);
            }

            base.OnDeInit();
            
        }

        private void OnClick() {

            this.clip.Play();
            
        }

    }

}
