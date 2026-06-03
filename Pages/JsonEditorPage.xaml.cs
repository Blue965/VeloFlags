using System;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace VeloFlag.Pages
{
    public partial class JsonEditorPage : UserControl
    {
        private string? _clientSettingsPath;

        public JsonEditorPage()
        {
            InitializeComponent();
            Loaded += JsonEditorPage_Loaded;
        }

        private void JsonEditorPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadJsonFile();
        }

        private void LoadJsonFile()
        {
            try
            {
                string robloxVersionsPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "Roblox",
                    "Versions"
                );

                if (!Directory.Exists(robloxVersionsPath))
                {
                    JsonEditor.Text = "{}";
                    return;
                }

                _clientSettingsPath = FindLatestRobloxVersion(robloxVersionsPath);

                if (_clientSettingsPath == null)
                {
                    JsonEditor.Text = "{}";
                    return;
                }

                string settingsFilePath = Path.Combine(_clientSettingsPath, "ClientSettings", "ClientAppSettings.json");

                if (File.Exists(settingsFilePath))
                {
                    string jsonContent = File.ReadAllText(settingsFilePath);
                    JsonEditor.Text = jsonContent;
                }
                else
                {
                    JsonEditor.Text = "{}";
                }
            }
            catch (Exception)
            {
                JsonEditor.Text = "{}";
            }
        }

        private string? FindLatestRobloxVersion(string versionsPath)
        {
            string? latestVersionPath = null;
            DateTime latestWriteTime = DateTime.MinValue;

            foreach (string versionDir in Directory.GetDirectories(versionsPath))
            {
                string playerExePath = Path.Combine(versionDir, "RobloxPlayerBeta.exe");

                if (File.Exists(playerExePath))
                {
                    DirectoryInfo dirInfo = new DirectoryInfo(versionDir);

                    if (dirInfo.LastWriteTime > latestWriteTime)
                    {
                        latestWriteTime = dirInfo.LastWriteTime;
                        latestVersionPath = versionDir;
                    }
                }
            }

            return latestVersionPath;
        }

        private void LoadFile_Click(object sender, RoutedEventArgs e)
        {
            LoadJsonFile();
        }

        private void SaveFile_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_clientSettingsPath == null)
                {
                    MainWindow.ShowNotification("Erreur", "Roblox non détecté");
                    return;
                }

                string settingsFilePath = Path.Combine(_clientSettingsPath, "ClientSettings", "ClientAppSettings.json");
                string clientSettingsDir = Path.GetDirectoryName(settingsFilePath);

                if (!Directory.Exists(clientSettingsDir))
                {
                    Directory.CreateDirectory(clientSettingsDir!);
                }

                // Valider le JSON
                try
                {
                    JsonDocument.Parse(JsonEditor.Text);
                }
                catch (JsonException ex)
                {
                    MainWindow.ShowNotification("Erreur", $"JSON invalide : {ex.Message}");
                    return;
                }

                File.WriteAllText(settingsFilePath, JsonEditor.Text);
                MainWindow.ShowNotification("Succès", "Fichier sauvegardé avec succès !");
            }
            catch (Exception ex)
            {
                MainWindow.ShowNotification("Erreur", $"Erreur lors de la sauvegarde : {ex.Message}");
            }
        }
    }
}
