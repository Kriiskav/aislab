using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Shared;
using BusinessLogic;
using Presenter;

namespace Verification
{
    /// <summary>Проверяет MVP без настоящего окна и SQL Server.</summary>
    [TestClass]
    public class PresenterChecks
    {
        /// <summary>Проверяет команды View, обновление DTO и сохранение покупки.</summary>
        [TestMethod]
        public void CommandsAndDtos()
        {
            using (var unit = new MemoryUnitOfWork())
            using (var model = Create(unit))
            {
                var view = new FakeView();
                using (var presenter = new ShopPresenter(view, model))
                {
                    presenter.Start();
                    int beforeCommand = view.Renders;
                    view.Send(new ShopRequest { Command = ShopCommand.SaveUser, Name = "Анна" });
                    Assert.AreEqual(beforeCommand + 1, view.Renders);
                    view.Send(new ShopRequest { Command = ShopCommand.SaveProduct, Name = "Мята", Type = "Отвары", Seller = "Гном", Price = 100, Stock = 2 });
                    int id = view.State.Products[0].Id;
                    view.Send(new ShopRequest { Command = ShopCommand.AddToCart, Id = id, Quantity = 1 });
                    Assert.AreEqual(1, view.State.Cart.Count);
                    view.Send(new ShopRequest { Command = ShopCommand.Checkout });
                    Assert.AreEqual(0, view.State.Cart.Count);
                    Assert.AreEqual(1, view.State.History.Count);
                    Assert.AreEqual(1, view.State.Products[0].Stock);
                    view.State.Products[0].Name = "Изменено только DTO";
                    Assert.AreEqual("Мята", model.Products.GetAll()[0].Name);
                }
            }
        }

        /// <summary>Проверяет обновление View по событию модели, даже если команда пришла не из View.</summary>
        [TestMethod]
        public void ModelEventUpdatesView()
        {
            using (var unit = new MemoryUnitOfWork())
            using (var model = Create(unit))
            {
                var view = new FakeView();
                using (var presenter = new ShopPresenter(view, model))
                {
                    presenter.Start();
                    int before = view.Renders;
                    model.Users.Save(0, "Анна");
                    Assert.AreEqual(before + 1, view.Renders);
                    Assert.AreEqual("Анна", view.State.Users[0].Name);
                    int count = view.Renders;
                    Assert.ThrowsException<ArgumentException>(() => model.Users.Save(0, "Анна"));
                    Assert.AreEqual(count, view.Renders);
                }
            }
        }

        /// <summary>Проверяет отписку от View и модели после закрытия Presenter.</summary>
        [TestMethod]
        public void DisposeRemovesSubscriptions()
        {
            using (var unit = new MemoryUnitOfWork())
            using (var model = Create(unit))
            {
                var view = new FakeView();
                var presenter = new ShopPresenter(view, model);
                presenter.Start();
                presenter.Dispose();
                int count = view.Renders;
                view.Send(new ShopRequest { Command = ShopCommand.SaveUser, Name = "Не создавать" });
                Assert.AreEqual(0, model.Users.GetAll().Count);
                model.Users.Save(0, "Анна");
                Assert.AreEqual(count, view.Renders);
            }
        }

        /// <summary>Показывает ошибку команды без изменения каталога.</summary>
        [TestMethod]
        public void InvalidCommandShowsError()
        {
            using (var unit = new MemoryUnitOfWork())
            using (var model = Create(unit))
            {
                var view = new FakeView();
                using (var presenter = new ShopPresenter(view, model))
                {
                    presenter.Start();
                    int beforeCommand = view.Renders;
                    view.Send(new ShopRequest { Command = ShopCommand.SaveProduct, Name = "", Type = "Отвары", Seller = "Гном", Price = 1, Stock = 1 });
                    Assert.IsTrue(view.Message.StartsWith("Ошибка:"));
                    Assert.AreEqual(0, view.State.Products.Count);
                }
            }
        }

        /// <summary>Создаёт фасад из служб с общей сессией памяти.</summary>
        /// <param name="unit">Изолированный Unit of Work.</param>
        /// <returns>Модель, доступная через интерфейс фасада.</returns>
        private static ShopServices Create(MemoryUnitOfWork unit)
        {
            return new ShopServices(new Logic(unit), new UserLogic(unit), new CartLogic(unit), new HistoryLogic(unit));
        }
    }

    /// <summary>Пассивное тестовое представление без бизнес-логики.</summary>
    public class FakeView : IShopView
    {
        /// <summary>Последний снимок от Presenter.</summary>
        public ShopState State { get; private set; }
        /// <summary>Число отрисовок.</summary>
        public int Renders { get; private set; }
        /// <summary>Последний статус операции.</summary>
        public string Message { get; private set; }

        /// <summary>Событие пользовательской команды.</summary>
        public event EventHandler<ShopRequest> CommandRequested;
        /// <summary>Сохраняет переданный снимок.</summary>
        /// <param name="state">Полученные DTO.</param>
        public void Render(ShopState state)
        {
            State = state;
            Renders++;
        }

        /// <summary>Сохраняет сообщение Presenter.</summary>
        /// <param name="message">Статус или ошибка.</param>
        public void ShowMessage(string message)
        {
            Message = message;
        }

        /// <summary>Имитирует действие пользователя.</summary>
        /// <param name="request">DTO команды.</param>
        public void Send(ShopRequest request)
        {
            CommandRequested?.Invoke(this, request);
        }
    }
}
