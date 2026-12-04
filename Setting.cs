using Colossal.IO.AssetDatabase;
using Game.Modding;

namespace NotificationsToggler
{
    [FileLocation(nameof(NotificationsToggler))]
    public class Setting : ModSetting
    {
        public Setting(IMod mod) : base(mod)
        {
            // Not called by the base class.
            SetDefaults();
        }

        /// <summary>Comma-separated prefab names of the hidden notification icons.</summary>
        public string Hidden { get; set; }

        public override void SetDefaults()
        {
            Hidden = "";
        }
    }
}
