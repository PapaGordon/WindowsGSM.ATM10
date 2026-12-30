<p align="center">
  <img src="ATM10.cs/ATM10.png" alt="All the Mods 10" width="128">
</p>

<h1 align="center">WindowsGSM.ATM10</h1>

<p align="center">
  Run a Minecraft: All the Mods 10 server with WindowsGSM.
</p>

<p align="center">
  <a href="https://github.com/PapaGordon/WindowsGSM-Evolved/releases/latest"><img src="https://img.shields.io/badge/WindowsGSM%20Evolved-latest-38CDD4" alt="Latest WindowsGSM Evolved"></a>
  <a href="CHANGELOG.md"><img src="https://img.shields.io/badge/version-0.1.17-7AC943" alt="Version 0.1.17"></a>
  <a href="LICENSE"><img src="https://img.shields.io/badge/license-MIT-blue.svg" alt="MIT License"></a>
</p>

This plugin installs the All the Mods 10 server pack (NeoForge, Minecraft 1.21.1) from the official ZIP, sets up NeoForge and runs the server with Java 21. Updates keep your worlds, settings and extra mods.

**Using [WindowsGSM Evolved](https://github.com/PapaGordon/WindowsGSM-Evolved)?** Then you don't need this plugin. ATM10 is built in there, with the same code. Just pick **Minecraft: All the Mods 10 (ATM10)** under **Install**. This plugin is for other WindowsGSM builds.

## What it does

- Installs ATM10 from the official `ServerFiles-<version>.zip` that you download yourself.
- Finds Java 21 on its own and runs the NeoForge installer from the pack.
- Keeps game port, query port and player limit in `server.properties` in sync with WindowsGSM.
- Updates the pack without losing worlds, configs, player lists, memory settings or your own extra mods, and keeps a full backup of the previous version.
- Skips the reinstall if the selected pack is already installed.
- Works with **Embed Console**. On stop it saves with `save-all flush` first and gives the server up to three minutes to close.
- Doesn't need a Steam account.

## What you need

- A WindowsGSM build that can load plugins. Built for [WindowsGSM Evolved](https://github.com/PapaGordon/WindowsGSM-Evolved/releases/latest). Not tested again with 1.25.5.0 yet.
- 64-bit Java 21 or newer.
- The official ATM10 server pack `ServerFiles-<version>.zip` from [CurseForge](https://www.curseforge.com/minecraft/modpacks/all-the-mods-10). It's a separate download, not the normal modpack.

ATM10, NeoForge, Minecraft and Java are not included in this plugin.

## Install

1. Download the ZIP from the [latest release](https://github.com/PapaGordon/WindowsGSM.ATM10/releases/latest).
2. Copy the `ATM10.cs` folder into the WindowsGSM `plugins` folder.
3. Click **Reload Plugins** or restart WindowsGSM.
4. Download the ATM10 server pack from CurseForge and put `ServerFiles-<version>.zip` into the WindowsGSM folder, into `plugins\ATM10.cs` or into the server's `serverfiles` folder.
5. Install **Minecraft: All the Mods 10 (ATM10)** in WindowsGSM and accept the Minecraft EULA.
6. Set the memory in `user_jvm_args.txt`, for example `-Xms8G` and `-Xmx12G`.
7. Start the server.

Players need the same ATM10 version as the server.

## Updating ATM10

1. Stop the server and back up your world.
2. Download the new `ServerFiles-<version>.zip` and put it in one of the places listed above. Leave the ZIP as it is.
3. Click **Update** in WindowsGSM.
4. Read the message WindowsGSM shows when the update is done, then start the server.

The plugin reads the pack version from inside the ZIP (from Better Compatibility Checker), not from the file name. The update is prepared in a copy of the server folder. Only when NeoForge has installed successfully does that copy replace `serverfiles`. The previous folder stays in `servers\<server ID>\atm10-update-backups\`. Backups are never deleted automatically, so remove old ones yourself once the new version runs fine.

You need free space for one more complete copy of `serverfiles`, plus the unpacked pack and installer.

If preparing the update fails, your server stays exactly as it was. If something fails while swapping the folders, the plugin puts the old folder back. If that gets interrupted too, the file `.wgsm-atm10-update-recovery.txt` next to `serverfiles` lists what to restore and stops the server from starting until you've checked it.

## Your own mods

You can add your own mods to the `mods` folder. They stay through updates. The plugin remembers which files came from the official pack and their SHA-256 hashes (in `.wgsm-atm10-config-defaults\pack-mods.sha256`). On an update it only replaces or removes files that still match that list. It never guesses from file names.

- If the new pack brings a mod you also added yourself (same mod ID), the pack's version replaces yours.
- If one of your JARs contains the pack's mod plus other mods, the update stops before anything changes, so you can sort it out.
- If the pack itself ships two versions of a mod, both are kept and NeoForge picks the newer one, just like it does on the client.
- Your own mods are never downloaded or updated. Make sure they still work with the new pack version.

### First update from an older plugin version

Older plugin versions didn't keep that list. For the first update, leave the old original `ServerFiles-<installed-version>.zip` next to the new one, for example the original 8.1 ZIP next to 8.3. The plugin reads it to find out which mods belong to the pack. Without the list and without the old ZIP, the update stops instead of deleting mods it doesn't know. Never build that old ZIP from your own server folder. This first update takes a bit longer because all pack files get hashed.

## Configs during updates

The files in `config` and `defaultconfigs` are compared one by one with the defaults of the previous pack version:

- Files you never changed get the new pack version.
- Files you changed or deleted stay the way you left them.
- New files from the pack are added.
- If both you and the pack changed a file, yours stays. WindowsGSM tells you after the update. The list is in `config-conflicts.txt` and the new pack versions are in `incoming-config`, both in the backup folder. Compare them before you start the server. Files aren't merged line by line.

On the first update from an older plugin version there are no previous defaults yet, so all your existing files stay.

Two things always follow the pack, even if you changed them, because the client has to match:

- **The pack version** that Better Compatibility Checker reports (`modpackName`, `modpackProjectID`, `modpackVersion`, `useMetadata`). Your other BCC settings stay. This keeps a server from still announcing 8.1 after updating to 8.3.
- **`config/neovitae/materials.json`**, which defines registered items. The list of these files is in `pack-managed-configs.txt` in the backup folder.

## Neo Vitae materials in ATM10 8.3

ATM10 8.3 [removed six Neo Vitae materials](https://github.com/AllTheMods/ATM-10/pull/4370): Iesnium, Titanium, Tungsten, generic Xychorium, Bauxite and Yellorite. Items of those materials can disappear when the world loads with the new definitions. Keep your world backup. Don't delete the world or remove Neo Vitae.

If your server already says 8.3 but still has the old `materials.json`, stop it and click **Update** again with the original 8.3 ZIP. The plugin notices the outdated file and repairs it, even on the same version.

## Firewall

The plugin doesn't create or remove firewall rules. Use WindowsGSM's **Auto Firewall** if your build has it, or open the game and query port yourself. Router port forwarding is always up to you. Keep admin tools like RCON reachable only from a trusted network or VPN.

## Troubleshooting

**"Java 21 was not found".** Install a 64-bit Java 21 JDK and set `JAVA_HOME` or add its `bin` folder to `PATH`. Folders like `C:\Program Files\Java\jdk-21*` are checked automatically.

**"ATM10 server pack not found".** You need the separate server pack named `ServerFiles-<version>.zip`, not the normal modpack.

**"NeoForge runtime was not found".** Run **Install** or **Update** again and check the WindowsGSM console for errors from the NeoForge installer.

**The update stops because of a mod conflict.** The message names the file. Usually it's one of your own JARs that also contains a mod from the pack.

## For developers

The plugin has to compile as C# 6. Run the update tests with the .NET 8 SDK:

```powershell
dotnet run --project tests/UpdateSafety.csproj
```

They compile the plugin against small WindowsGSM stand-ins and check config handling, mod ownership, backups and failed updates, without starting Minecraft. The built-in version in [WindowsGSM Evolved](https://github.com/PapaGordon/WindowsGSM-Evolved) runs the same checks.

## Links

- [Releases](https://github.com/PapaGordon/WindowsGSM.ATM10/releases)
- [ATM10 on CurseForge](https://www.curseforge.com/minecraft/modpacks/all-the-mods-10)
- [WindowsGSM Evolved](https://github.com/PapaGordon/WindowsGSM-Evolved)
- [MeFriendos](https://mefriendos.de)

This is a community plugin. It's not affiliated with or endorsed by the All the Mods Team, CurseForge, NeoForged, Mojang, Microsoft or the WindowsGSM project. The ATM10 logo belongs to the All the Mods Team, see [licenses/Native-artwork.txt](licenses/Native-artwork.txt).

## License

[MIT License](LICENSE). You can use, change and share the plugin, also commercially, as long as the copyright and license notice stay with it.
