using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using VeloFlag.Controls;
using VeloFlag.Pages;

namespace VeloFlag
{
    /// <summary>
    /// Logique d'interaction pour MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private string? _robloxVersionPath;
        private string? _clientSettingsPath;
        private static MainWindow? _instance;
        private DispatcherTimer? _robloxMonitorTimer;

        public MainWindow()
        {
            try
            {
                InitializeComponent();
                Loaded += MainWindow_Loaded;

                // Rendre la fenêtre draggable
                this.MouseLeftButtonDown += MainWindow_MouseLeftButtonDown;

                // Charger la page Performance par défaut
                NavigateToPerformance(null, null);

                _instance = this;

                // Initialiser le timer de monitoring Roblox
                InitializeRobloxMonitor();
            }
            catch (Exception ex)
            {
                string errorMsg = $"Erreur lors de l'initialisation : {ex.Message}\n\nStack Trace : {ex.StackTrace}";
                File.WriteAllText("error_log.txt", errorMsg);
                
                // Afficher la notification après que l'instance soit définie
                _instance = this;
                ShowNotification("Erreur critique", errorMsg);
            }
        }

        /// <summary>
        /// Affiche une notification custom
        /// </summary>
        public static void ShowNotification(string title, string message)
        {
            if (_instance == null)
                return;

            _instance.Dispatcher.Invoke(() =>
            {
                var notification = new NotificationControl();
                notification.SetNotification(title, message);
                
                _instance.NotificationContainer.Items.Add(notification);

                // Fermer automatiquement après 3 secondes
                var timer = new DispatcherTimer
                {
                    Interval = TimeSpan.FromSeconds(3)
                };
                timer.Tick += (s, e) =>
                {
                    timer.Stop();
                    notification.Close();
                    _instance.NotificationContainer.Items.Remove(notification);
                };
                timer.Start();
            });
        }

        /// <summary>
        /// Permet de déplacer la fenêtre en cliquant et glissant
        /// </summary>
        private void MainWindow_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (e.ButtonState == System.Windows.Input.MouseButtonState.Pressed)
            {
                this.DragMove();
            }
        }

        /// <summary>
        /// Événement déclenché au chargement de la fenêtre
        /// </summary>
        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                // Détecter automatiquement le dossier Roblox
                DetectRobloxInstallation();
            }
            catch (Exception ex)
            {
                ShowNotification("Erreur", $"Erreur lors du chargement : {ex.Message}");
            }
        }

        /// <summary>
        /// Navigation vers la page Performance
        /// </summary>
        private void NavigateToPerformance(object sender, RoutedEventArgs e)
        {
            PageTitle.Text = "Performance Settings";
            PageSubtitle.Text = "Configure your Roblox performance flags";
            PageContent.Content = new PerformancePage();
            SaveButton.Visibility = Visibility.Visible;
        }

        /// <summary>
        /// Navigation vers la page Graphics
        /// </summary>
        private void NavigateToGraphics(object sender, RoutedEventArgs e)
        {
            PageTitle.Text = "Graphics Settings";
            PageSubtitle.Text = "Configure your Roblox graphics flags";
            PageContent.Content = new GraphicsPage();
            SaveButton.Visibility = Visibility.Visible;
        }

        /// <summary>
        /// Navigation vers la page Network
        /// </summary>
        private void NavigateToNetwork(object sender, RoutedEventArgs e)
        {
            PageTitle.Text = "Network Settings";
            PageSubtitle.Text = "Configure your Roblox network flags";
            PageContent.Content = new NetworkPage();
            SaveButton.Visibility = Visibility.Visible;
        }

        /// <summary>
        /// Navigation vers la page JSON Editor
        /// </summary>
        private void NavigateToJsonEditor(object sender, RoutedEventArgs e)
        {
            PageTitle.Text = "JSON Editor";
            PageSubtitle.Text = "Edit ClientAppSettings.json directly";
            PageContent.Content = new JsonEditorPage();
            SaveButton.Visibility = Visibility.Collapsed;
        }

        /// <summary>
        /// Navigation vers la page DLL Manager
        /// </summary>
        private void NavigateToDllManager(object sender, RoutedEventArgs e)
        {
            PageTitle.Text = "DLL Manager";
            PageSubtitle.Text = "Manage Roblox DLLs and FastFlags files";
            PageContent.Content = new DllManagerPage();
            SaveButton.Visibility = Visibility.Collapsed;
        }

        /// <summary>
        /// Navigation vers la page Skybox
        /// </summary>
        private void NavigateToSkybox(object sender, RoutedEventArgs e)
        {
            PageTitle.Text = "Skybox Settings";
            PageSubtitle.Text = "Configure custom skybox with asset ID";
            PageContent.Content = new SkyboxPage();
            SaveButton.Visibility = Visibility.Collapsed;
        }

        /// <summary>
        /// Navigation vers la page Customization
        /// </summary>
        private void NavigateToCustomization(object sender, RoutedEventArgs e)
        {
            PageTitle.Text = "Customization";
            PageSubtitle.Text = "Configure fonts, cursors and UI settings";
            PageContent.Content = new CustomizationPage();
            SaveButton.Visibility = Visibility.Collapsed;
        }

        /// <summary>
        /// Détecte automatiquement le dossier d'installation le plus récent de Roblox
        /// </summary>
        private void DetectRobloxInstallation()
        {
            try
            {
                // Chemin vers le dossier des versions Roblox
                string robloxVersionsPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "Roblox",
                    "Versions"
                );

                // Vérifier si le dossier existe
                if (!Directory.Exists(robloxVersionsPath))
                {
                    UpdateStatus("Dossier Roblox introuvable", false);
                    return;
                }

                // Chercher le dossier le plus récent contenant RobloxPlayerBeta.exe
                _robloxVersionPath = FindLatestRobloxVersion(robloxVersionsPath);

                if (_robloxVersionPath == null)
                {
                    UpdateStatus("Aucune version Roblox valide trouvée", false);
                    return;
                }

                // Définir le chemin vers ClientSettings
                _clientSettingsPath = Path.Combine(_robloxVersionPath, "ClientSettings");

                // Créer le dossier ClientSettings s'il n'existe pas
                if (!Directory.Exists(_clientSettingsPath))
                {
                    Directory.CreateDirectory(_clientSettingsPath);
                }

                UpdateStatus($"Roblox détecté : {Path.GetFileName(_robloxVersionPath)}", true);
            }
            catch (Exception ex)
            {
                UpdateStatus($"Erreur lors de la détection : {ex.Message}", false);
            }
        }

        /// <summary>
        /// Trouve la version la plus récente de Roblox contenant RobloxPlayerBeta.exe
        /// </summary>
        private string? FindLatestRobloxVersion(string versionsPath)
        {
            string? latestVersionPath = null;
            DateTime latestWriteTime = DateTime.MinValue;

            foreach (string versionDir in Directory.GetDirectories(versionsPath))
            {
                string playerExePath = Path.Combine(versionDir, "RobloxPlayerBeta.exe");

                // Vérifier si le dossier contient l'exécutable
                if (File.Exists(playerExePath))
                {
                    DirectoryInfo dirInfo = new DirectoryInfo(versionDir);

                    // Comparer les dates de modification pour trouver la plus récente
                    if (dirInfo.LastWriteTime > latestWriteTime)
                    {
                        latestWriteTime = dirInfo.LastWriteTime;
                        latestVersionPath = versionDir;
                    }
                }
            }

            return latestVersionPath;
        }

        /// <summary>
        /// Met à jour le label de statut
        /// </summary>
        private void UpdateStatus(string message, bool isSuccess)
        {
            StatusRobloxLabel.Text = message;
            
            // Mettre à jour la couleur de l'indicateur
            var indicator = this.FindName("StatusIndicator") as System.Windows.Shapes.Ellipse;
            if (indicator != null)
            {
                indicator.Fill = isSuccess 
                    ? new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(76, 175, 80))
                    : new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(244, 67, 54));
                
                indicator.Effect = new System.Windows.Media.Effects.DropShadowEffect
                {
                    Color = isSuccess 
                        ? System.Windows.Media.Color.FromRgb(76, 175, 80)
                        : System.Windows.Media.Color.FromRgb(244, 67, 54),
                    BlurRadius = 8,
                    ShadowDepth = 0,
                    Opacity = 0.6
                };
            }
        }

        /// <summary>
        /// Événement déclenché lors du clic sur le bouton Sauvegarder
        /// </summary>
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // La sauvegarde est gérée par chaque page individuellement
            ShowNotification("Info", "Les modifications sont sauvegardées automatiquement par chaque page.");
        }

        /// <summary>
        /// Événement déclenché lors du clic sur le bouton Fermer
        /// </summary>
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// Événement déclenché lors du clic sur le bouton Launch Roblox
        /// </summary>
        private void LaunchRoblox_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_robloxVersionPath == null)
                {
                    ShowNotification("Erreur", "Roblox n'est pas détecté. Veuillez installer Roblox d'abord.");
                    return;
                }

                string robloxExePath = Path.Combine(_robloxVersionPath, "RobloxPlayerBeta.exe");

                if (!File.Exists(robloxExePath))
                {
                    ShowNotification("Erreur", "RobloxPlayerBeta.exe introuvable.");
                    return;
                }

                // Appliquer les FastFlags automatiquement avant le lancement
                ApplyFastFlagsAutomatically();

                System.Diagnostics.Process.Start(robloxExePath);
                ShowNotification("Succès", "Roblox a été lancé avec succès !");
            }
            catch (Exception ex)
            {
                ShowNotification("Erreur", $"Impossible de lancer Roblox : {ex.Message}");
            }
        }

        /// <summary>
        /// Initialise le timer de monitoring de Roblox
        /// </summary>
        private void InitializeRobloxMonitor()
        {
            _robloxMonitorTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(2)
            };
            _robloxMonitorTimer.Tick += MonitorRobloxProcess;
            _robloxMonitorTimer.Start();
        }

        /// <summary>
        /// Surveille le processus Roblox et applique les FastFlags automatiquement
        /// </summary>
        private void MonitorRobloxProcess(object? sender, EventArgs e)
        {
            try
            {
                Process[] processes = Process.GetProcessesByName("RobloxPlayerBeta");
                
                if (processes.Length > 0)
                {
                    // Roblox est en cours d'exécution
                    ApplyFastFlagsAutomatically();
                }
            }
            catch (Exception ex)
            {
                // Ignorer les erreurs de monitoring
            }
        }

        /// <summary>
        /// Applique automatiquement les FastFlags quand Roblox est détecté
        /// </summary>
        private void ApplyFastFlagsAutomatically()
        {
            try
            {
                if (_clientSettingsPath == null || !Directory.Exists(_clientSettingsPath))
                {
                    return;
                }

                string jsonPath = Path.Combine(_clientSettingsPath, "ClientAppSettings.json");
                
                if (!File.Exists(jsonPath))
                {
                    return;
                }

                // Lire le fichier JSON existant
                string jsonContent = File.ReadAllText(jsonPath);
                var jsonData = JsonSerializer.Deserialize<Dictionary<string, object>>(jsonContent);

                if (jsonData == null)
                {
                    return;
                }

                // Appliquer les FastFlags par défaut si nécessaires
                bool modified = false;

                if (!jsonData.ContainsKey("FFlagDebugGraphicsDisableDeferredFogAndWater"))
                {
                    jsonData["FFlagDebugGraphicsDisableDeferredFogAndWater"] = true;
                    modified = true;
                }

                if (!jsonData.ContainsKey("FFlagDebugGraphicsDisableVulkan"))
                {
                    jsonData["FFlagDebugGraphicsDisableVulkan"] = false;
                    modified = true;
                }

                if (!jsonData.ContainsKey("FFlagDebugGraphicsForceModernDX11"))
                {
                    jsonData["FFlagDebugGraphicsForceModernDX11"] = true;
                    modified = true;
                }

                if (modified)
                {
                    string updatedJson = JsonSerializer.Serialize(jsonData, new JsonSerializerOptions { WriteIndented = true });
                    File.WriteAllText(jsonPath, updatedJson);
                }
            }
            catch (Exception ex)
            {
                // Ignorer les erreurs d'application automatique
            }
        }
    }
}
