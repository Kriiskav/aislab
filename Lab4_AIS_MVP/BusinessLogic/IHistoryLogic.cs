using System;
using System.Collections.Generic;
using Model;
namespace BusinessLogic
{
    /// <summary>Контракт службы HistoryLogic, используемый фасадом без зависимости от реализации.</summary>
    public interface IHistoryLogic
    {
        /// <summary>Читает историю одного покупателя от новых записей к старым.</summary>
        /// <param name="userId">Ключ покупателя.</param>
        /// <returns>Снимки названий и цен на момент покупки.</returns>

        List<Purchase> GetAll(int userId);
    }
}
