using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace VeloFlag.Pages
{
    public partial class CustomizationPage : UserControl
    {
        private string? _clientSettingsPath;
        private string? _selectedFontPath;
        private string? _selectedFontImagePath;
        private string? _selectedCursorPath;
        private string? _selectedCursorImagePath;

        public CustomizationPage()
        {
            InitializeComponent();
            Loaded += CustomizationPage_Loaded;
        }

        private void CustomizationPage_Loaded(object sender, RoutedEventArgs e)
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

                        if (root.TryGetProperty("FFlagDebugCustomFont", out JsonElement customFontElement))
                            CustomFontToggle.IsChecked = customFontElement.GetBoolean();

                        if (root.TryGetProperty("DFIntDebugFontSize", out JsonElement fontSizeElement))
                            FontSizeTextBox.Text = fontSizeElement.ToString();

                        if (root.TryGetProperty("FFlagDebugFontFamily", out JsonElement fontFamilyElement))
                            FontFamilyTextBox.Text = fontFamilyElement.ToString();

                        if (root.TryGetProperty("FFlagDebugCustomCursor", out JsonElement customCursorElement))
                            CustomCursorToggle.IsChecked = customCursorElement.GetBoolean();

                        if (root.TryGetProperty("DFIntDebugCursorSize", out JsonElement cursorSizeElement))
                            CursorSizeTextBox.Text = cursorSizeElement.ToString();

                        if (root.TryGetProperty("FFlagDebugCursorAssetId", out JsonElement cursorAssetIdElement))
                            CursorAssetIdTextBox.Text = cursorAssetIdElement.ToString();

                        if (root.TryGetProperty("DFIntDebugUIScale", out JsonElement uiScaleElement))
                            UiScaleTextBox.Text = uiScaleElement.ToString();

                        if (root.TryGetProperty("FFlagDebugTransparency", out JsonElement transparencyElement))
                            TransparencyToggle.IsChecked = transparencyElement.GetBoolean();
                    }
                }
            }
            catch (Exception)
            {
                // Ignorer les erreurs de chargement
            }
        }

        private void ApplyCustomization_Click(object sender, RoutedEventArgs e)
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
                                if (property.Name != "FFlagDebugCustomFont" &&
                                    property.Name != "DFIntDebugFontSize" &&
                                    property.Name != "FFlagDebugFontFamily" &&
                                    property.Name != "FFlagDebugCustomCursor" &&
                                    property.Name != "DFIntDebugCursorSize" &&
                                    property.Name != "FFlagDebugCursorAssetId" &&
                                    property.Name != "DFIntDebugUIScale" &&
                                    property.Name != "FFlagDebugTransparency" &&
                                    property.Name != "FFlagDebugCustomFontImage" &&
                                    property.Name != "FFlagDebugCustomCursorImage")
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

                // Récupérer les valeurs
                settings["FFlagDebugCustomFont"] = CustomFontToggle.IsChecked == true ? 1 : 0;
                
                if (int.TryParse(FontSizeTextBox.Text, out int fontSizeValue))
                    settings["DFIntDebugFontSize"] = fontSizeValue;
                
                settings["FFlagDebugFontFamily"] = FontFamilyTextBox.Text;
                settings["FFlagDebugCustomCursor"] = CustomCursorToggle.IsChecked == true ? 1 : 0;
                
                if (int.TryParse(CursorSizeTextBox.Text, out int cursorSizeValue))
                    settings["DFIntDebugCursorSize"] = cursorSizeValue;
                
                settings["FFlagDebugCursorAssetId"] = CursorAssetIdTextBox.Text;
                
                if (int.TryParse(UiScaleTextBox.Text, out int uiScaleValue))
                    settings["DFIntDebugUIScale"] = uiScaleValue;
                
                settings["FFlagDebugTransparency"] = TransparencyToggle.IsChecked == true ? 1 : 0;

                // Copier les fichiers personnalisés
                if (!string.IsNullOrEmpty(_selectedFontPath))
                {
                    CopyFileToRobloxFolder(_selectedFontPath, "Content", "CustomFont.ttf");
                    settings["FFlagDebugCustomFontPath"] = "Content/CustomFont.ttf";
                }

                if (!string.IsNullOrEmpty(_selectedFontImagePath))
                {
                    CopyFileToRobloxFolder(_selectedFontImagePath, "Content", "CustomFontImage.png");
                    settings["FFlagDebugCustomFontImagePath"] = "Content/CustomFontImage.png";
                }

                if (!string.IsNullOrEmpty(_selectedCursorPath))
                {
                    CopyFileToRobloxFolder(_selectedCursorPath, "Content", "CustomCursor.cur");
                    settings["FFlagDebugCustomCursorPath"] = "Content/CustomCursor.cur";
                }

                if (!string.IsNullOrEmpty(_selectedCursorImagePath))
                {
                    CopyFileToRobloxFolder(_selectedCursorImagePath, "Content", "CustomCursorImage.png");
                    settings["FFlagDebugCustomCursorImagePath"] = "Content/CustomCursorImage.png";
                }

                JsonSerializerOptions options = new JsonSerializerOptions
                {
                    WriteIndented = true
                };

                string jsonOutput = JsonSerializer.Serialize(settings, options);
                File.WriteAllText(settingsFilePath, jsonOutput);

                MainWindow.ShowNotification("Succès", "Personnalisation appliquée avec succès !");
            }
            catch (Exception ex)
            {
                MainWindow.ShowNotification("Erreur", $"Erreur lors de la sauvegarde : {ex.Message}");
            }
        }

        private void BrowseFont_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Font Files (*.ttf;*.otf)|*.ttf;*.otf|All Files (*.*)|*.*",
                Title = "Select Font File"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                _selectedFontPath = openFileDialog.FileName;
                FontFamilyTextBox.Text = Path.GetFileNameWithoutExtension(openFileDialog.FileName);
                MainWindow.ShowNotification("Info", $"Font sélectionné : {Path.GetFileName(openFileDialog.FileName)}");
            }
        }

        private void SelectFontImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Image Files (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp|All Files (*.*)|*.*",
                Title = "Select Font Image"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                _selectedFontImagePath = openFileDialog.FileName;
                MainWindow.ShowNotification("Info", $"Image de font sélectionné : {Path.GetFileName(openFileDialog.FileName)}");
            }
        }

        private void BrowseCursor_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Cursor Files (*.cur;*.ani)|*.cur;*.ani|Image Files (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp|All Files (*.*)|*.*",
                Title = "Select Cursor File"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                _selectedCursorPath = openFileDialog.FileName;
                CursorAssetIdTextBox.Text = Path.GetFileNameWithoutExtension(openFileDialog.FileName);
                MainWindow.ShowNotification("Info", $"Curseur sélectionné : {Path.GetFileName(openFileDialog.FileName)}");
            }
        }

        private void SelectCursorImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Image Files (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp|Cursor Files (*.cur;*.ani)|*.cur;*.ani|All Files (*.*)|*.*",
                Title = "Select Cursor Image"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                _selectedCursorImagePath = openFileDialog.FileName;
                MainWindow.ShowNotification("Info", $"Image de curseur sélectionné : {Path.GetFileName(openFileDialog.FileName)}");
            }
        }

        private void CopyFileToRobloxFolder(string sourcePath, string destinationFolder, string destinationFileName)
        {
            try
            {
                if (_clientSettingsPath == null)
                    return;

                string destinationPath = Path.Combine(_clientSettingsPath, destinationFolder);
                
                if (!Directory.Exists(destinationPath))
                {
                    Directory.CreateDirectory(destinationPath);
                }

                string destFilePath = Path.Combine(destinationPath, destinationFileName);
                File.Copy(sourcePath, destFilePath, true);
            }
            catch (Exception ex)
            {
                MainWindow.ShowNotification("Erreur", $"Erreur lors de la copie du fichier : {ex.Message}");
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
    }
}
