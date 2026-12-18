using System;

namespace Shared
{
    /// <summary>Данные UserDto для отображения без связи с ORM.</summary>
    public class UserDto
    {
        /// <summary>Постоянный ключ записи; ноль используется для создания новой записи.</summary>
        public int Id { get; set; }
        /// <summary>Название товара либо имя покупателя, введённое пользователем.</summary>
        public string Name { get; set; }
    }
}
