using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;

namespace VeloFlag.Controls
{
    public partial class NotificationControl : UserControl
    {
        public NotificationControl()
        {
            InitializeComponent();
            this.Loaded += NotificationControl_Loaded;
        }

        private void NotificationControl_Loaded(object sender, RoutedEventArgs e)
        {
            // Animation d'entrée
            DoubleAnimation fadeInAnimation = new DoubleAnimation
            {
                From = 0,
                To = 1,
                Duration = TimeSpan.FromMilliseconds(300),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };
            
            this.BeginAnimation(OpacityProperty, fadeInAnimation);
        }

        public void SetNotification(string title, string message)
        {
            TitleText.Text = title;
            MessageText.Text = message;
        }

        public void Close()
        {
            // Animation de sortie
            DoubleAnimation fadeOutAnimation = new DoubleAnimation
            {
                From = 1,
                To = 0,
                Duration = TimeSpan.FromMilliseconds(300),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn }
            };

            fadeOutAnimation.Completed += (s, e) =>
            {
                if (this.Parent is Panel parent)
                {
                    parent.Children.Remove(this);
                }
            };

            this.BeginAnimation(OpacityProperty, fadeOutAnimation);
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
