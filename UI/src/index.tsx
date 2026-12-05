import { ModRegistrar } from "cs2/modding";
import { useValue } from "cs2/api";
import { useLocalization } from "cs2/l10n";
import { FloatingButton, Panel, Scrollable, Tooltip } from "cs2/ui";
import buttonIcon from "images/icon.svg";
import { Item, items$, open$, setVisible, toggle } from "bindings";
import styles from "./panel.module.scss";

const TITLE = "Notifications Toggler";

// Group titles reuse texts the game already ships in every language. Keys are the IconCategory names sent by the C# side.
const GROUP_KEYS: Record<string, string> = {
    Healthcare: "Glossary.SECTION_TITLE[Healthcare]",
    FireRescue: "SelectedInfoPanel.FIRE_TITLE",
    Police: "Infoviews.INFOVIEW[Police]",
    Water: "Infoviews.INFOVIEW[WaterPipes]",
    Electricity: "Infoviews.INFOVIEW[Electricity]",
    Garbage: "Infoviews.INFOVIEW[Garbage]",
    Road: "Infoviews.INFOVIEW[Roads]",
    Track: "Editor.ASSET_CATEGORY_TITLE[Tracks]",
    Transport: "Infoviews.INFOVIEW[Transport]",
    Disaster: "Glossary.CATEGORY[Disasters]",
    Zoning: "Glossary.CATEGORY[Zones]",
    AirPollution: "Infoviews.INFOVIEW[AirPollution]",
    NoisePollution: "Infoviews.INFOVIEW[NoisePollution]",
    GroundPollution: "Infoviews.INFOVIEW[GroundPollution]",
    LandValue: "Infoviews.INFOVIEW[LandValue]",
    Level: "SelectedInfoPanel.LEVEL",
    // The game has no "Other" text: this one comes from Mod.cs.
    Other: "NotificationsToggler.Other",
};

const ToggleButton = () => {
    const open = useValue(open$);
    // The tooltip is anchored on a plain div: the floating button's own tooltipLabel shows nothing in the top-left strip.
    return (
        <Tooltip tooltip={TITLE} direction="down" delayTime={250}>
            <div>
                <FloatingButton src={buttonIcon} selected={open} onSelect={toggle} />
            </div>
        </Tooltip>
    );
};

const TogglerPanel = () => {
    const open = useValue(open$);
    const items = useValue(items$);
    const { translate } = useLocalization();
    if (!open)
        return null;

    // Items arrive sorted by group.
    const groups: { label: string; items: Item[] }[] = [];
    for (const item of items) {
        if (groups.length === 0 || groups[groups.length - 1].label !== item.group)
            groups.push({ label: item.group, items: [] });
        groups[groups.length - 1].items.push(item);
    }

    return (
        <Panel className={styles.panel} contentClassName={styles.content} header={TITLE} onClose={toggle}>
            <Scrollable className={styles.list} vertical trackVisibility="scrollable">
                {groups.map((group) => {
                    // Fallback for a category the game adds later: "AirPollution" -> "Air Pollution".
                    const fallback = group.label.replace(/([a-z])([A-Z])/g, "$1 $2");
                    return (
                    <div key={group.label} className={styles.group}>
                        <div className={styles.groupLabel}>{translate(GROUP_KEYS[group.label] ?? group.label, fallback) ?? fallback}</div>
                        {group.items.map((item) => (
                            <div key={item.name} className={styles.row} onClick={() => setVisible(item.name, !item.visible)}>
                                <div className={styles.checkbox}>
                                    {item.visible && <div className={styles.checkmark} style={{ maskImage: "url(Media/Glyphs/Checkmark.svg)" }} />}
                                </div>
                                <img src={item.icon} className={styles.icon} />
                                <div className={styles.label}>{translate(`Notifications.TITLE[${item.name}]`, item.name) ?? item.name}</div>
                            </div>
                        ))}
                    </div>
                    );
                })}
            </Scrollable>
        </Panel>
    );
};

const register: ModRegistrar = (moduleRegistry) => {
    moduleRegistry.append("GameTopLeft", ToggleButton);
    moduleRegistry.append("Game", TogglerPanel);
};

export default register;
