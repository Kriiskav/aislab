using System.ComponentModel;

namespace Shared
{
    /// <summary>Сообщает привязкам WPF об изменении свойств DTO.</summary>
    public abstract class NotifyDto : INotifyPropertyChanged
    {
        /// <summary>Возникает после изменения свойства DTO.</summary>
        public event PropertyChangedEventHandler PropertyChanged;
        /// <summary>Уведомляет подписчиков об изменении указанного свойства.</summary>
        /// <param name = "propertyName">Название изменённого свойства.</param>
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
