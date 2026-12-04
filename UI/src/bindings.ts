import { bindValue, trigger } from "cs2/api";

const GROUP = "NotificationsToggler";

export interface Item {
    name: string;
    icon: string;
    group: string;
    visible: boolean;
}

export const open$ = bindValue<boolean>(GROUP, "open", false);
export const items$ = bindValue<Item[]>(GROUP, "items", []);

export const toggle = () => trigger(GROUP, "toggle");
export const setVisible = (name: string, visible: boolean) => trigger(GROUP, "setVisible", name, visible);
