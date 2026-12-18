using System;
using System.Threading;
using System.Reflection;
using System.Linq;
using System.Windows.Forms;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using BusinessLogic;

namespace Verification
{
    /// <summary>Проверяет пользовательский сценарий формы без подключения к базе.</summary>
    [TestClass]
    public class UserInterfaceChecks
    {
        /// <summary>Создаёт покупателя и товар, меняет корзину, оформляет заказ и проверяет сохранение цены истории.</summary>
        [TestMethod]
        public void CartWorkflow()
        {
            Exception error = null;
            var thread = new Thread(() =>
            {
                try
                {
                    RunForm();
                }
                catch (Exception ex)
                {
                    error = ex;
                }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();
            if (error != null)
                throw error;
        }

        /// <summary>Выполняет сценарий в потоке, поддерживающем Windows Forms.</summary>
        private static void RunForm()
        {
            using (var unit = new MemoryUnitOfWork())
            {
                var shop = new ShopServices(new Logic(unit), new UserLogic(unit), new CartLogic(unit), new HistoryLogic(unit));
                using (var form = new WindowsFormsView.MainForm())
                using (var presenter = new Presenter.ShopPresenter(form, shop))
                {
                    presenter.Start();
                    form.ShowInTaskbar = false;
                    form.StartPosition = FormStartPosition.Manual;
                    form.Location = new System.Drawing.Point(-2000, -2000);
                    form.Show();
                    Application.DoEvents();
                    Field<TextBox>(form, "userNameBox").Text = "Тестовый покупатель";
                    Invoke(form, "CreateUser");
                    int user = shop.Users.GetAll().Single().Id;
                    Assert.AreEqual(user, ((Shared.UserDto)Field<ComboBox>(form, "userBox").SelectedItem).Id);
                    Invoke(form, "NewProduct");
                    Field<TextBox>(form, "nameBox").Text = "Мятный отвар";
                    Field<TextBox>(form, "sellerBox").Text = "Гномик Тим";
                    Field<NumericUpDown>(form, "priceBox").Value = 12.50m;
                    Field<NumericUpDown>(form, "stockBox").Value = 3;
                    Invoke(form, "AddProduct");
                    Assert.AreEqual(1, shop.Products.GetAll().Count);
                    Assert.AreEqual("Мятный отвар", Field<TextBox>(form, "nameBox").Text);
                    Invoke(form, "GroupProducts");
                    Assert.AreEqual(1, Field<DataGridView>(form, "productsGrid").Rows.Count);
                    Field<NumericUpDown>(form, "quantityBox").Value = 2;
                    Invoke(form, "AddToCart");
                    Assert.AreEqual(2, shop.Cart.GetAll(user).Single().Quantity);
                    Assert.IsTrue(Field<Label>(form, "totalLabel").Text.Contains("25"));
                    Field<TabControl>(form, "tabs").SelectedIndex = 2;
                    Field<NumericUpDown>(form, "cartQuantityBox").Value = 1;
                    Invoke(form, "ChangeQuantity");
                    Assert.AreEqual(1, shop.Cart.GetAll(user).Single().Quantity);
                    Invoke(form, "Checkout");
                    Assert.AreEqual(0, shop.Cart.GetAll(user).Count);
                    Assert.AreEqual(1, shop.History.GetAll(user).Count);
                    Assert.AreEqual(2, shop.Products.GetAll().Single().Stock);
                    Field<TabControl>(form, "tabs").SelectedIndex = 0;
                    Field<NumericUpDown>(form, "discountBox").Value = 50;
                    Invoke(form, "DiscountProduct");
                    Assert.AreEqual(6.25m, shop.Products.GetAll().Single().Price);
                    Assert.AreEqual(12.50m, shop.History.GetAll(user).Single().UnitPrice);
                    string preview = Environment.GetEnvironmentVariable("AIS_PREVIEW_PATH");
                    if (!string.IsNullOrEmpty(preview))
                    {
                        using (var bitmap = new System.Drawing.Bitmap(form.Width, form.Height))
                        {
                            form.DrawToBitmap(bitmap, new System.Drawing.Rectangle(0, 0, form.Width, form.Height));
                            bitmap.Save(preview);
                        }
                    }
                }
            }
        }

        /// <summary>Находит закрытое поле элемента формы для проверки поведения.</summary>
        /// <typeparam name="T">Ожидаемый тип элемента.</typeparam>
        /// <param name="form">Проверяемая форма.</param>
        /// <param name="name">Имя поля.</param>
        /// <returns>Элемент с указанным именем.</returns>
        private static T Field<T>(Form form, string name)
        {
            return (T)form.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(form);
        }

        /// <summary>Запускает обработчик пользовательской команды.</summary>
        /// <param name="form">Проверяемая форма.</param>
        /// <param name="name">Имя обработчика.</param>
        private static void Invoke(Form form, string name)
        {
            form.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(form, new object[] { null, EventArgs.Empty });
        }
    }
}
