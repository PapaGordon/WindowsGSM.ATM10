# Changelog

## 0.1.17 - 2026-12-30

- A damaged server pack ZIP stops the update and the server stays as it was.

## 0.1.16 - 2026-12-28

- Saves the world before it stops: **Stop**, **Restart** and the restart crontab send `save-all flush`, wait for `Saved the game` in `logs/latest.log` (up to two minutes) and only then send `stop`.
- Waits up to three minutes in total, and at least one minute after `stop`, before the process is ended. Before, it was ended after 30 seconds, even in the middle of saving.
- Servers that WindowsGSM picked up again after its own restart get the commands through their own console window or, with Embed Console, over RCON from `server.properties`. Before, they were ended at once without saving.

## 0.1.15 - 2026-10-30

- Synchronizes the pack's Neo Vitae material registry definition, fixing reproduced extra-item registry mismatches.
- Allows same-version repair when that definition differs, with previous files retained in the update backup.
- Documents the pack's material removals and world impact. Other settings and additional mods keep their previous update behavior.

## 0.1.14 - 2026-10-30

- Allows multiple mod versions supplied by the server pack and leaves discovery to NeoForge.
- Fixes the false CC:Tweaked duplicate error without modifying the original ZIP or pack candidates.
- Adds regression checks for pack candidates and continued additional-mod conflict protection.

## 0.1.13 - 2026-10-29

- Replaces old pack-mod JARs with the same mod IDs, including leftovers outside the inventory.
- Fixes the reported CC:Tweaked 1.113.1 / 1.120.2 duplicate while keeping separate additional mods.
- Keeps overlapping bundles with extra IDs as explicit conflicts and retains the full update backup.

## 0.1.12 - 2026-10-29

- Fixes old Better Compatibility Checker pack identity after an update, including 8.1 -> 8.3.
- Detects the offered version from the selected original server ZIP and uses the advertised identity for the installed version.
- Preserves additional custom mod JARs while replacing/removing only proven pack-owned files.
- Adds SHA-256 ownership records, safe migration from the previous original ZIP and explicit file/mod-ID collision errors.
- Uses the native ATM10 logo and refreshes current WGSM/repository links.
- Keeps linked-directory checks available through a junction when symlink privilege is unavailable.
## 0.1.11 - 2026-10-22

- Removed plugin firewall cleanup and its startup block. Firewall management now follows WindowsGSM's per-server Auto Firewall setting.
- Updated setup and firewall notes for WindowsGSM builds with Auto Firewall.

## 0.1.10 — 2026-10-16

- Keeps the entire `user_jvm_args.txt` during updates and reinstalls, including custom Java options.
- Fresh installs still use the JVM arguments from the server pack.
- New Game-Icon for better readable text on it.

## 0.1.9 — 2026-10-16

- Keeps custom files in `config` and `defaultconfigs` during updates.
- Updates unchanged defaults when the previous pack defaults are available.
- Lists conflicting files and keeps the new pack defaults alongside the backup.
- Prepares updates separately and keeps the previous server folder as a full backup.
- Leaves the current server untouched if preparation or the NeoForge installer fails.
- Handles read-only files in the prepared copy and adds recovery instructions for interrupted updates.

## 0.1.8 — 2026-09-10

- Replaced the PowerShell `NetSecurity` firewall cleanup with the Windows Firewall COM API used by WindowsGSM itself.
- Removes WindowsGSM's automatic program exception for the exact `startserver.bat` path before Java starts.
- Verifies that the automatic exception is gone before allowing the server to launch.
- Keeps manually configured port rules unchanged.
- Avoids startup failures caused by unavailable or unreliable `Get-NetFirewall*` cmdlets.

## 0.1.7 — 2026-09-09

- Uses the PapaGordon GitHub repository as the plugin project URL.
- Removes WindowsGSM's broad automatic inbound rule for this server's exact `startserver.bat` path before Java starts.
- Prevents server startup if the firewall safety check itself fails.
- Keeps automatic port opening disabled and leaves manual firewall rules unchanged.
- Added GitHub-ready documentation, security guidance and a testing checklist.

## 0.1.6

- Install/Reinstall preserves existing `-Xms` and `-Xmx` values from `user_jvm_args.txt`.

## 0.1.5

- Preserves an existing `motd` in `server.properties`.

## 0.1.4

- Skips reinstalling an already installed ATM10 server-pack version.
- Waits for the NeoForge updater internally so WindowsGSM no longer remains stuck on the update screen.
- Preserves worlds, server properties, player lists and JVM memory settings during updates.

## 0.1.3

- Fixed the WindowsGSM process-stream conflict during Install/Update.

## 0.1.2 and earlier

- Added local server-pack installation, NeoForge setup, embedded-console support and version tracking.
