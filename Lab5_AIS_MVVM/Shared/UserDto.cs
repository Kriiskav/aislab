using System;

namespace Shared
{
    /// <summary>Данные UserDto для отображения без связи с ORM.</summary>
    public class UserDto : NotifyDto
    {
        private int id;
        /// <summary>Постоянный ключ записи; ноль используется для создания новой записи.</summary>
        public int Id
        {
            get
            {
                return id;
            }

            set
            {
                if (id == value)
                {
                    return;
                }

                id = value;
                OnPropertyChanged(nameof(Id));
            }
        }

        private string name;
        /// <summary>Название товара либо имя покупателя, введённое пользователем.</summary>
        public string Name
        {
            get
            {
                return name;
            }

            set
            {
                if (name == value)
                {
                    return;
                }

                name = value;
                OnPropertyChanged(nameof(Name));
            }
        }
    }
}
