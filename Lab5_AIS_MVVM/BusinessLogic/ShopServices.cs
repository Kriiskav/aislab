using System;
using System.Linq;
using Shared;

namespace BusinessLogic
{
    /// <summary>Передаёт представлению набор независимых служб магазина.</summary>
    public class ShopServices : IShopModel, System.IDisposable
    {
        /// <summary>Операции каталога и скидок.</summary>
        public IProductLogic Products { get; private set; }
        /// <summary>Операции покупателей.</summary>
        public IUserLogic Users { get; private set; }
        /// <summary>Корзина и оформление покупки.</summary>
        public ICartLogic Cart { get; private set; }
        /// <summary>Просмотр истории.</summary>
        public IHistoryLogic History { get; private set; }

        /// <summary>Объединяет готовые службы без создания репозиториев.</summary>
        /// <param name="products">Служба каталога.</param>
        /// <param name="users">Служба покупателей.</param>
        /// <param name="cart">Служба корзины.</param>
        /// <param name="history">Служба истории.</param>
        public ShopServices(IProductLogic products, IUserLogic users, ICartLogic cart, IHistoryLogic history)
        {
            Products = products;
            Users = users;
            Cart = cart;
            History = history;
            Products.Changed += ForwardChanged;
            Users.Changed += ForwardChanged;
            Cart.Changed += ForwardChanged;
        }

        /// <summary>Уведомляет о завершённых изменениях любой службы модели.</summary>
        public event EventHandler<ShopStateEventArgs> Changed;
        /// <summary>Пересылает уведомление службы подписчикам фасада.</summary>
        /// <param name="sender">Служба-источник.</param>
        /// <param name="e">Параметры события.</param>
        private void ForwardChanged(object sender, System.EventArgs e)
        {
            if (!executing)
                Refresh();
        }

        /// <summary>Отписывает фасад от служб при завершении приложения.</summary>
        public void Dispose()
        {
            Products.Changed -= ForwardChanged;
            Users.Changed -= ForwardChanged;
            Cart.Changed -= ForwardChanged;
        }

        private int userId;
        private bool grouped;
        private bool executing;
        /// <summary>Выполняет действие и формирует один снимок после его завершения.</summary>
        /// <param name="r">Команда пользователя и значения полей.</param>
        public void Execute(ShopRequest r)
        {
            executing = true;
            try
            {
                switch (r.Command)
                {
                    case ShopCommand.SaveProduct:
                        Products.Save(r.Id, r.Name, r.Type, r.Seller, r.Price, r.Stock);
                        break;
                    case ShopCommand.DeleteProduct:
                        Products.Delete(r.Id);
                        break;
                    case ShopCommand.Discount:
                        Products.Discount(r.Id, r.Percent);
                        break;
                    case ShopCommand.Group:
                        grouped = !grouped;
                        break;
                    case ShopCommand.SaveUser:
                        userId = Users.Save(r.Id, r.Name);
                        break;
                    case ShopCommand.DeleteUser:
                        Users.Delete(r.Id);
                        break;
                    case ShopCommand.AddToCart:
                        Cart.Add(userId, r.Id, r.Quantity);
                        break;
                    case ShopCommand.ChangeQuantity:
                        Cart.ChangeQuantity(userId, r.Id, r.Quantity);
                        break;
                    case ShopCommand.RemoveCartItem:
                        Cart.Remove(userId, r.Id);
                        break;
                    case ShopCommand.Checkout:
                        Cart.Checkout(userId);
                        break;
                    case ShopCommand.SelectUser:
                        userId = r.UserId;
                        break;
                    case ShopCommand.Refresh:
                        break;
                    default:
                        throw new ArgumentException("Неизвестная команда.");
                }
            }
            finally
            {
                executing = false;
            }

            Refresh();
        }

        /// <summary>Читает данные один раз и отправляет их подписчикам в событии.</summary>
        public void Refresh()
        {
            var users = Users.GetAll();
            if (!users.Any(u => u.Id == userId))
                userId = users.Count == 0 ? 0 : users[0].Id;
            var state = new ShopState
            {
                UserId = userId
            };
            state.Users = users.Select(u => new UserDto { Id = u.Id, Name = u.Name }).ToList();
            state.Products = Products.GetAll(grouped).Select(p => new ProductDto { Id = p.Id, Name = p.Name, Type = p.Type, SellerGnome = p.SellerGnome, Price = p.Price, Stock = p.Stock }).ToList();
            if (userId != 0)
            {
                state.Cart = Cart.GetAll(userId).Select(p => new CartDto { Id = p.Id, ProductId = p.ProductId, Name = p.Name, Quantity = p.Quantity, UnitPrice = p.UnitPrice, Total = p.Total }).ToList();
                state.History = History.GetAll(userId).Select(p => new PurchaseDto { ReceiptId = p.ReceiptId, ProductName = p.ProductName, Quantity = p.Quantity, UnitPrice = p.UnitPrice, Total = p.UnitPrice * p.Quantity, PurchasedAt = p.PurchasedAt }).ToList();
            }

            Changed?.Invoke(this, new ShopStateEventArgs(state));
        }
    }
}
