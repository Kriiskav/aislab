using System;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using BusinessLogic;
using Shared;

namespace ViewModels
{
    /// <summary>Обрабатывает команды магазина и предоставляет DTO для привязок WPF.</summary>
    public class ShopViewModel : ViewModel, IDisposable
    {
        private readonly IShopModel model;
        private bool updating;
        private bool disposed;
        private ProductDto selectedProduct;
        private UserDto selectedUser;
        private CartDto selectedCartItem;
        private ProductEditDto productDraft = new ProductEditDto();
        private UserDto userDraft = new UserDto();
        private string quantity = "1";
        private string percent = "10";
        private string message = "";
        private decimal cartTotal;
        /// <summary>Получает модель магазина, создаёт команды и подписывается на готовые данные.</summary>
        /// <param name = "model">Фасад бизнес-логики без зависимости от WPF.</param>
        public ShopViewModel(IShopModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }

            this.model = model;
            stateHandler = (sender, args) => ApplyState(args.State);
            model.Changed += stateHandler;
            RefreshCommand = new Command(Refresh);
            NewProductCommand = new Command(NewProduct);
            SaveProductCommand = new Command(SaveProduct);
            DeleteProductCommand = new Command(DeleteProduct);
            DiscountCommand = new Command(Discount);
            GroupCommand = new Command(Group);
            NewUserCommand = new Command(NewUser);
            SaveUserCommand = new Command(SaveUser);
            DeleteUserCommand = new Command(DeleteUser);
            AddToCartCommand = new Command(AddToCart);
            ChangeQuantityCommand = new Command(ChangeQuantity);
            RemoveCartItemCommand = new Command(RemoveCartItem);
            CheckoutCommand = new Command(Checkout);
            OpenCartCommand = new Command(OpenCart);
        }

        private readonly EventHandler<ShopStateEventArgs> stateHandler;
        /// <summary>Запрашивает открытие окна корзины без зависимости от WPF.</summary>
        public event Action CartRequested;
        /// <summary>Каталог товаров, представленный DTO.</summary>
        public BindingList<ProductDto> Products { get; } = new BindingList<ProductDto>();
        /// <summary>Список покупателей, представленный DTO.</summary>
        public BindingList<UserDto> Users { get; } = new BindingList<UserDto>();
        /// <summary>Корзина текущего покупателя.</summary>
        public BindingList<CartDto> Cart { get; } = new BindingList<CartDto>();
        /// <summary>История покупок текущего покупателя.</summary>
        public BindingList<PurchaseDto> History { get; } = new BindingList<PurchaseDto>();
        /// <summary>Разрешённые бизнес-логикой категории товаров.</summary>
        public string[] ProductTypes { get; } =
        {
            "Лечебная травка",
            "Волшебный порошочек",
            "Отвары"
        };

        /// <summary>Выбранный товар; его копия переносится в редактор.</summary>
        public ProductDto SelectedProduct
        {
            get
            {
                return selectedProduct;
            }

            set
            {
                selectedProduct = value;
                OnPropertyChanged(nameof(SelectedProduct));
                if (updating || value == null)
                {
                    return;
                }

                ProductDraft = new ProductEditDto
                {
                    Id = value.Id,
                    Name = value.Name,
                    Type = value.Type,
                    Seller = value.SellerGnome,
                    Price = value.Price.ToString(CultureInfo.CurrentCulture),
                    Stock = value.Stock.ToString(CultureInfo.CurrentCulture)
                };
            }
        }

        /// <summary>Текущий покупатель; выбор переключает его корзину и историю.</summary>
        public UserDto SelectedUser
        {
            get
            {
                return selectedUser;
            }

            set
            {
                if (selectedUser == value)
                {
                    return;
                }

                UserDto previous = selectedUser;
                selectedUser = value;
                OnPropertyChanged(nameof(SelectedUser));
                if (updating)
                {
                    return;
                }

                if (value == null)
                {
                    UserDraft = new UserDto();
                    return;
                }

                UserDraft = new UserDto
                {
                    Id = value.Id,
                    Name = value.Name
                };
                if (!Run(new ShopRequest { Command = ShopCommand.SelectUser, UserId = value.Id }, "Покупатель выбран."))
                {
                    selectedUser = previous;
                    OnPropertyChanged(nameof(SelectedUser));
                    UserDraft = new UserDto();
                    if (previous != null)
                    {
                        UserDraft = new UserDto
                        {
                            Id = previous.Id,
                            Name = previous.Name
                        };
                    }
                }
            }
        }

        /// <summary>Выбранная позиция корзины.</summary>
        public CartDto SelectedCartItem
        {
            get
            {
                return selectedCartItem;
            }

            set
            {
                selectedCartItem = value;
                OnPropertyChanged(nameof(SelectedCartItem));
                if (!updating && value != null)
                {
                    Quantity = value.Quantity.ToString(CultureInfo.CurrentCulture);
                }
            }
        }

        /// <summary>Отдельные введённые значения товара до сохранения.</summary>
        public ProductEditDto ProductDraft
        {
            get
            {
                return productDraft;
            }

            private set
            {
                productDraft = value;
                OnPropertyChanged(nameof(ProductDraft));
            }
        }

        /// <summary>Отдельные введённые значения покупателя до сохранения.</summary>
        public UserDto UserDraft
        {
            get
            {
                return userDraft;
            }

            private set
            {
                userDraft = value;
                OnPropertyChanged(nameof(UserDraft));
            }
        }

        /// <summary>Количество для добавления и изменения позиции корзины.</summary>
        public string Quantity
        {
            get
            {
                return quantity;
            }

            set
            {
                quantity = value;
                OnPropertyChanged(nameof(Quantity));
            }
        }

        /// <summary>Процент скидки от 1 до 99.</summary>
        public string Percent
        {
            get
            {
                return percent;
            }

            set
            {
                percent = value;
                OnPropertyChanged(nameof(Percent));
            }
        }

        /// <summary>Последний результат операции либо понятное сообщение об ошибке.</summary>
        public string Message
        {
            get
            {
                return message;
            }

            private set
            {
                message = value;
                OnPropertyChanged(nameof(Message));
            }
        }

        /// <summary>Общая сумма корзины выбранного покупателя.</summary>
        public decimal CartTotal
        {
            get
            {
                return cartTotal;
            }

            private set
            {
                cartTotal = value;
                OnPropertyChanged(nameof(CartTotal));
            }
        }

        /// <summary>Повторно читает актуальные данные.</summary>
        public Command RefreshCommand { get; }
        /// <summary>Очищает редактор для добавления товара.</summary>
        public Command NewProductCommand { get; }
        /// <summary>Добавляет или изменяет товар.</summary>
        public Command SaveProductCommand { get; }
        /// <summary>Удаляет выбранный товар.</summary>
        public Command DeleteProductCommand { get; }
        /// <summary>Применяет скидку к выбранному товару.</summary>
        public Command DiscountCommand { get; }
        /// <summary>Переключает порядок каталога по категориям.</summary>
        public Command GroupCommand { get; }
        /// <summary>Очищает редактор для добавления покупателя.</summary>
        public Command NewUserCommand { get; }
        /// <summary>Добавляет или изменяет покупателя.</summary>
        public Command SaveUserCommand { get; }
        /// <summary>Удаляет выбранного покупателя.</summary>
        public Command DeleteUserCommand { get; }
        /// <summary>Добавляет выбранный товар в корзину текущего покупателя.</summary>
        public Command AddToCartCommand { get; }
        /// <summary>Изменяет количество выбранной позиции.</summary>
        public Command ChangeQuantityCommand { get; }
        /// <summary>Удаляет выбранную позицию корзины.</summary>
        public Command RemoveCartItemCommand { get; }
        /// <summary>Оформляет всю корзину одной транзакцией.</summary>
        public Command CheckoutCommand { get; }
        /// <summary>Запрашивает отдельное окно корзины выбранного покупателя.</summary>
        public Command OpenCartCommand { get; }

        private void OpenCart()
        {
            if (SelectedUser == null)
            {
                Message = "Выберите покупателя перед открытием корзины.";
                return;
            }

            CartRequested?.Invoke();
        }

        /// <summary>Загружает актуальные DTO через событие модели.</summary>
        public void Refresh()
        {
            try
            {
                model.Refresh();
                Message = "Данные обновлены.";
            }
            catch (Exception error)
            {
                Message = "Ошибка загрузки: " + error.GetBaseException().Message;
            }
        }

        private void ApplyState(ShopState state)
        {
            if (disposed)
            {
                return;
            }

            int productId = 0;
            int cartId = 0;
            if (SelectedProduct != null)
            {
                productId = SelectedProduct.Id;
            }

            if (SelectedCartItem != null)
            {
                cartId = SelectedCartItem.Id;
            }

            updating = true;
            try
            {
                Products.Clear();
                foreach (ProductDto product in state.Products)
                {
                    Products.Add(product);
                }

                Users.Clear();
                foreach (UserDto user in state.Users)
                {
                    Users.Add(user);
                }

                Cart.Clear();
                foreach (CartDto item in state.Cart)
                {
                    Cart.Add(item);
                }

                History.Clear();
                foreach (PurchaseDto purchase in state.History)
                {
                    History.Add(purchase);
                }

                SelectedProduct = Products.FirstOrDefault(p => p.Id == productId);
                SelectedUser = Users.FirstOrDefault(u => u.Id == state.UserId);
                SelectedCartItem = Cart.FirstOrDefault(c => c.Id == cartId);
                CartTotal = Cart.Sum(c => c.Total);
            }
            finally
            {
                updating = false;
            }

            if (SelectedProduct != null)
            {
                SelectedProduct = selectedProduct;
            }
            else if (ProductDraft.Id != 0)
            {
                ProductDraft = new ProductEditDto();
            }

            if (SelectedUser != null)
            {
                UserDraft = new UserDto
                {
                    Id = SelectedUser.Id,
                    Name = SelectedUser.Name
                };
            }
            else
            {
                UserDraft = new UserDto();
            }
        }

        private bool Run(ShopRequest request, string success)
        {
            try
            {
                model.Execute(request);
                Message = success;
                return true;
            }
            catch (Exception error)
            {
                Message = "Ошибка: " + error.GetBaseException().Message;
                return false;
            }
        }

        private int ReadInteger(string text, string field, int minimum)
        {
            int value;
            if (!int.TryParse(text, out value) || value < minimum)
            {
                throw new ArgumentException(field + ": введите целое число не меньше " + minimum + ".");
            }

            return value;
        }

        private void NewProduct()
        {
            SelectedProduct = null;
            ProductDraft = new ProductEditDto();
            Message = "Введите данные нового товара и нажмите «Сохранить товар».";
        }

        private void SaveProduct()
        {
            try
            {
                var request = new ShopRequest
                {
                    Command = ShopCommand.SaveProduct,
                    Id = ProductDraft.Id,
                    Name = ProductDraft.Name,
                    Type = ProductDraft.Type,
                    Seller = ProductDraft.Seller,
                    Price = Validation.ReadPrice(ProductDraft.Price),
                    Stock = ReadInteger(ProductDraft.Stock, "Остаток", 0)
                };
                if (Run(request, "Товар сохранён."))
                {
                    SelectedProduct = Products.FirstOrDefault(p => string.Equals(p.Name, request.Name.Trim(), StringComparison.OrdinalIgnoreCase));
                }
            }
            catch (ArgumentException error)
            {
                Message = error.Message;
            }
        }

        private void DeleteProduct()
        {
            if (SelectedProduct == null)
            {
                Message = "Выберите товар в таблице.";
                return;
            }

            Run(new ShopRequest { Command = ShopCommand.DeleteProduct, Id = SelectedProduct.Id }, "Товар удалён.");
        }

        private void Discount()
        {
            if (SelectedProduct == null)
            {
                Message = "Выберите товар для скидки.";
                return;
            }

            try
            {
                Run(new ShopRequest { Command = ShopCommand.Discount, Id = SelectedProduct.Id, Percent = ReadInteger(Percent, "Скидка", 1) }, "Скидка применена.");
            }
            catch (ArgumentException error)
            {
                Message = error.Message;
            }
        }

        private void Group()
        {
            Run(new ShopRequest { Command = ShopCommand.Group }, "Порядок товаров по категориям переключён.");
        }

        private void NewUser()
        {
            UserDraft = new UserDto();
            Message = "Введите имя нового покупателя и нажмите «Сохранить покупателя».";
        }

        private void SaveUser()
        {
            Run(new ShopRequest { Command = ShopCommand.SaveUser, Id = UserDraft.Id, Name = UserDraft.Name }, "Покупатель сохранён и выбран.");
        }

        private void DeleteUser()
        {
            if (SelectedUser == null)
            {
                Message = "Выберите покупателя.";
                return;
            }

            Run(new ShopRequest { Command = ShopCommand.DeleteUser, Id = SelectedUser.Id }, "Покупатель удалён.");
        }

        private void AddToCart()
        {
            if (SelectedProduct == null || SelectedUser == null)
            {
                Message = "Выберите покупателя и товар.";
                return;
            }

            try
            {
                Run(new ShopRequest { Command = ShopCommand.AddToCart, Id = SelectedProduct.Id, Quantity = ReadInteger(Quantity, "Количество", 1) }, "Товар добавлен в корзину.");
            }
            catch (ArgumentException error)
            {
                Message = error.Message;
            }
        }

        private void ChangeQuantity()
        {
            if (SelectedCartItem == null)
            {
                Message = "Выберите позицию корзины.";
                return;
            }

            try
            {
                Run(new ShopRequest { Command = ShopCommand.ChangeQuantity, Id = SelectedCartItem.Id, Quantity = ReadInteger(Quantity, "Количество", 1) }, "Количество изменено.");
            }
            catch (ArgumentException error)
            {
                Message = error.Message;
            }
        }

        private void RemoveCartItem()
        {
            if (SelectedCartItem == null)
            {
                Message = "Выберите позицию корзины.";
                return;
            }

            Run(new ShopRequest { Command = ShopCommand.RemoveCartItem, Id = SelectedCartItem.Id }, "Позиция удалена из корзины.");
        }

        private void Checkout()
        {
            if (SelectedUser == null)
            {
                Message = "Выберите покупателя.";
                return;
            }

            Run(new ShopRequest { Command = ShopCommand.Checkout }, "Покупка оформлена. Чек находится в истории.");
        }

        /// <summary>Отписывает модель представления от событий бизнес-логики.</summary>
        public void Dispose()
        {
            model.Changed -= stateHandler;
            disposed = true;
        }
    }
}
