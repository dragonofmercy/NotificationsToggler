using Colossal.IO.AssetDatabase;
using Colossal.Logging;
using Game;
using Game.Modding;
using NotificationsToggler.UI;

namespace NotificationsToggler
{
    public class Mod : IMod
    {
        public static ILog log = LogManager.GetLogger($"{nameof(NotificationsToggler)}.{nameof(Mod)}").SetShowsErrorsInUI(false);
        public static Setting Setting { get; private set; }

        public void OnLoad(UpdateSystem updateSystem)
        {
            // Not registered in the options screen: the setting only stores the hidden list, edited from the in-game panel.
            Setting = new Setting(this);
            AssetDatabase.global.LoadSettings(nameof(NotificationsToggler), Setting, new Setting(this));

            updateSystem.UpdateAt<NotificationsTogglerUISystem>(SystemUpdatePhase.UIUpdate);
        }

        public void OnDispose()
        {
            Setting = null;
        }
    }
}
