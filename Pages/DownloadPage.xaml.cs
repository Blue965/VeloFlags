using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;

namespace VeloFlag.Pages
{
    public partial class DownloadPage : UserControl
    {
        public DownloadPage()
        {
            InitializeComponent();
        }

        private void DownloadWindows_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Simuler le téléchargement (dans une vraie application, ce serait un lien réel)
                MainWindow.ShowNotification("Info", "Téléchargement de la version Windows démarré...");
                
                // Ouvrir le dossier de l'application
                Process.Start(new ProcessStartInfo
                {
                    FileName = AppDomain.CurrentDomain.BaseDirectory,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MainWindow.ShowNotification("Erreur", $"Erreur : {ex.Message}");
            }
        }

        private void DownloadPortable_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                MainWindow.ShowNotification("Info", "Téléchargement de la version portable démarré...");
                
                Process.Start(new ProcessStartInfo
                {
                    FileName = AppDomain.CurrentDomain.BaseDirectory,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MainWindow.ShowNotification("Erreur", $"Erreur : {ex.Message}");
            }
        }

        private void ViewGitHub_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "https://github.com",
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MainWindow.ShowNotification("Erreur", $"Erreur : {ex.Message}");
            }
        }
    }
}
