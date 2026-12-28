using Buildframe.GameData;
using Buildframe.Methods;
using Buildframe.Methods.Calculation;
using System.Collections.Immutable;

namespace Buildframe
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            static void ExceptionHandler(object sender, UnhandledExceptionEventArgs ex)
            {
                MessageBox.Show(ex.ExceptionObject.ToString(), ToolName + " - Exception");
            }

            AppDomain.CurrentDomain.UnhandledException += ExceptionHandler;

            ImmutableList<string> argsL = args.ToImmutableList();

            if (argsL.IndexOf("-debug") != -1)
                ToolDebug = true;
            if (argsL.IndexOf("-fulldebug") != -1)
                DebuggingFull = true;
            if (argsL.IndexOf("-debugweapcalc") != -1)
                DebuggingWeaponCalc = true;
            if (argsL.IndexOf("-debugload") != -1)
                DebuggingLoading = true;
            if (argsL.IndexOf("-debugmain") != -1)
                DebuggingMainWindow = true;
            if (argsL.IndexOf("-debugstatwin") != -1)
                DebuggingStatWindow = true;
            if (argsL.IndexOf("-debugstatmanip") != -1)
                DebuggingStatManip = true;

            if (argsL.IndexOf("-resetappconfig") != -1)
            {
                Settings.Default.Reset();
                Settings.Default.Save();
                String exePath = Application.ExecutablePath;
                if (exePath.EndsWith("Buildframe\\bin\\Release\\net8.0-windows\\Buildframe.exe"))
                {
                    File.Copy(exePath.Replace("Buildframe\\bin\\Release\\net8.0-windows\\Buildframe.exe", "README.md"), "README.md", true);
                    File.Copy(exePath.Replace("Buildframe\\bin\\Release\\net8.0-windows\\Buildframe.exe", "LICENSE"), "LICENSE", true);
                    MessageBox.Show("Application configuration reset and readme updated.", ToolName);
                }
                else if (exePath.EndsWith("Buildframe\\bin\\Debug\\net8.0-windows\\Buildframe.exe")) 
                {
                    MessageBox.Show("Debug configuration reset. Readme not updated.", ToolName);
                }
                else
                {
                    MessageBox.Show("Application configuration reset. Please restart the application.", ToolName);
                }
                return;
            }
            if (ToolDebug)
            {
                AllocConsole();
            }


            if (argsL.IndexOf("-convertrivens") != -1)
            {
                LoadAndSave.loadFireModeFiles();
                LoadAndSave.loadWeaponFiles();
                LoadAndSave.loadModFiles();

                WriteLineIfDebug("Converting Rivens...");

                foreach (StatsData stats in CommonVars.modStats.Values)
                {
                    if (stats.name.Contains("Riven"))
                    {
                        StatsData updatedStats = RivenStatConversion.convertDispositionedRiven(stats);
                        if (updatedStats.modified)
                        {
                            if (MessageBox.Show("Old riven:\n\n" + Methods.StatDisplay.generateStatsDescription(stats) + "\n\nNew riven:\n\n" + Methods.StatDisplay.generateStatsDescription(updatedStats) + "\n\nReplace existing riven?", ToolName, MessageBoxButtons.YesNo) == DialogResult.Yes)
                            {
                                LoadAndSave.saveStatToFile(stats.filePath, updatedStats);
                                WriteLineIfDebug("Updated riven: " + updatedStats.name);
                            }
                        } 
                    }
                }

                MessageBox.Show("Rivens converted.\n\nNote: most rivens will be a little off as their original disposition was never saved, just the raw stats.\nIn most circumnstances this will be very minor and only leave them single-digit percentage off overall.", ToolName);
                return;
            }

            if (!Settings.Default.ShownOpeningMessage)
            {
                MessageBox.Show("This software is early in development. Some features are not implemnted yet and workarounds may be required to properly represent a build.\nIf you need assistance, the documentation on github (link found in Info panel) may help.\nOnly a small selection of existing weapons, mods, and effects have been included. They may be examined in the editors to learn to add your own.", ToolName);
                Settings.Default.ShownOpeningMessage = true;
                Settings.Default.Save();
            }


            WriteLineIfDebug("Starting.");
            WriteLineIfDebug("Running from: " + envAPPLOC);

            UpdateMethods updateMethods = new UpdateMethods();

            updateMethods.CheckForUpdate();

            WriteLineIfDebug("\n\n");

            LoadAndSave.loadFireModeFiles();
            LoadAndSave.loadModFiles();
            LoadAndSave.loadArcaneFiles();
            LoadAndSave.loadMiscFiles();
            LoadAndSave.loadWeaponFiles();

            WriteLineIfDebug("\n\n");

            Application.Run(new MainWindow());

        }
    }
}