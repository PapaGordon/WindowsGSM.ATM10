// Made by PapaGordon
using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Threading;
using WindowsGSM.Functions;
using ATM10 = WindowsGSM.Plugins.ATM10;

// Prüft den Stopp mit einem Ersatz-Server: erst save-all flush, Bestätigung abwarten, dann stop.
static class ShutdownChecks
{
    const string Prefix = "[28Dec2026 12:00:00.000] [Server thread/INFO] [net.minecraft.server.MinecraftServer/]: ";

    static void Check(bool condition, string message)
    { if (!condition) throw new Exception(message); }

    static readonly System.Collections.Generic.List<string> Created = new System.Collections.Generic.List<string>();

    static string NewServer()
    {
        string root = Path.Combine(Path.GetTempPath(), "wgsm-atm10-stop-" + Guid.NewGuid().ToString("N"));
        Created.Add(root);
        Directory.CreateDirectory(Path.Combine(root, "logs"));
        File.WriteAllText(Path.Combine(root, "logs", "latest.log"), Prefix + "Done (42.000s)! For help, type \"help\"\n");
        return root;
    }

    static bool WaitForSave(string log, long offset, int timeoutMs)
    {
        var method = typeof(ATM10).GetMethod("WaitForSaveResult", BindingFlags.Static | BindingFlags.NonPublic);
        return (bool)method.Invoke(null, new object[] { null, log, offset, timeoutMs });
    }

    static Process StartFake(string root, string mode)
    {
        var p = new Process
        {
            StartInfo =
            {
                FileName = Environment.ProcessPath,
                Arguments = "--fake-server \"" + root + "\" " + mode,
                UseShellExecute = false,
                RedirectStandardInput = true,
                CreateNoWindow = true
            }
        };
        p.Start();
        Thread.Sleep(500);
        return p;
    }

    static string[] Commands(string root)
    { return File.ReadAllLines(Path.Combine(root, "commands.txt")); }

    public static int Run(Action<string, Action> test)
    {
        test("save confirmation is found in the log after the offset", () =>
        {
            string root = NewServer(), log = Path.Combine(root, "logs", "latest.log");
            long offset = new FileInfo(log).Length;
            var writer = new Thread(() =>
            {
                Thread.Sleep(600);
                File.AppendAllText(log, Prefix + "Saving the game (this may take a moment!)\n");
                Thread.Sleep(600);
                File.AppendAllText(log, Prefix + "Saved the game\r\n");
            });
            writer.Start();
            Check(WaitForSave(log, offset, 10000), "Save confirmation was not detected");
            writer.Join();
        });
        test("a player chat line is not taken as save confirmation", () =>
        {
            string root = NewServer(), log = Path.Combine(root, "logs", "latest.log");
            long offset = new FileInfo(log).Length;
            File.AppendAllText(log, "[28Dec2026 12:00:00.000] [Server thread/INFO] [net.minecraft.server.MinecraftServer/]: <Steve> Saved the game\n");
            Check(!WaitForSave(log, offset, 1500), "Chat text counted as save confirmation");
        });
        test("an older save confirmation before the offset is ignored", () =>
        {
            string root = NewServer(), log = Path.Combine(root, "logs", "latest.log");
            File.AppendAllText(log, Prefix + "Saved the game\n");
            Check(!WaitForSave(log, new FileInfo(log).Length, 1500), "Old confirmation was used");
        });
        test("a failed save also ends the wait", () =>
        {
            string root = NewServer(), log = Path.Combine(root, "logs", "latest.log");
            long offset = new FileInfo(log).Length;
            File.AppendAllText(log, Prefix + "Unable to save the game (is there enough disk space?)\n");
            Check(WaitForSave(log, offset, 5000), "Failed save was not detected");
        });
        test("a replaced log is read from the start", () =>
        {
            string root = NewServer(), log = Path.Combine(root, "logs", "latest.log");
            long offset = new FileInfo(log).Length + 500;
            File.WriteAllText(log, Prefix + "Saved the game\n");
            Check(WaitForSave(log, offset, 5000), "Replaced log was not read again");
        });
        test("stop saves first and sends stop only after the confirmation", () =>
        {
            string root = NewServer();
            ServerPath.Root = root;
            var p = StartFake(root, "normal");
            new ATM10(new ServerConfig()).Stop(p).GetAwaiter().GetResult();
            Check(p.HasExited && p.ExitCode == 0, "Server did not exit by itself");
            var commands = Commands(root);
            Check(commands.Length == 2 && commands[0] == "save-all flush" && commands[1] == "stop after save",
                "Unexpected command order: " + string.Join(" | ", commands));
        });
        test("a save slower than the old 30 second limit is not killed", () =>
        {
            string root = NewServer();
            ServerPath.Root = root;
            var p = StartFake(root, "slow");
            var watch = Stopwatch.StartNew();
            new ATM10(new ServerConfig()).Stop(p).GetAwaiter().GetResult();
            Check(watch.ElapsedMilliseconds > 30000, "Fake save finished too early to prove anything");
            Check(p.HasExited && p.ExitCode == 0 && File.Exists(Path.Combine(root, "clean-exit")), "Slow save was killed");
        });
        foreach (string root in Created)
            try { Directory.Delete(root, true); } catch (IOException) { }
        return 0;
    }

    // Ersatz-Server: liest Befehle wie die Minecraft-Konsole und schreibt in logs/latest.log
    public static int FakeServer(string root, string mode)
    {
        string log = Path.Combine(root, "logs", "latest.log");
        bool saved = false;
        string line;
        while ((line = Console.In.ReadLine()) != null)
        {
            line = line.Trim();
            if (line == "save-all flush")
            {
                File.AppendAllText(Path.Combine(root, "commands.txt"), line + "\n");
                File.AppendAllText(log, Prefix + "Saving the game (this may take a moment!)\n");
                Thread.Sleep(mode == "slow" ? 35000 : 1500);
                File.AppendAllText(log, Prefix + "Saved the game\n");
                saved = true;
            }
            else if (line == "stop")
            {
                File.AppendAllText(Path.Combine(root, "commands.txt"), (saved ? "stop after save" : "stop before save") + "\n");
                File.AppendAllText(log, Prefix + "Stopping the server\n");
                Thread.Sleep(2000);
                File.WriteAllText(Path.Combine(root, "clean-exit"), "ok");
                return 0;
            }
        }
        return 3;
    }
}
