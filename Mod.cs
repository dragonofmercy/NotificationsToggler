using Colossal.IO.AssetDatabase;
using Colossal.Localization;
using Colossal.Logging;
using Game;
using Game.Modding;
using Game.SceneFlow;
using System.Collections.Generic;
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

            // Title of the group for uncategorized icons, the only text the game does not already provide.
            var other = new Dictionary<string, string>
            {
                ["de-DE"] = "Sonstiges", ["en-US"] = "Other", ["es-ES"] = "Otros", ["fr-FR"] = "Autres", ["it-IT"] = "Altro", ["ja-JP"] = "その他",
                ["ko-KR"] = "기타", ["pl-PL"] = "Inne", ["pt-BR"] = "Outros", ["ru-RU"] = "Прочее", ["zh-HANS"] = "其他", ["zh-HANT"] = "其他",
            };
            foreach (var pair in other)
                GameManager.instance.localizationManager.AddSource(pair.Key, new MemorySource(new Dictionary<string, string> { ["NotificationsToggler.Other"] = pair.Value }));

            updateSystem.UpdateAt<NotificationsTogglerUISystem>(SystemUpdatePhase.UIUpdate);
        }

        public void OnDispose()
        {
            Setting = null;
        }
    }
}
