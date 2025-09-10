using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace GlassmorphismCalculator
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml.
    /// В этом варианте вся логика калькулятора находится здесь, в code-behind,
    /// без использования паттерна MVVM.
    /// </summary>
    public partial class MainWindow : Window
    {
        // --- Поля класса ---

        // Строка для хранения текущего выражения, которое вводит пользователь.
        private string _currentCalculation = "0";

        // Флаг, который показывает, что было произведено вычисление (нажата кнопка "=").
        // Это нужно, чтобы следующее нажатие цифры начинало новый ввод, а не добавлялось к результату.
        private bool _isNewCalculation = true;

        // --- Конструктор окна ---
        public MainWindow()
        {
            // Этот метод инициализирует все компоненты, определенные в XAML файле.
            InitializeComponent();
            // Устанавливаем начальное значение "0" на дисплее при запуске.
            DisplayTextBlock.Text = _currentCalculation;
        }

        // --- Обработчики событий кнопок ---

        /// <summary>
        /// Общий обработчик для всех кнопок с цифрами (0-9) и десятичной точки (.).
        /// </summary>
        private void NumberButton_Click(object sender, RoutedEventArgs e)
        {
            // Приводим отправителя события (sender) к типу Button.
            var button = sender as Button;
            if (button == null) return; // Если по какой-то причине это не кнопка, выходим.

            // Получаем текст с кнопки (например, "7" или ".").
            string character = button.Content.ToString();

            // Если это начало нового вычисления или на экране "0",
            // мы заменяем текущее значение на символ с кнопки.
            if (_isNewCalculation || DisplayTextBlock.Text == "0")
            {
                // Если предыдущее действие было вычислением, очищаем историю.
                if (_isNewCalculation)
                {
                    HistoryTextBlock.Text = "";
                }
                _currentCalculation = character;
                _isNewCalculation = false; // Сбрасываем флаг, т.к. начался новый ввод.
            }
            else // Иначе, просто добавляем символ к текущей строке.
            {
                // Дополнительная проверка, чтобы нельзя было ввести несколько точек.
                if (character == "." && _currentCalculation.Contains("."))
                {
                    return; // Если точка уже есть, ничего не делаем.
                }
                _currentCalculation += character;
            }

            // Обновляем текст на главном дисплее.
            DisplayTextBlock.Text = _currentCalculation;
        }

        /// <summary>
        /// Общий обработчик для кнопок операторов (+, -, *, /).
        /// </summary>
        private void OperatorButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button == null) return;

            string op = button.Content.ToString();

            // Проверяем, что строка не пустая и последний символ - не другой оператор.
            // Это предотвращает ввод нескольких операторов подряд, например "5++" или "8-*".
            if (!string.IsNullOrEmpty(_currentCalculation) && !"/*-+".Contains(_currentCalculation.Substring(_currentCalculation.Length - 1)))
            {
                _currentCalculation += op;
                _isNewCalculation = false; // Ввод продолжается, это не новое вычисление.
                DisplayTextBlock.Text = _currentCalculation;
            }
        }

        /// <summary>
        /// Обработчик для кнопки вычисления результата (=).
        /// </summary>
        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Перед вычислением сохраняем всё выражение в текстовый блок истории.
                HistoryTextBlock.Text = _currentCalculation + " =";

                // Используем метод Compute из класса DataTable для безопасного вычисления выражения.
                // Это простой способ выполнить математическую операцию из строки без написания сложного парсера.
                var result = new DataTable().Compute(_currentCalculation, null).ToString();

                _currentCalculation = result;
                DisplayTextBlock.Text = _currentCalculation;
                _isNewCalculation = true; // Устанавливаем флаг, чтобы следующее нажатие цифры начало новый расчет.
            }
            catch
            {
                // Если в выражении ошибка (например, "5+"), перехватываем исключение.
                HistoryTextBlock.Text = ""; // Очищаем историю.
                DisplayTextBlock.Text = "Error"; // Показываем ошибку на дисплее.
                _currentCalculation = "0"; // Внутренне сбрасываем состояние.
                _isNewCalculation = true;
            }
        }

        /// <summary>
        /// Обработчик для кнопки полной очистки (C).
        /// </summary>
        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            _currentCalculation = "0";
            HistoryTextBlock.Text = ""; // Также очищаем и историю.
            DisplayTextBlock.Text = _currentCalculation;
            _isNewCalculation = true; // Готовы к новому вычислению.
        }

        /// <summary>
        /// Обработчик для кнопки удаления последнего символа (⌫).
        /// </summary>
        private void BackspaceButton_Click(object sender, RoutedEventArgs e)
        {
            // Если в строке больше одного символа, просто удаляем последний.
            if (_currentCalculation.Length > 1)
            {
                _currentCalculation = _currentCalculation.Substring(0, _currentCalculation.Length - 1);
            }
            // Если остался только один символ, заменяем его на "0".
            else
            {
                _currentCalculation = "0";
                _isNewCalculation = true;
            }
            DisplayTextBlock.Text = _currentCalculation;
        }

        /// <summary>
        /// Обработчик для кнопки процента (%).
        /// </summary>
        private void PercentButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Вычисляем текущее выражение.
                var result = new DataTable().Compute(_currentCalculation, null);
                // Делим результат на 100, чтобы получить процент.
                _currentCalculation = (Convert.ToDouble(result) / 100).ToString();
                DisplayTextBlock.Text = _currentCalculation;
                // Не устанавливаем _isNewCalculation, чтобы можно было продолжить операцию (напр. "50% * 2").
            }
            catch
            {
                // Обработка ошибки, если выражение некорректно.
                DisplayTextBlock.Text = "Error";
                _currentCalculation = "0";
                _isNewCalculation = true;
            }
        }

        /// <summary>
        /// Обработчик для кнопки закрытия приложения (✕).
        /// </summary>
        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            // Корректно завершает работу приложения.
            Application.Current.Shutdown();
        }


        // --- Логика поведения окна ---

        /// <summary>
        /// Позволяет перетаскивать окно зажатой левой кнопкой мыши.
        /// </summary>
        private void Border_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                this.DragMove();
            }
        }
    }
}
