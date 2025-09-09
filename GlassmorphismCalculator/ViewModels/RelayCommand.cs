using System;
using System.Windows.Input;

namespace GlassmorphismCalculator.ViewModels
{
    /// <summary>
    /// Простая реализация интерфейса ICommand.
    /// Позволяет "обернуть" обычный метод во ViewModel в команду,
    /// к которой можно привязаться из XAML.
    /// </summary>
    public class RelayCommand : ICommand
    {
        private readonly Action<object> _execute;
        private readonly Predicate<object> _canExecute;

        /// <summary>
        /// Конструктор команды.
        /// </summary>
        /// <param name="execute">Действие, которое нужно выполнить.</param>
        /// <param name="canExecute">Функция, которая проверяет, можно ли выполнить действие.</param>
        public RelayCommand(Action<object> execute, Predicate<object> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        /// <summary>
        /// Событие, которое WPF слушает, чтобы узнать, изменилось ли состояние CanExecute.
        /// </summary>
        public event EventHandler CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }

        /// <summary>
        /// Метод, определяющий, может ли команда выполняться в данный момент.
        /// </summary>
        public bool CanExecute(object parameter)
        {
            return _canExecute == null || _canExecute(parameter);
        }

        /// <summary>
        /// Метод, который выполняет логику команды.
        /// </summary>
        public void Execute(object parameter)
        {
            _execute(parameter);
        }
    }
}
