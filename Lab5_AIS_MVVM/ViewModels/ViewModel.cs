using System.ComponentModel;

namespace ViewModels
{
    /// <summary>Предоставляет уведомления об изменениях свойств модели представления.</summary>
    public abstract class ViewModel : INotifyPropertyChanged
    {
        /// <summary>Возникает после изменения свойства модели представления.</summary>
        public event PropertyChangedEventHandler PropertyChanged;
        /// <summary>Обновляет привязку указанного свойства.</summary>
        /// <param name = "propertyName">Название изменённого свойства.</param>
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
