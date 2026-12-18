using System;
using DataAccessLayer;

namespace BusinessLogic
{
    /// <summary>Обеспечивает общую транзакцию и уведомление только после успешного завершения изменения.</summary>
    public abstract class ShopServiceBase
    {
        /// <summary>Единая транзакционная сессия службы.</summary>
        protected readonly IUnitOfWork unit;
        /// <summary>Возникает после успешного изменения данных, но не после отката.</summary>
        public event EventHandler Changed;
        /// <summary>Передаёт сессию наследнику.</summary>
        /// <param name="unit">Общий Unit of Work.</param>
        protected ShopServiceBase(IUnitOfWork unit)
        {
            if (unit == null)
                throw new ArgumentNullException(nameof(unit));
            this.unit = unit;
        }

        /// <summary>Выполняет атомарное изменение и уведомляет подписчиков после фиксации.</summary>
        /// <param name="action">Операции внутри общей транзакции.</param>
        protected void Execute(Action action)
        {
            unit.Execute(action);
            Changed?.Invoke(this, EventArgs.Empty);
        }
    }
}
