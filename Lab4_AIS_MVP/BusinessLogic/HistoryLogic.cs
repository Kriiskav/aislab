using System.Collections.Generic;
using System.Linq;
using Model;
using DataAccessLayer;

namespace BusinessLogic
{
    /// <summary>Предоставляет просмотр истории без операций редактирования покупок.</summary>
    public class HistoryLogic : IHistoryLogic
    {
        private readonly IUnitOfWork unit;
        /// <summary>Получает единый Unit of Work для доступа к репозиториям и общей транзакции.</summary>
        /// <param name="unit">Unit of Work текущего приложения; все используемые репозитории принадлежат ему.</param>
        /// <exception cref="System.ArgumentNullException">Unit of Work не передан.</exception>
        public HistoryLogic(IUnitOfWork unit)
        {
            if (unit == null)
                throw new System.ArgumentNullException(nameof(unit));
            this.unit = unit;
        }

        /// <summary>Читает историю одного покупателя от новых записей к старым.</summary>
        /// <param name="userId">Ключ покупателя.</param>
        /// <returns>Снимки названий и цен на момент покупки.</returns>
        public List<Purchase> GetAll(int userId)
        {
            return unit.Purchases.ReadAll().Where(p => p.UserId == userId).OrderByDescending(p => p.PurchasedAt).ThenByDescending(p => p.Id).ToList();
        }
    }
}
