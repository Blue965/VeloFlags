using System.Windows;
using System.Windows.Controls;

namespace VeloFlag.Pages
{
    public partial class PerformancePage : UserControl
    {
        public PerformancePage()
        {
            InitializeComponent();
        }

        private void FpsSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (FpsSliderValue == null || FpsTextBox == null)
                return;

            int fpsValue = (int)e.NewValue;
            FpsSliderValue.Text = $"{fpsValue} FPS";
            FpsTextBox.Text = fpsValue.ToString();
        }
    }
}
