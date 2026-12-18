using System;
namespace Model
{
    /// <summary>Покупатель магазина; пароль и авторизация в учебном проекте не используются.</summary>
    public class User : IDomainObject
    {
        /// <summary>Идентификатор покупателя, назначаемый базой.</summary>
        public int Id { get; set; }

        /// <summary>Уникальное имя покупателя.</summary>
        public string Name { get; set; }
    }
}
