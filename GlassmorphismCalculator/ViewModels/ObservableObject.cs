using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace GlassmorphismCalculator.ViewModels
{
    /// <summary>
    /// Базовый класс для всех ViewModel, который реализует интерфейс INotifyPropertyChanged.
    /// Это позволяет элементам интерфейса (View) автоматически обновляться при изменении данных во ViewModel.
    /// </summary>
    public class ObservableObject : INotifyPropertyChanged
    {
        /// <summary>
        /// Событие, которое возникает при изменении значения свойства.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Метод для вызова события PropertyChanged.
        /// </summary>
        /// <param name="propertyName">Имя изменившегося свойства. 
        /// Атрибут [CallerMemberName] автоматически подставляет имя свойства, из которого вызван метод.</param>
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
