using System;
namespace Model
{
    /// <summary>Покупатель магазина; пароль и авторизация в учебном проекте не используются.</summary>
    public class User : DomainObject
    {

        /// <summary>Уникальное имя покупателя.</summary>
        public string Name { get; set; }
    }
}
