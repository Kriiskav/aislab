using System;
using System.Linq;
using System.Windows.Forms;
using BusinessLogic;
using Model;
namespace WindowsFormsView
{
    /// <summary>Отображает каталог, покупателей, корзину и историю; все изменения делегирует бизнес-логике.</summary>
    public partial class MainForm : Form
    {
        private ShopServices shop;
        private bool refreshing;
        private bool grouped;
        /// <summary>Создаёт элементы формы; доступен визуальному конструктору без подключения к базе.</summary>
        public MainForm() { InitializeComponent(); }
        /// <summary>Подключает готовые службы и читает данные.</summary>
        /// <param name="shop">Службы, созданные в точке входа приложения.</param>
        public MainForm(ShopServices shop) : this()
        {
            this.shop = shop;
            SetupColumns(productsGrid, new[] { "Id", "Name", "Type", "SellerGnome", "Price", "Stock" },
                new[] { "ID", "Название", "Тип", "Продавец", "Цена", "Остаток" });
            SetupColumns(usersGrid, new[] { "Id", "Name" }, new[] { "ID", "Покупатель" });
            SetupColumns(cartGrid, new[] { "Id", "Name", "Quantity", "UnitPrice", "Total" },
                new[] { "ID позиции", "Товар", "Количество", "Текущая цена", "Сумма" });
            SetupColumns(historyGrid, new[] { "PurchasedAt", "ProductName", "Quantity", "UnitPrice", "Total", "ReceiptId" },
                new[] { "Дата", "Товар при покупке", "Количество", "Цена при покупке", "Сумма", "Номер заказа" });
            typeBox.SelectedIndex = 0;
            RefreshAll();
        }
        /// <summary>Настраивает доступные только для чтения колонки таблицы.</summary>
        /// <param name="grid">Таблица формы.</param>
        /// <param name="properties">Имена отображаемых свойств объектов.</param>
        /// <param name="titles">Понятные заголовки колонок.</param>
        private void SetupColumns(DataGridView grid, string[] properties, string[] titles)
        {
            grid.AutoGenerateColumns = false;
            for (int i = 0; i < properties.Length; i++)
                grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = properties[i], HeaderText = titles[i], SortMode = DataGridViewColumnSortMode.NotSortable });
        }
        /// <summary>Выполняет действие, обновляет данные и показывает результат или сообщение об ошибке.</summary>
        /// <param name="action">Действие представления над службами.</param>
        /// <param name="success">Текст после успешного завершения.</param>
        private void Run(Action action, string success = "Готово.")
        {
            try { action(); RefreshAll(); statusLabel.Text = success; }
            catch (Exception ex) { statusLabel.Text = "Ошибка: " + ex.GetBaseException().Message; }
        }
        /// <summary>Возвращает ключ текущего покупателя.</summary>
        /// <returns>Положительный ключ выбранного покупателя.</returns>
        /// <exception cref="ArgumentException">Покупатель не выбран.</exception>
        private int UserId()
        {
            var user = userBox.SelectedItem as User;
            if (user == null) throw new ArgumentException("Создайте или выберите покупателя сверху.");
            return user.Id;
        }
        /// <summary>Возвращает выбранный товар каталога.</summary>
        /// <returns>Товар выбранной строки.</returns>
        /// <exception cref="ArgumentException">Товар не выбран.</exception>
        private Product SelectedProduct()
        {
            var product = productsGrid.CurrentRow == null ? null : productsGrid.CurrentRow.DataBoundItem as Product;
            if (product == null) throw new ArgumentException("Выберите товар в каталоге.");
            return product;
        }
        /// <summary>Возвращает выбранную позицию корзины.</summary>
        /// <returns>Строка корзины текущего покупателя.</returns>
        /// <exception cref="ArgumentException">Позиция не выбрана.</exception>
        private CartRow SelectedCartRow()
        {
            var row = cartGrid.CurrentRow == null ? null : cartGrid.CurrentRow.DataBoundItem as CartRow;
            if (row == null) throw new ArgumentException("Выберите позицию корзины.");
            return row;
        }
        /// <summary>Перечитывает каталог и покупателей, сохраняя выбранного покупателя по Id.</summary>
        private void RefreshAll()
        {
            if (shop == null) return;
            int id = userBox.SelectedItem is User ? ((User)userBox.SelectedItem).Id : 0;
            refreshing = true;
            try
            {
                productsGrid.DataSource = shop.Products.GetAll(grouped);
                var users = shop.Users.GetAll();
                usersGrid.DataSource = users;
                userBox.DisplayMember = "Name"; userBox.ValueMember = "Id"; userBox.DataSource = users;
                if (users.Any(u => u.Id == id)) userBox.SelectedValue = id;
            }
            finally { refreshing = false; }
            RefreshUserData();
            ProductSelected(this, EventArgs.Empty);
            UserSelected(this, EventArgs.Empty);
        }
        /// <summary>Показывает только корзину и историю выбранного покупателя.</summary>
        private void RefreshUserData()
        {
            var user = userBox.SelectedItem as User;
            if (user == null) { cartGrid.DataSource = null; historyGrid.DataSource = null; totalLabel.Text = "Итого: 0"; return; }
            var cart = shop.Cart.GetAll(user.Id);
            cartGrid.DataSource = cart;
            totalLabel.Text = "Итого по текущим ценам: " + cart.Sum(r => r.Total).ToString("0.00");
            historyGrid.DataSource = shop.History.GetAll(user.Id).Select(p => new
            { p.PurchasedAt, p.ProductName, p.Quantity, p.UnitPrice, Total = p.UnitPrice * p.Quantity, p.ReceiptId }).ToList();
        }
        /// <summary>Читает поля редактора и сохраняет товар.</summary>
        /// <param name="id">Ноль для нового товара или ключ выбранного.</param>
        private void SaveProduct(int id)
        { shop.Products.Save(id, nameBox.Text, typeBox.Text, sellerBox.Text, priceBox.Value, (int)stockBox.Value); }

        /// <summary>Добавляет новый товар из полей редактора.</summary>
        /// <param name="sender">Элемент, вызвавший событие.</param>
        /// <param name="e">Параметры события интерфейса.</param>
        private void AddProduct(object sender, EventArgs e)
        {
            Run(() => SaveProduct(0), "Товар добавлен.");
        }

        /// <summary>Сохраняет поля выбранного товара, включая название.</summary>
        /// <param name="sender">Элемент, вызвавший событие.</param>
        /// <param name="e">Параметры события интерфейса.</param>
        private void EditProduct(object sender, EventArgs e)
        {
            Run(() => SaveProduct(SelectedProduct().Id), "Товар изменён.");
        }

        /// <summary>Удаляет выбранный товар, если бизнес-правила разрешают.</summary>
        /// <param name="sender">Элемент, вызвавший событие.</param>
        /// <param name="e">Параметры события интерфейса.</param>
        private void DeleteProduct(object sender, EventArgs e)
        {
            Run(() => shop.Products.Delete(SelectedProduct().Id), "Товар удалён.");
        }

        /// <summary>Применяет указанный процент скидки к выбранному товару.</summary>
        /// <param name="sender">Элемент, вызвавший событие.</param>
        /// <param name="e">Параметры события интерфейса.</param>
        private void DiscountProduct(object sender, EventArgs e)
        {
            Run(() => shop.Products.Discount(SelectedProduct().Id, (int)discountBox.Value), "Скидка применена.");
        }

        /// <summary>Группирует каталог по типу без изменения записей.</summary>
        /// <param name="sender">Элемент, вызвавший событие.</param>
        /// <param name="e">Параметры события интерфейса.</param>
        private void GroupProducts(object sender, EventArgs e)
        {
            Run(() => { grouped = !grouped; }, "Порядок каталога изменён.");
        }

        /// <summary>Добавляет выбранный товар в корзину текущего покупателя.</summary>
        /// <param name="sender">Элемент, вызвавший событие.</param>
        /// <param name="e">Параметры события интерфейса.</param>
        private void AddToCart(object sender, EventArgs e)
        {
            Run(() => shop.Cart.Add(UserId(), SelectedProduct().Id, (int)quantityBox.Value), "Товар добавлен в корзину.");
        }

        /// <summary>Регистрирует покупателя и выбирает его.</summary>
        /// <param name="sender">Элемент, вызвавший событие.</param>
        /// <param name="e">Параметры события интерфейса.</param>
        private void CreateUser(object sender, EventArgs e)
        {
            Run(() => { int id = shop.Users.Save(0, userNameBox.Text); RefreshAll(); userBox.SelectedValue = id; }, "Покупатель создан.");
        }

        /// <summary>Меняет имя покупателя, выделенного в таблице покупателей.</summary>
        /// <param name="sender">Элемент, вызвавший событие.</param>
        /// <param name="e">Параметры события интерфейса.</param>
        private void EditUser(object sender, EventArgs e)
        {
            Run(() => { var user = usersGrid.CurrentRow == null ? null : usersGrid.CurrentRow.DataBoundItem as User; if (user == null) throw new ArgumentException("Выберите покупателя в таблице."); shop.Users.Save(user.Id, userNameBox.Text); }, "Имя покупателя изменено.");
        }

        /// <summary>Удаляет выделенного покупателя без связанных корзин и истории.</summary>
        /// <param name="sender">Элемент, вызвавший событие.</param>
        /// <param name="e">Параметры события интерфейса.</param>
        private void DeleteUser(object sender, EventArgs e)
        {
            Run(() => { var user = usersGrid.CurrentRow == null ? null : usersGrid.CurrentRow.DataBoundItem as User; if (user == null) throw new ArgumentException("Выберите покупателя в таблице."); shop.Users.Delete(user.Id); }, "Покупатель удалён.");
        }

        /// <summary>Устанавливает количество в выделенной позиции корзины.</summary>
        /// <param name="sender">Элемент, вызвавший событие.</param>
        /// <param name="e">Параметры события интерфейса.</param>
        private void ChangeQuantity(object sender, EventArgs e)
        {
            Run(() => shop.Cart.ChangeQuantity(UserId(), SelectedCartRow().Id, (int)cartQuantityBox.Value), "Количество изменено.");
        }

        /// <summary>Удаляет выбранную позицию из корзины текущего покупателя.</summary>
        /// <param name="sender">Элемент, вызвавший событие.</param>
        /// <param name="e">Параметры события интерфейса.</param>
        private void RemoveCartItem(object sender, EventArgs e)
        {
            Run(() => shop.Cart.Remove(UserId(), SelectedCartRow().Id), "Позиция удалена из корзины.");
        }

        /// <summary>Оформляет всю корзину одной транзакцией.</summary>
        /// <param name="sender">Элемент, вызвавший событие.</param>
        /// <param name="e">Параметры события интерфейса.</param>
        private void Checkout(object sender, EventArgs e)
        {
            Run(() => shop.Cart.Checkout(UserId()), "Покупка оформлена. Корзина очищена, история сохранена.");
        }

        /// <summary>Перечитывает данные после изменений в другом приложении.</summary>
        /// <param name="sender">Элемент, вызвавший событие.</param>
        /// <param name="e">Параметры события интерфейса.</param>
        private void RefreshClicked(object sender, EventArgs e)
        {
            Run(() => { }, "Данные обновлены.");
        }

        /// <summary>Обновляет корзину и историю при выборе другого покупателя.</summary>
        /// <param name="sender">Элемент, вызвавший событие.</param>
        /// <param name="e">Параметры события интерфейса.</param>
        private void UserChanged(object sender, EventArgs e)
        {
            if (!refreshing && shop != null) { try { RefreshUserData(); } catch (Exception ex) { statusLabel.Text = ex.GetBaseException().Message; } }
        }

        /// <summary>Заполняет редактор данными выбранного товара.</summary>
        /// <param name="sender">Элемент, вызвавший событие.</param>
        /// <param name="e">Параметры события интерфейса.</param>
        private void ProductSelected(object sender, EventArgs e)
        {
            if (refreshing || productsGrid.CurrentRow == null) return;
            var product = productsGrid.CurrentRow.DataBoundItem as Product;
            if (product == null) return;
            nameBox.Text = product.Name; typeBox.Text = product.Type; sellerBox.Text = product.SellerGnome;
            priceBox.Value = Math.Max(priceBox.Minimum, Math.Min(priceBox.Maximum, product.Price));
            stockBox.Value = Math.Max(0, product.Stock);
        }

        /// <summary>Заполняет поле имени выбранным покупателем.</summary>
        /// <param name="sender">Элемент, вызвавший событие.</param>
        /// <param name="e">Параметры события интерфейса.</param>
        private void UserSelected(object sender, EventArgs e)
        {
            var user = usersGrid.CurrentRow == null ? null : usersGrid.CurrentRow.DataBoundItem as User; if (user != null) userNameBox.Text = user.Name;
        }

        /// <summary>Показывает количество выбранной позиции корзины.</summary>
        /// <param name="sender">Элемент, вызвавший событие.</param>
        /// <param name="e">Параметры события интерфейса.</param>
        private void CartSelected(object sender, EventArgs e)
        {
            var row = cartGrid.CurrentRow == null ? null : cartGrid.CurrentRow.DataBoundItem as CartRow; if (row != null) cartQuantityBox.Value = row.Quantity;
        }

        /// <summary>Очищает редактор для ввода нового товара.</summary>
        /// <param name="sender">Элемент, вызвавший событие.</param>
        /// <param name="e">Параметры события интерфейса.</param>
        private void NewProduct(object sender, EventArgs e)
        {
            productsGrid.ClearSelection(); productsGrid.CurrentCell = null; nameBox.Clear(); sellerBox.Clear(); typeBox.SelectedIndex = 0; priceBox.Value = 0; stockBox.Value = 0;
        }

    }
}

