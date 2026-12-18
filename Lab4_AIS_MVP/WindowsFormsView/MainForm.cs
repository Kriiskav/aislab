using System;
using System.Linq;
using System.Windows.Forms;
using Shared;

namespace WindowsFormsView
{
    /// <summary>Пассивное представление: читает поля, генерирует команды и показывает только DTO.</summary>
    public partial class MainForm : Form, IShopView
    {
        private bool refreshing;
        private ShopState state = new ShopState();
        /// <summary>Сообщает Presenter о действиях пользователя.</summary>
        public event EventHandler<ShopRequest> CommandRequested;
        /// <summary>Создаёт элементы без обращения к модели или базе.</summary>
        public MainForm()
        {
            InitializeComponent();
            SetupColumns(productsGrid, new[] { "Id", "Name", "Type", "SellerGnome", "Price", "Stock" }, new[] { "ID", "Название", "Тип", "Продавец", "Цена", "Остаток" });
            SetupColumns(usersGrid, new[] { "Id", "Name" }, new[] { "ID", "Покупатель" });
            SetupColumns(cartGrid, new[] { "Id", "Name", "Quantity", "UnitPrice", "Total" }, new[] { "ID", "Товар", "Количество", "Цена", "Сумма" });
            SetupColumns(historyGrid, new[] { "PurchasedAt", "ProductName", "Quantity", "UnitPrice", "Total", "ReceiptId" }, new[] { "Дата", "Товар", "Количество", "Цена покупки", "Сумма", "Заказ" });
            typeBox.SelectedIndex = 0;
        }

        /// <summary>Показывает снимок Presenter без генерации повторных команд.</summary>
        /// <param name="state">Данные DTO для выбранного покупателя.</param>
        public void Render(ShopState state)
        {
            this.state = state;
            refreshing = true;
            try
            {
                productsGrid.DataSource = state.Products;
                usersGrid.DataSource = state.Users;
                userBox.DisplayMember = "Name";
                userBox.ValueMember = "Id";
                userBox.DataSource = state.Users;
                if (state.UserId != 0)
                    userBox.SelectedValue = state.UserId;
                cartGrid.DataSource = state.Cart;
                historyGrid.DataSource = state.History;
                totalLabel.Text = "Итого: " + state.Cart.Sum(c => c.Total).ToString("0.00");
            }
            finally
            {
                refreshing = false;
            }

            ProductSelected(this, EventArgs.Empty);
            UserSelected(this, EventArgs.Empty);
        }

        /// <summary>Показывает статус или ошибку операции.</summary>
        /// <param name="message">Текст от Presenter.</param>
        public void ShowMessage(string message)
        {
            statusLabel.Text = message;
        }

        /// <summary>Отправляет команду, не обращаясь к бизнес-логике.</summary>
        /// <param name="request">Поля действия пользователя.</param>
        private void Send(ShopRequest request)
        {
            CommandRequested?.Invoke(this, request);
        }

        /// <summary>Обрабатывает только ошибки чтения элементов формы.</summary>
        /// <param name="action">Сбор и отправка команды.</param>
        private void TrySend(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                ShowMessage(ex.Message);
            }
        }

        /// <summary>Создаёт колонки таблицы.</summary>
        /// <param name="grid">Таблица формы.</param>
        /// <param name="properties">Поля DTO.</param>
        /// <param name="titles">Заголовки колонок.</param>
        private void SetupColumns(DataGridView grid, string[] properties, string[] titles)
        {
            grid.AutoGenerateColumns = false;
            for (int i = 0; i < properties.Length; i++)
                grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = properties[i], HeaderText = titles[i], SortMode = DataGridViewColumnSortMode.NotSortable });
        }

        /// <summary>Читает выбранный товар.</summary>
        /// <returns>DTO товара, выделенного в таблице.</returns>
        private ProductDto SelectedProduct()
        {
            var p = productsGrid.CurrentRow?.DataBoundItem as ProductDto;
            if (p == null)
                throw new ArgumentException("Выберите товар.");
            return p;
        }

        /// <summary>Читает выбранную позицию корзины.</summary>
        /// <returns>DTO позиции корзины.</returns>
        private CartDto SelectedCartRow()
        {
            var p = cartGrid.CurrentRow?.DataBoundItem as CartDto;
            if (p == null)
                throw new ArgumentException("Выберите позицию корзины.");
            return p;
        }

        /// <summary>Читает покупателя из таблицы управления.</summary>
        /// <returns>Ключ выбранного покупателя.</returns>
        private int SelectedUser()
        {
            var p = usersGrid.CurrentRow?.DataBoundItem as UserDto;
            if (p == null)
                throw new ArgumentException("Выберите покупателя.");
            return p.Id;
        }

        /// <summary>Формирует команду сохранения товара из редактора.</summary>
        /// <param name="id">Ноль для добавления или ключ изменяемого товара.</param>
        private void SaveProduct(int id)
        {
            Send(new ShopRequest { Command = ShopCommand.SaveProduct, Id = id, Name = nameBox.Text, Type = typeBox.Text, Seller = sellerBox.Text, Price = priceBox.Value, Stock = (int)stockBox.Value });
        }

        /// <summary>Обрабатывает действие AddProduct на уровне отображения.</summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void AddProduct(object sender, EventArgs e)
        {
            TrySend(() => SaveProduct(0));
        }

        /// <summary>Обрабатывает действие EditProduct на уровне отображения.</summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void EditProduct(object sender, EventArgs e)
        {
            TrySend(() => SaveProduct(SelectedProduct().Id));
        }

        /// <summary>Обрабатывает действие DeleteProduct на уровне отображения.</summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void DeleteProduct(object sender, EventArgs e)
        {
            TrySend(() => Send(new ShopRequest { Command = ShopCommand.DeleteProduct, Id = SelectedProduct().Id }));
        }

        /// <summary>Обрабатывает действие DiscountProduct на уровне отображения.</summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void DiscountProduct(object sender, EventArgs e)
        {
            TrySend(() => Send(new ShopRequest { Command = ShopCommand.Discount, Id = SelectedProduct().Id, Percent = (int)discountBox.Value }));
        }

        /// <summary>Обрабатывает действие GroupProducts на уровне отображения.</summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void GroupProducts(object sender, EventArgs e)
        {
            Send(new ShopRequest { Command = ShopCommand.Group });
        }

        /// <summary>Обрабатывает действие AddToCart на уровне отображения.</summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void AddToCart(object sender, EventArgs e)
        {
            TrySend(() => Send(new ShopRequest { Command = ShopCommand.AddToCart, Id = SelectedProduct().Id, Quantity = (int)quantityBox.Value }));
        }

        /// <summary>Обрабатывает действие CreateUser на уровне отображения.</summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void CreateUser(object sender, EventArgs e)
        {
            Send(new ShopRequest { Command = ShopCommand.SaveUser, Name = userNameBox.Text });
        }

        /// <summary>Обрабатывает действие EditUser на уровне отображения.</summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void EditUser(object sender, EventArgs e)
        {
            TrySend(() => Send(new ShopRequest { Command = ShopCommand.SaveUser, Id = SelectedUser(), Name = userNameBox.Text }));
        }

        /// <summary>Обрабатывает действие DeleteUser на уровне отображения.</summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void DeleteUser(object sender, EventArgs e)
        {
            TrySend(() => Send(new ShopRequest { Command = ShopCommand.DeleteUser, Id = SelectedUser() }));
        }

        /// <summary>Обрабатывает действие ChangeQuantity на уровне отображения.</summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void ChangeQuantity(object sender, EventArgs e)
        {
            TrySend(() => Send(new ShopRequest { Command = ShopCommand.ChangeQuantity, Id = SelectedCartRow().Id, Quantity = (int)cartQuantityBox.Value }));
        }

        /// <summary>Обрабатывает действие RemoveCartItem на уровне отображения.</summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void RemoveCartItem(object sender, EventArgs e)
        {
            TrySend(() => Send(new ShopRequest { Command = ShopCommand.RemoveCartItem, Id = SelectedCartRow().Id }));
        }

        /// <summary>Обрабатывает действие Checkout на уровне отображения.</summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void Checkout(object sender, EventArgs e)
        {
            Send(new ShopRequest { Command = ShopCommand.Checkout });
        }

        /// <summary>Обрабатывает действие RefreshClicked на уровне отображения.</summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void RefreshClicked(object sender, EventArgs e)
        {
            Send(new ShopRequest { Command = ShopCommand.Refresh });
        }

        /// <summary>Обрабатывает действие UserChanged на уровне отображения.</summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void UserChanged(object sender, EventArgs e)
        {
            if (!refreshing)
                Send(new ShopRequest { Command = ShopCommand.SelectUser, UserId = (userBox.SelectedItem as UserDto)?.Id ?? 0 });
        }

        /// <summary>Обрабатывает действие ProductSelected на уровне отображения.</summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void ProductSelected(object sender, EventArgs e)
        {
            if (refreshing)
                return;
            var p = productsGrid.CurrentRow?.DataBoundItem as ProductDto;
            if (p == null)
                return;
            nameBox.Text = p.Name;
            typeBox.Text = p.Type;
            sellerBox.Text = p.SellerGnome;
            priceBox.Value = p.Price;
            stockBox.Value = p.Stock;
        }

        /// <summary>Обрабатывает действие UserSelected на уровне отображения.</summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void UserSelected(object sender, EventArgs e)
        {
            var p = usersGrid.CurrentRow?.DataBoundItem as UserDto;
            if (p != null)
                userNameBox.Text = p.Name;
        }

        /// <summary>Обрабатывает действие CartSelected на уровне отображения.</summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void CartSelected(object sender, EventArgs e)
        {
            var p = cartGrid.CurrentRow?.DataBoundItem as CartDto;
            if (p != null)
                cartQuantityBox.Value = p.Quantity;
        }

        /// <summary>Обрабатывает действие NewProduct на уровне отображения.</summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void NewProduct(object sender, EventArgs e)
        {
            productsGrid.ClearSelection();
            productsGrid.CurrentCell = null;
            nameBox.Clear();
            sellerBox.Clear();
            typeBox.SelectedIndex = 0;
            priceBox.Value = 0;
            stockBox.Value = 0;
        }
    }
}
