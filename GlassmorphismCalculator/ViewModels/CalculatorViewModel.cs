using System.Data;
using System.Windows; // Добавлено для доступа к Application
using System.Windows.Input;

namespace GlassmorphismCalculator.ViewModels
{
    public class CalculatorViewModel : ObservableObject
    {
        private string _displayText = "0";
        private string _previousCalculationText = ""; // Новое свойство для истории
        private bool _isNewCalculation = true;

        public string DisplayText
        {
            get => _displayText;
            set
            {
                _displayText = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Свойство для отображения предыдущего вычисления (истории).
        /// </summary>
        public string PreviousCalculationText
        {
            get => _previousCalculationText;
            set
            {
                _previousCalculationText = value;
                OnPropertyChanged();
            }
        }

        // --- Команды ---
        public ICommand AppendCharacterCommand { get; }
        public ICommand OperatorCommand { get; }
        public ICommand ClearCommand { get; }
        public ICommand BackspaceCommand { get; }
        public ICommand CalculateCommand { get; }
        public ICommand ExitCommand { get; } // Новая команда для выхода

        public CalculatorViewModel()
        {
            AppendCharacterCommand = new RelayCommand(AppendCharacter);
            OperatorCommand = new RelayCommand(AppendOperator);
            ClearCommand = new RelayCommand(Clear);
            BackspaceCommand = new RelayCommand(Backspace);
            CalculateCommand = new RelayCommand(Calculate);
            ExitCommand = new RelayCommand(ExitApplication); // Инициализация команды
        }

        private void AppendCharacter(object parameter)
        {
            var character = parameter as string;
            if (_isNewCalculation || DisplayText == "0")
            {
                // Если было произведено вычисление, очищаем историю перед вводом нового числа
                if (_isNewCalculation)
                {
                    PreviousCalculationText = "";
                }
                DisplayText = character;
                _isNewCalculation = false;
            }
            else
            {
                DisplayText += character;
            }
        }

        private void AppendOperator(object parameter)
        {
            var op = parameter as string;
            if (!string.IsNullOrEmpty(DisplayText) && !"/*-+".Contains(DisplayText.Substring(DisplayText.Length - 1)))
            {
                DisplayText += op;
                _isNewCalculation = false;
            }
        }

        private void Clear(object parameter)
        {
            DisplayText = "0";
            PreviousCalculationText = ""; // Также очищаем историю
            _isNewCalculation = true;
        }

        private void Backspace(object parameter)
        {
            if (DisplayText.Length > 1)
            {
                DisplayText = DisplayText.Substring(0, DisplayText.Length - 1);
            }
            else
            {
                DisplayText = "0";
                _isNewCalculation = true;
            }
        }

        private void Calculate(object parameter)
        {
            try
            {
                // Перед вычислением сохраняем текущее выражение в историю
                PreviousCalculationText = DisplayText + " =";
                var result = new DataTable().Compute(DisplayText, null).ToString();
                DisplayText = result;
                _isNewCalculation = true;
            }
            catch
            {
                PreviousCalculationText = ""; // Очищаем историю в случае ошибки
                DisplayText = "Error";
                _isNewCalculation = true;
            }
        }

        /// <summary>
        /// Метод для закрытия приложения.
        /// </summary>
        private void ExitApplication(object parameter)
        {
            Application.Current.Shutdown();
        }
    }
}

