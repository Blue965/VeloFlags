using System;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace VeloFlag.Pages
{
    public partial class DllManagerPage : UserControl
    {
        private string? _robloxVersionPath;

        public DllManagerPage()
        {
            InitializeComponent();
            Loaded += DllManagerPage_Loaded;
        }

        private void DllManagerPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadDllInfo();
        }

        private void LoadDllInfo()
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
                    DllListText.Text = "Roblox non détecté";
                    FastFlagsPathText.Text = "Chemin introuvable";
                    return;
                }

                _robloxVersionPath = FindLatestRobloxVersion(robloxVersionsPath);

                if (_robloxVersionPath == null)
                {
                    DllListText.Text = "Aucune version Roblox trouvée";
                    FastFlagsPathText.Text = "Chemin introuvable";
                    return;
                }

                // Lister les DLLs
                string dllInfo = "DLLs Roblox détectées :\n\n";
                string[] dllFiles = Directory.GetFiles(_robloxVersionPath, "*.dll");
                
                foreach (string dll in dllFiles)
                {
                    dllInfo += $"• {Path.GetFileName(dll)}\n";
                }

                DllListText.Text = dllInfo;

                // Afficher le chemin des FastFlags
                string fastFlagsPath = Path.Combine(_robloxVersionPath, "ClientSettings", "ClientAppSettings.json");
                FastFlagsPathText.Text = fastFlagsPath;
            }
            catch (Exception ex)
            {
                DllListText.Text = $"Erreur : {ex.Message}";
                FastFlagsPathText.Text = "Erreur lors de la détection";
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

        private void OpenFolder_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_robloxVersionPath == null)
                {
                    MainWindow.ShowNotification("Erreur", "Roblox non détecté");
                    return;
                }

                string clientSettingsPath = Path.Combine(_robloxVersionPath, "ClientSettings");

                if (!Directory.Exists(clientSettingsPath))
                {
                    Directory.CreateDirectory(clientSettingsPath);
                }

                Process.Start(new ProcessStartInfo
                {
                    FileName = clientSettingsPath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MainWindow.ShowNotification("Erreur", $"Erreur : {ex.Message}");
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            LoadDllInfo();
        }

        private void Backup_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_robloxVersionPath == null)
                {
                    MainWindow.ShowNotification("Erreur", "Roblox non détecté");
                    return;
                }

                string sourcePath = Path.Combine(_robloxVersionPath, "ClientSettings", "ClientAppSettings.json");
                string backupPath = Path.Combine(_robloxVersionPath, "ClientSettings", $"ClientAppSettings_backup_{DateTime.Now:yyyyMMdd_HHmmss}.json");

                if (File.Exists(sourcePath))
                {
                    File.Copy(sourcePath, backupPath);
                    MainWindow.ShowNotification("Succès", "Backup créé avec succès !");
                }
                else
                {
                    MainWindow.ShowNotification("Info", "Aucun fichier ClientAppSettings.json à sauvegarder");
                }
            }
            catch (Exception ex)
            {
                MainWindow.ShowNotification("Erreur", $"Erreur : {ex.Message}");
            }
        }
    }
}
