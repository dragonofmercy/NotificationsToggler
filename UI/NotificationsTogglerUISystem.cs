using System;
using System.Collections.Generic;
using Colossal.Serialization.Entities;
using Colossal.UI.Binding;
using Game;
using Game.Notifications;
using Game.Prefabs;
using Game.Rendering;
using Game.UI;
using Unity.Collections;
using Unity.Entities;

namespace NotificationsToggler.UI
{
    /// <summary>Lists the notification icon prefabs for the React panel and hides the unchecked ones.</summary>
    public partial class NotificationsTogglerUISystem : UISystemBase
    {
        private const string Group = "NotificationsToggler";
        private const string OtherGroup = "Other";

        private struct Item
        {
            public Entity Entity;
            public string Name;
            public string Icon;
            public string Group;
            public int Order;
        }

        private readonly List<Item> m_Items = new List<Item>();
        private HashSet<string> m_Hidden;
        private PrefabSystem m_PrefabSystem;
        private EntityQuery m_PrefabQuery;
        private ValueBinding<bool> m_Open;
        private RawValueBinding m_ItemsBinding;

        protected override void OnCreate()
        {
            base.OnCreate();
            m_PrefabSystem = World.GetOrCreateSystemManaged<PrefabSystem>();
            m_PrefabQuery = GetEntityQuery(ComponentType.ReadOnly<NotificationIconData>(), ComponentType.ReadOnly<PrefabData>());
            m_Hidden = new HashSet<string>((Mod.Setting?.Hidden ?? "").Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries));

            AddBinding(m_Open = new ValueBinding<bool>(Group, "open", false));
            AddBinding(m_ItemsBinding = new RawValueBinding(Group, "items", WriteItems));
            AddBinding(new TriggerBinding(Group, "toggle", () => m_Open.Update(!m_Open.value)));
            AddBinding(new TriggerBinding<string, bool>(Group, "setVisible", SetVisible));
        }

        // Prefab enabled states do not survive a load (the component is serialized as enabled): reapply every time.
        protected override void OnGameLoadingComplete(Purpose purpose, GameMode mode)
        {
            base.OnGameLoadingComplete(purpose, mode);
            m_Open.Update(false);
            m_Items.Clear();
            if (mode.IsGame())
            {
                using (var entities = m_PrefabQuery.ToEntityArray(Allocator.Temp))
                {
                    foreach (var entity in entities)
                    {
                        // Icons disabled by default belong to infoviews, which enable and disable them themselves.
                        if (!m_PrefabSystem.TryGetPrefab<NotificationIconPrefab>(entity, out var prefab) || !prefab.m_EnabledByDefault)
                            continue;
                        // Placement errors and map markers are not city notifications.
                        if ((prefab.TryGet<ToolError>(out var error) && error.m_TemporaryOnly) || prefab.Has<BuildingMarker>() || prefab.Has<MarkerMarker>() || prefab.Has<TransportStopMarker>() || prefab.Has<VehicleMarker>())
                            continue;

                        var hasCategory = prefab.TryGet<SimulationWarning>(out var warning) && warning.m_Categories != null && warning.m_Categories.Length > 0;
                        m_Items.Add(new Item
                        {
                            Entity = entity,
                            Name = prefab.name,
                            Icon = ImageSystem.GetIcon(prefab) ?? "Media/Placeholder.svg",
                            Group = hasCategory ? warning.m_Categories[0].ToString() : OtherGroup,
                            Order = hasCategory ? (int)warning.m_Categories[0] : int.MaxValue,
                        });
                        EntityManager.SetComponentEnabled<NotificationIconDisplayData>(entity, !m_Hidden.Contains(prefab.name));
                    }
                }
                m_Items.Sort((a, b) => a.Order != b.Order ? a.Order.CompareTo(b.Order) : string.CompareOrdinal(a.Name, b.Name));
                RefreshIcons();
            }
            m_ItemsBinding.Update();
        }

        private void SetVisible(string name, bool visible)
        {
            var index = m_Items.FindIndex(item => item.Name == name);
            if (index < 0)
                return;
            if (visible)
                m_Hidden.Remove(name);
            else
                m_Hidden.Add(name);
            EntityManager.SetComponentEnabled<NotificationIconDisplayData>(m_Items[index].Entity, visible);
            RefreshIcons();
            m_ItemsBinding.Update();

            if (Mod.Setting != null)
            {
                Mod.Setting.Hidden = string.Join(",", m_Hidden);
                Mod.Setting.ApplyAndSave();
            }
        }

        // Same calls as the game's debug panel, plus the texture array: it only holds the icons enabled when it was built.
        private void RefreshIcons()
        {
            World.GetOrCreateSystemManaged<IconClusterSystem>().RecalculateClusters();
            World.GetOrCreateSystemManaged<NotificationIconRenderSystem>().DisplayDataUpdated();
        }

        private void WriteItems(IJsonWriter writer)
        {
            writer.ArrayBegin(m_Items.Count);
            foreach (var item in m_Items)
            {
                writer.TypeBegin("NotificationsToggler.Item");
                writer.PropertyName("name");
                writer.Write(item.Name);
                writer.PropertyName("icon");
                writer.Write(item.Icon);
                writer.PropertyName("group");
                writer.Write(item.Group);
                writer.PropertyName("visible");
                writer.Write(!m_Hidden.Contains(item.Name));
                writer.TypeEnd();
            }
            writer.ArrayEnd();
        }
    }
}
