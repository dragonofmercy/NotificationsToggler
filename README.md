# Notifications Toggler (Cities: Skylines II)

Choose which notification icons the game shows above buildings, roads and other objects.

A bell button in the top-left corner opens a panel that lists every notification type, grouped by category (healthcare, water, electricity, road, and so on). Each row has a checkbox: checked means the icon is shown, unchecked hides every icon of that type right away. The choice is saved and applied again each time a city is loaded.

Hiding an icon only changes what is drawn on the map. The underlying problem is still there and still appears in the info panel of the object.

Placement errors shown while building, map markers and icons that belong to an info view are not listed.

## Building

Requirements: the Cities: Skylines II modding toolchain (it sets the `CSII_*` user environment variables) and Node 18 or later with npm.

```
cd UI && npm install && npm run build && cd ..
dotnet build NotificationsToggler.csproj -c Release
```

The first command builds the UI into `UI/dist`. The second builds the mod and copies it, with the UI, to the local mods folder of the game.

## AI disclaimer

This mod is developed with the help of [Claude Code](https://claude.com/claude-code),
an AI coding assistant. I decide what gets built and review the changes, and every
feature is tested by hand by me before it is released.

## License

MIT, see [LICENSE](LICENSE).
