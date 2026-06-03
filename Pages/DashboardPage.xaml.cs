using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace VeloFlag.Pages
{
    public partial class DashboardPage : UserControl
    {
        public DashboardPage()
        {
            InitializeComponent();
            Loaded += DashboardPage_Loaded;
        }

        private void DashboardPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadDashboard();
        }

        private void LoadDashboard()
        {
            try
            {
                string dashboardPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "dashboard", "index.html");

                if (File.Exists(dashboardPath))
                {
                    DashboardBrowser.Navigate(new Uri(dashboardPath));
                }
                else
                {
                    // Créer le dossier dashboard s'il n'existe pas
                    string dashboardDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "dashboard");
                    Directory.CreateDirectory(dashboardDir);

                    // Créer le fichier index.html
                    CreateDashboardHtml(dashboardDir);

                    DashboardBrowser.Navigate(new Uri(Path.Combine(dashboardDir, "index.html")));
                }
            }
            catch (Exception ex)
            {
                MainWindow.ShowNotification("Erreur", $"Erreur lors du chargement du dashboard : {ex.Message}");
            }
        }

        private void CreateDashboardHtml(string dashboardDir)
        {
            string htmlContent = @"
<!DOCTYPE html>
<html lang='fr'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>VeloFlag Dashboard</title>
    <style>
        * {
            margin: 0;
            padding: 0;
            box-sizing: border-box;
        }

        body {
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            background: linear-gradient(135deg, #0A0A0F 0%, #12121A 50%, #1A1A25 100%);
            color: #E0E0E0;
            min-height: 100vh;
            padding: 20px;
        }

        .container {
            max-width: 1200px;
            margin: 0 auto;
        }

        .header {
            background: rgba(26, 26, 37, 0.8);
            backdrop-filter: blur(10px);
            border-radius: 16px;
            padding: 30px;
            margin-bottom: 30px;
            border: 1px solid rgba(255, 0, 85, 0.2);
            box-shadow: 0 8px 32px rgba(0, 0, 0, 0.3);
        }

        .header h1 {
            color: white;
            font-size: 32px;
            font-weight: bold;
            margin-bottom: 10px;
        }

        .header p {
            color: #666666;
            font-size: 14px;
        }

        .security-badge {
            display: inline-flex;
            align-items: center;
            background: rgba(76, 175, 80, 0.2);
            border: 1px solid rgba(76, 175, 80, 0.5);
            border-radius: 8px;
            padding: 8px 16px;
            margin-top: 15px;
        }

        .security-badge span {
            color: #4CAF50;
            font-size: 13px;
            font-weight: 500;
        }

        .grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(300px, 1fr));
            gap: 20px;
            margin-bottom: 30px;
        }

        .card {
            background: rgba(26, 26, 37, 0.8);
            backdrop-filter: blur(10px);
            border-radius: 12px;
            padding: 25px;
            border: 1px solid rgba(255, 0, 85, 0.1);
            box-shadow: 0 4px 16px rgba(0, 0, 0, 0.2);
            transition: transform 0.3s ease, box-shadow 0.3s ease;
        }

        .card:hover {
            transform: translateY(-5px);
            box-shadow: 0 8px 24px rgba(255, 0, 85, 0.2);
        }

        .card h3 {
            color: white;
            font-size: 18px;
            font-weight: 600;
            margin-bottom: 15px;
        }

        .card p {
            color: #888888;
            font-size: 13px;
            line-height: 1.6;
        }

        .card .icon {
            font-size: 32px;
            margin-bottom: 15px;
        }

        .download-section {
            background: rgba(26, 26, 37, 0.8);
            backdrop-filter: blur(10px);
            border-radius: 16px;
            padding: 30px;
            border: 1px solid rgba(255, 0, 85, 0.2);
            box-shadow: 0 8px 32px rgba(0, 0, 0, 0.3);
        }

        .download-section h2 {
            color: white;
            font-size: 24px;
            font-weight: bold;
            margin-bottom: 20px;
        }

        .download-button {
            display: inline-block;
            background: linear-gradient(135deg, #FF0055 0%, #FF3366 50%, #FF5588 100%);
            color: white;
            padding: 15px 40px;
            border-radius: 8px;
            text-decoration: none;
            font-weight: 600;
            font-size: 14px;
            transition: opacity 0.3s ease;
            margin-right: 15px;
            margin-bottom: 15px;
        }

        .download-button:hover {
            opacity: 0.9;
        }

        .warning-box {
            background: rgba(255, 152, 0, 0.1);
            border: 1px solid rgba(255, 152, 0, 0.3);
            border-radius: 12px;
            padding: 20px;
            margin-top: 30px;
        }

        .warning-box h3 {
            color: #FF9800;
            font-size: 16px;
            font-weight: 600;
            margin-bottom: 10px;
        }

        .warning-box p {
            color: #E0E0E0;
            font-size: 13px;
            line-height: 1.6;
        }

        .warning-box ul {
            margin-left: 20px;
            margin-top: 10px;
        }

        .warning-box li {
            color: #E0E0E0;
            font-size: 13px;
            margin-bottom: 5px;
        }
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>🚀 VeloFlag Dashboard</h1>
            <p>Gestionnaire de FastFlags Roblox - 100% Légal et Sécurisé</p>
            <div class='security-badge'>
                <span>✅ Anti-Ban Garanti - Modification Fichiers Config Uniquement</span>
            </div>
        </div>

        <div class='grid'>
            <div class='card'>
                <div class='icon'>⚡</div>
                <h3>Performance</h3>
                <p>Optimisez les performances de Roblox avec des FPS unlock et des paramètres avancés.</p>
            </div>
            <div class='card'>
                <div class='icon'>🎨</div>
                <h3>Graphics</h3>
                <p>Personnalisez les graphismes avec des options de qualité, anti-aliasing et VSync.</p>
            </div>
            <div class='card'>
                <div class='icon'>🌐</div>
                <h3>Network</h3>
                <p>Améliorez la connexion réseau avec des optimisations de latence et de packet rate.</p>
            </div>
            <div class='card'>
                <div class='icon'>🌌</div>
                <h3>Skybox</h3>
                <p>Changez le ciel de Roblox avec des skybox personnalisées via ID d'asset.</p>
            </div>
            <div class='card'>
                <div class='icon'>✏️</div>
                <h3>Customization</h3>
                <p>Modifiez les fonts, curseurs et autres éléments d'interface personnalisés.</p>
            </div>
            <div class='card'>
                <div class='icon'>📝</div>
                <h3>JSON Editor</h3>
                <p>Éditez directement le fichier ClientAppSettings.json avec validation.</p>
            </div>
        </div>

        <div class='download-section'>
            <h2>📥 Télécharger VeloFlag</h2>
            <a href='#' class='download-button'>Télécharger Version Windows</a>
            <a href='#' class='download-button'>Télécharger Version Portable</a>
            <a href='#' class='download-button'>Voir sur GitHub</a>
        </div>

        <div class='warning-box'>
            <h3>⚠️ Garantie de Sécurité</h3>
            <p>VeloFlag est 100% légal et sécurisé. Voici pourquoi vous ne serez jamais banni :</p>
            <ul>
                <li>✅ Modification uniquement du fichier ClientAppSettings.json (fichier de configuration officiel)</li>
                <li>✅ Aucune injection de mémoire ou de code</li>
                <li>✅ Aucune modification des fichiers exécutables Roblox</li>
                <li>✅ Utilisation uniquement des flags officiels FastFlags de Roblox</li>
                <li>✅ Respect complet des conditions d'utilisation de Roblox</li>
                <li>✅ Open source et transparent</li>
            </ul>
        </div>
    </div>
</body>
</html>";

            File.WriteAllText(Path.Combine(dashboardDir, "index.html"), htmlContent);
        }

        private void DashboardBrowser_Navigated(object sender, NavigationEventArgs e)
        {
            // Navigation réussie
        }

        private void DashboardBrowser_NavigationFailed(object sender, NavigationFailedEventArgs e)
        {
            MainWindow.ShowNotification("Erreur", "Échec du chargement du dashboard");
        }
    }
}
