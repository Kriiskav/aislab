using System;
using Shared;
using BusinessLogic;

namespace Presenter
{
    /// <summary>Передаёт команды модели и немедленно отображает данные из её событий.</summary>
    public class ShopPresenter : IDisposable
    {
        private IShopView view;
        private readonly IShopModel model;
        /// <summary>Создаёт Presenter до View и подписывается на готовые данные модели.</summary>
        /// <param name="model">Модель с интерфейсом фасада.</param>
        public ShopPresenter(IShopModel model)
        {
            this.model = model;
            model.Changed += ModelChanged;
        }

        /// <summary>Подключает представление при изолированной проверке.</summary>
        /// <param name="view">Пассивное представление.</param>
        /// <param name="model">Интерфейс модели.</param>
        public ShopPresenter(IShopView view, IShopModel model) : this(model)
        {
            Attach(view);
        }

        /// <summary>Связывает уже созданный Presenter с одним представлением.</summary>
        /// <param name="view">Пассивное представление.</param>
        public void Attach(IShopView view)
        {
            if (this.view != null)
                throw new InvalidOperationException("Представление уже подключено.");
            this.view = view ?? throw new ArgumentNullException(nameof(view));
            view.CommandRequested += Handle;
        }

        /// <summary>Получает начальный снимок через событие модели.</summary>
        public void Start()
        {
            if (view == null)
                throw new InvalidOperationException("Представление не подключено.");
            model.Refresh();
        }

        /// <summary>Сразу передаёт готовые данные во View без повторного чтения модели.</summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Снимок, подготовленный моделью.</param>
        private void ModelChanged(object sender, ShopStateEventArgs e)
        {
            view?.Render(e.State);
        }

        /// <summary>Обрабатывает команду без промежуточного обновляющего объекта.</summary>
        /// <param name="sender">Представление-источник.</param>
        /// <param name="r">Команда пользователя.</param>
        private void Handle(object sender, ShopRequest r)
        {
            try
            {
                if (r.Command == ShopCommand.Refresh)
                    model.Refresh();
                else
                    model.Execute(r);
                view.ShowMessage(r.Command == ShopCommand.Checkout ? "Покупка оформлена. История сохранена." : "Готово.");
            }
            catch (Exception ex)
            {
                view.ShowMessage("Ошибка: " + ex.GetBaseException().Message);
            }
        }

        /// <summary>Снимает подписки при закрытии приложения.</summary>
        public void Dispose()
        {
            if (view != null)
                view.CommandRequested -= Handle;
            model.Changed -= ModelChanged;
        }
    }
}
