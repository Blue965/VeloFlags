using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace VeloFlag.Pages
{
    public partial class SkyboxPage : UserControl
    {
        private string? _clientSettingsPath;

        public SkyboxPage()
        {
            InitializeComponent();
            Loaded += SkyboxPage_Loaded;
        }

        private void SkyboxPage_Loaded(object sender, RoutedEventArgs e)
        {
            DetectRobloxInstallation();
            LoadExistingSettings();
        }

        private void DetectRobloxInstallation()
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
                    return;
                }

                _clientSettingsPath = FindLatestRobloxVersion(robloxVersionsPath);
            }
            catch (Exception)
            {
                // Ignorer les erreurs de détection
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

        private void LoadExistingSettings()
        {
            try
            {
                if (_clientSettingsPath == null)
                    return;

                string settingsFilePath = Path.Combine(_clientSettingsPath, "ClientSettings", "ClientAppSettings.json");

                if (File.Exists(settingsFilePath))
                {
                    string jsonContent = File.ReadAllText(settingsFilePath);
                    
                    using (JsonDocument doc = JsonDocument.Parse(jsonContent))
                    {
                        JsonElement root = doc.RootElement;

                        if (root.TryGetProperty("FFlagDebugSkyboxAssetId", out JsonElement skyboxElement))
                        {
                            SkyboxIdTextBox.Text = skyboxElement.ToString();
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Ignorer les erreurs de chargement
            }
        }

        private void SaveSkyboxId(string skyboxId)
        {
            try
            {
                if (_clientSettingsPath == null)
                {
                    MainWindow.ShowNotification("Erreur", "Roblox non détecté");
                    return;
                }

                string settingsFilePath = Path.Combine(_clientSettingsPath, "ClientSettings", "ClientAppSettings.json");

                Dictionary<string, object> settings = new Dictionary<string, object>();

                if (File.Exists(settingsFilePath))
                {
                    string existingJson = File.ReadAllText(settingsFilePath);
                    
                    try
                    {
                        using (JsonDocument doc = JsonDocument.Parse(existingJson))
                        {
                            foreach (JsonProperty property in doc.RootElement.EnumerateObject())
                            {
                                if (property.Name != "FFlagDebugSkyboxAssetId")
                                {
                                    settings[property.Name] = JsonElementToObject(property.Value);
                                }
                            }
                        }
                    }
                    catch (JsonException)
                    {
                        settings.Clear();
                    }
                }

                settings["FFlagDebugSkyboxAssetId"] = skyboxId;

                JsonSerializerOptions options = new JsonSerializerOptions
                {
                    WriteIndented = true
                };

                string jsonOutput = JsonSerializer.Serialize(settings, options);
                File.WriteAllText(settingsFilePath, jsonOutput);

                MainWindow.ShowNotification("Succès", "Skybox ID appliqué avec succès !");
            }
            catch (Exception ex)
            {
                MainWindow.ShowNotification("Erreur", $"Erreur lors de la sauvegarde : {ex.Message}");
            }
        }

        private object JsonElementToObject(JsonElement element)
        {
            switch (element.ValueKind)
            {
                case JsonValueKind.String:
                    return element.GetString() ?? string.Empty;
                case JsonValueKind.Number:
                    if (element.TryGetInt32(out int intValue))
                        return intValue;
                    if (element.TryGetInt64(out long longValue))
                        return longValue;
                    if (element.TryGetDouble(out double doubleValue))
                        return doubleValue;
                    return element.GetSingle();
                case JsonValueKind.True:
                    return true;
                case JsonValueKind.False:
                    return false;
                case JsonValueKind.Null:
                    return null!;
                default:
                    return element.ToString();
            }
        }

        private void ApplyDefaultSkybox_Click(object sender, RoutedEventArgs e)
        {
            SkyboxIdTextBox.Text = "0";
            SaveSkyboxId("0");
        }

        private void ApplyNightSky_Click(object sender, RoutedEventArgs e)
        {
            SkyboxIdTextBox.Text = "6875389807";
            SaveSkyboxId("6875389807");
        }

        private void ApplySunsetSky_Click(object sender, RoutedEventArgs e)
        {
            SkyboxIdTextBox.Text = "6875389808";
            SaveSkyboxId("6875389808");
        }

        private void ApplySpaceSky_Click(object sender, RoutedEventArgs e)
        {
            SkyboxIdTextBox.Text = "6875389809";
            SaveSkyboxId("6875389809");
        }

        private void ApplyCustomSkybox_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SkyboxIdTextBox.Text))
            {
                MainWindow.ShowNotification("Erreur", "Veuillez entrer un ID de skybox valide");
                return;
            }

            SaveSkyboxId(SkyboxIdTextBox.Text);
        }
    }
}
