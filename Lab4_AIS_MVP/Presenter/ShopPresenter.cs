using System;
using System.Linq;
using Shared;
using BusinessLogic;
namespace Presenter
{
    /// <summary>Связывает события представления и модели, обрабатывает команды и формирует DTO.</summary>
    public class ShopPresenter : IDisposable
    {
        private IShopView view; private IShopModel model; private int userId; private bool grouped;
        /// <summary>Подписывается на команды View и изменения Model.</summary>
        /// <param name="view">Пассивное представление.</param>
        /// <param name="model">Интерфейс фасада бизнес-логики.</param>
        public ShopPresenter(IShopView view, IShopModel model) { this.view = view; this.model = model; view.CommandRequested += Handle; model.Changed += ModelChanged; }
        /// <summary>Загружает исходные данные представления.</summary>
        public void Start() { Refresh(); }
        /// <summary>Обрабатывает изменение модели после успешной транзакции.</summary>
        /// <param name="sender">Источник изменения.</param>
        /// <param name="e">Параметры события.</param>
        private void ModelChanged(object sender, EventArgs e) { try { Refresh(); } catch (Exception ex) { view.ShowMessage("Ошибка отображения: " + ex.GetBaseException().Message); } }
        /// <summary>Выполняет команду через интерфейсы служб; ошибки показывает во View.</summary>
        /// <param name="sender">Источник команды.</param>
        /// <param name="r">DTO команды.</param>
        private void Handle(object sender, ShopRequest r)
        {
            try
            {
                switch (r.Command)
                {
                    case ShopCommand.SaveProduct: model.Products.Save(r.Id, r.Name, r.Type, r.Seller, r.Price, r.Stock); break;
                    case ShopCommand.DeleteProduct: model.Products.Delete(r.Id); break;
                    case ShopCommand.Discount: model.Products.Discount(r.Id, r.Percent); break;
                    case ShopCommand.Group: grouped = !grouped; break;
                    case ShopCommand.SaveUser: userId = model.Users.Save(r.Id, r.Name); break;
                    case ShopCommand.DeleteUser: model.Users.Delete(r.Id); break;
                    case ShopCommand.AddToCart: model.Cart.Add(userId, r.Id, r.Quantity); break;
                    case ShopCommand.ChangeQuantity: model.Cart.ChangeQuantity(userId, r.Id, r.Quantity); break;
                    case ShopCommand.RemoveCartItem: model.Cart.Remove(userId, r.Id); break;
                    case ShopCommand.Checkout: model.Cart.Checkout(userId); break;
                    case ShopCommand.SelectUser: userId = r.UserId; break;
                    case ShopCommand.Refresh: break;
                    default: throw new ArgumentException("Неизвестная команда.");
                }
                Refresh(); view.ShowMessage(r.Command == ShopCommand.Checkout ? "Покупка оформлена. История сохранена." : "Готово.");
            }
            catch (Exception ex) { view.ShowMessage("Ошибка: " + ex.GetBaseException().Message); }
        }
        /// <summary>Преобразует данные модели в снимок DTO для представления.</summary>
        private void Refresh()
        {
            var users = model.Users.GetAll(); if (!users.Any(u => u.Id == userId)) userId = users.Count == 0 ? 0 : users[0].Id;
            var state = new ShopState { UserId = userId };
            state.Users = users.Select(u => new UserDto { Id = u.Id, Name = u.Name }).ToList();
            state.Products = model.Products.GetAll(grouped).Select(p => new ProductDto { Id = p.Id, Name = p.Name, Type = p.Type, SellerGnome = p.SellerGnome, Price = p.Price, Stock = p.Stock }).ToList();
            if (userId != 0)
            {
                state.Cart = model.Cart.GetAll(userId).Select(p => new CartDto { Id = p.Id, ProductId = p.ProductId, Name = p.Name, Quantity = p.Quantity, UnitPrice = p.UnitPrice, Total = p.Total }).ToList();
                state.History = model.History.GetAll(userId).Select(p => new PurchaseDto { ReceiptId = p.ReceiptId, ProductName = p.ProductName, Quantity = p.Quantity, UnitPrice = p.UnitPrice, Total = p.UnitPrice * p.Quantity, PurchasedAt = p.PurchasedAt }).ToList();
            }
            view.Render(state);
        }
        /// <summary>Снимает обе подписки; позволяет закрыть View без утечек событий.</summary>
        public void Dispose() { view.CommandRequested -= Handle; model.Changed -= ModelChanged; }
    }
}
