using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using Microsoft.Win32;
using WixToolset.Dtf.WindowsInstaller;

namespace LyricsEditor.Setup
{
    /// <summary>
    /// Finds the installed Media Centers and adds an entry for each one to the MSI's own Registry table, in
    /// memory. Windows Installer then does the writing and removing, and undoes it when the setup fails.
    /// The [Code] section of LyricsEditor.iss follows the same rules.
    /// </summary>
    public static class Actions
    {
        private const string PluginName = "Lyrics Editor", PluginProgId = "LyricsEditor_MCPlugin.CSLyricsEditor";
        //With the dot and space. The J. River forum shows this as 'JRiver', which is not the real key.
        private const string JRiverKey = @"Software\J. River", OldProduct = "Media Jukebox";
        private const string UninstallKey = @"Software\Microsoft\Windows\CurrentVersion\Uninstall";
        private static readonly RegistryView[] Views = { RegistryView.Registry64, RegistryView.Registry32 };

        [CustomAction]
        public static ActionResult AddToMediaCenters(Session session)
        {
            SortedSet<int> versions = new SortedSet<int>();
            foreach (RegistryView view in Views)
                foreach (string key in new[] { JRiverKey, UninstallKey })
                    versions.UnionWith(FindVersions(view, key));

            //The first Media Centers were 32-bit and kept their plugins under 'Media Jukebox', without a version
            bool usesOldKey = versions.Any(version => version < 16) || Exists(RegistryView.Registry32, JRiverKey + @"\" + OldProduct);

            using (View table = OpenRegistryTable(session))
            {
                //Both places, because a version can be installed as 32-bit or 64-bit
                foreach (int version in versions)
                    foreach (RegistryView view in Views)
                        AddValues(session, table, view, PluginKey("Media Center " + version));
                if (usesOldKey)
                    AddValues(session, table, RegistryView.Registry32, PluginKey(OldProduct));
            }

            if (versions.Count == 0 && !usesOldKey)
                using (Record message = new Record(0))
                {
                    message.FormatString = "No installed JRiver Media Center was found. Install Media Center, then run this setup again and choose Repair.";
                    session.Message(InstallMessage.Warning, message);
                }
            return ActionResult.Success;
        }

        [CustomAction]
        public static ActionResult RemoveFromMediaCenters(Session session)
        {
            using (View table = OpenRegistryTable(session))
            {
                foreach (RegistryView view in Views)
                    foreach (int version in FindVersions(view, JRiverKey))
                    {
                        string key = PluginKey("Media Center " + version);
                        if (!Exists(view, key))
                            continue;
                        AddValues(session, table, view, key);
                        //Removes the whole key, with what Media Center added to it
                        Add(table, view, key, "-", null);
                    }
                //Only the values, because the Options key below it holds settings saved by version 2.14 and earlier
                if (Exists(RegistryView.Registry32, PluginKey(OldProduct)))
                    AddValues(session, table, RegistryView.Registry32, PluginKey(OldProduct));
            }
            return ActionResult.Success;
        }

        /// <summary>Version 2 registered more classes than the one that Media Center uses.</summary>
        [CustomAction]
        public static ActionResult UnregisterVersion2(Session session)
        {
            string dll = Path.Combine(session["CustomActionData"], "MC_Lyrics_Editor.dll");
            if (!File.Exists(dll))
                return ActionResult.Success;
            string windows = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
            foreach (string framework in new[] { "Framework", "Framework64" })
                session.Log("RegAsm: {0}", Run(Path.Combine(windows, "Microsoft.NET", framework, "v4.0.30319", "RegAsm.exe"), "\"" + dll + "\" /unregister /silent"));
            return ActionResult.Success;
        }

        /// <summary>Windows 11 comes with WebView2, and most Windows 10 PCs have it. Without it, the plugin shows where to download it.</summary>
        [CustomAction]
        public static ActionResult InstallWebView2(Session session)
        {
            //Not in the temporary folder, because this runs as the system and other programs can write there
            string setup = Path.Combine(session["CustomActionData"], "WebView2Setup.exe");
            try
            {
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
                using (WebClient client = new WebClient())
                    client.DownloadFile("https://go.microsoft.com/fwlink/p/?LinkId=2124703", setup);
                session.Log("WebView2: {0}", Run(setup, "/silent /install"));
            }
            catch (Exception error)
            {
                session.Log("WebView2: {0}", error);
            }
            finally
            {
                File.Delete(setup);
            }
            return ActionResult.Success;
        }

        private static int Run(string program, string arguments)
        {
            using (Process process = Process.Start(new ProcessStartInfo(program, arguments) { UseShellExecute = false, CreateNoWindow = true }))
            {
                process.WaitForExit();
                return process.ExitCode;
            }
        }

        private static string PluginKey(string product) { return JRiverKey + @"\" + product + @"\Plugins\Interface\" + PluginName; }

        private static bool Exists(RegistryView view, string key)
        {
            using (RegistryKey root = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view))
            using (RegistryKey found = root.OpenSubKey(key))
                return found != null;
        }

        /// <summary>The numbers in names like 'Media Center 36' found under a registry key, ignoring endings such as ' (64-bit)'.</summary>
        private static List<int> FindVersions(RegistryView view, string key)
        {
            using (RegistryKey root = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view))
            using (RegistryKey found = root.OpenSubKey(key))
                return (found == null ? new string[0] : found.GetSubKeyNames())
                    .Select(name => Regex.Match(name, @"^Media Center (\d{1,4})(?!\d)"))
                    .Where(match => match.Success).Select(match => int.Parse(match.Groups[1].Value)).Distinct().ToList();
        }

        private static View OpenRegistryTable(Session session)
        {
            View table = session.Database.OpenView("SELECT `Registry`, `Root`, `Key`, `Name`, `Value`, `Component_` FROM `Registry`");
            table.Execute();
            return table;
        }

        private static void AddValues(Session session, View table, RegistryView view, string key)
        {
            session.Log("Media Center entry: {0} {1}", view, key);
            Add(table, view, key, "IVersion", "#1");
            Add(table, view, key, "PluginMode", "#1");
            Add(table, view, key, "ProdID", PluginProgId);
            Add(table, view, key, "Company", "DTM Slopworks");
            Add(table, view, key, "Version", session["ProductVersion"]);
            Add(table, view, key, "URL", null);
            Add(table, view, key, "Copyright", "DTM Slopworks");
        }

        private static void Add(View table, RegistryView view, string key, string name, string value)
        {
            const int LocalMachine = 2;
            using (Record row = new Record("MC" + Guid.NewGuid().ToString("N"), LocalMachine, key, name, value,
                view == RegistryView.Registry64 ? "Registration64" : "Registration32"))
                table.InsertTemporary(row);
        }
    }
}
