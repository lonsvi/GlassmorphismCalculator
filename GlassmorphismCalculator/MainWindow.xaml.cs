using System.Windows;
using System.Windows.Input;
using GlassmorphismCalculator.ViewModels; // Не забудь подключить пространство имен

namespace GlassmorphismCalculator
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Здесь мы могли бы установить DataContext, но мы сделали это в XAML.
            // Оба способа рабочие. XAML-способ часто предпочтительнее для дизайнеров.
            // --- ИСПРАВЛЕНИЕ: Раскомментируем эту строку, чтобы установить DataContext в коде. ---
            this.DataContext = new CalculatorViewModel();
        }

        // Этот метод относится чисто к поведению окна, поэтому его место здесь,
        // а не во ViewModel.
        private void Border_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                DragMove();
            }
        }
    }
}

