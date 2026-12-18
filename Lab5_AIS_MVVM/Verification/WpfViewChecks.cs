using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using BusinessLogic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using ViewModels;
using WpfView;

namespace Verification
{
    /// <summary>Проверяет настоящее окно WPF и его привязки в отдельном STA-потоке.</summary>
    [TestClass]
    public class WpfViewChecks
    {
        /// <summary>Создаёт View после ViewModel, выполняет команды через кнопки и проверяет привязки.</summary>
        [TestMethod]
        public void WindowBindingsAndCommands()
        {
            Exception failure = null;
            var thread = new Thread(() =>
            {
                try
                {
                    CheckWindow();
                }
                catch (Exception error)
                {
                    failure = error;
                }
                finally
                {
                    Dispatcher.CurrentDispatcher.InvokeShutdown();
                }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            Assert.IsTrue(thread.Join(30000), "Окно не завершило проверку за 30 секунд.");
            if (failure != null)
            {
                throw new AssertFailedException(failure.ToString());
            }
        }

        private void CheckWindow()
        {
            using (var unit = new MemoryUnitOfWork())
            using (var model = new ShopServices(new Logic(unit), new UserLogic(unit), new CartLogic(unit), new HistoryLogic(unit)))
            using (ShopViewModel vm = new ViewModelManager(model).CreateShop())
            using (var errors = new StringWriter())
            {
                var listener = new TextWriterTraceListener(errors);
                PresentationTraceSources.DataBindingSource.Listeners.Add(listener);
                PresentationTraceSources.DataBindingSource.Switch.Level = SourceLevels.Error;
                View view = new ViewManager().CreateView(vm);
                try
                {
                    view.Show();
                    Flush();
                    Assert.AreSame(vm, view.DataContext);
                    model.Users.Save(0, "Анна");
                    model.Products.Save(0, "Мята", "Отвары", "Гном", 12.50m, 5);
                    Flush();
                    DataGrid table = FindProductTable(view);
                    Assert.IsNotNull(table);
                    Assert.AreEqual(1, table.Items.Count);
                    table.SelectedIndex = 0;
                    Flush();
                    Assert.AreEqual("Мята", vm.ProductDraft.Name);
                    TextBox name = FindTextBox(view, "Мята");
                    Assert.IsNotNull(name);
                    name.Text = "Ромашка";
                    Flush();
                    Assert.AreEqual("Ромашка", vm.ProductDraft.Name);
                    Click(view, "Сохранить товар");
                    Assert.AreEqual("Ромашка", unit.Products.ReadAll()[0].Name);
                    vm.Quantity = "2";
                    Click(view, "В корзину");
                    Assert.AreEqual(2, vm.Cart[0].Quantity);
                    Assert.AreEqual("Анна", vm.SelectedUser.Name);
                    Click(view, "Применить скидку");
                    Assert.AreEqual(11.25m, vm.Products[0].Price);
                    Click(view, "Обновить");
                    Assert.AreEqual(1, vm.Cart.Count);
                    Assert.IsNotNull(vm.SelectedProduct);
                    SaveImage(view);
                    int requests = 0;
                    vm.CartRequested += () =>
                    {
                        requests++;
                        CheckCartWindow(vm, view);
                    };
                    Click(view, "Открыть корзину");
                    Assert.AreEqual(1, requests);
                    listener.Flush();
                    Assert.AreEqual("", errors.ToString(), "Ошибки привязок XAML.");
                }
                finally
                {
                    view.Close();
                    PresentationTraceSources.DataBindingSource.Listeners.Remove(listener);
                    listener.Dispose();
                }
            }
        }

        private static void CheckCartWindow(ShopViewModel shop, View owner)
        {
            var viewModel = new CartViewModel(shop);
            View view = new ViewManager().CreateView(viewModel);
            view.Owner = owner;
            try
            {
                view.Show();
                Flush();
                Assert.AreSame(viewModel, view.DataContext);
                DataGrid table = FindCartTable(view);
                Assert.IsNotNull(table);
                Assert.AreEqual(1, table.Items.Count);
                table.SelectedIndex = 0;
                Flush();
                TextBox quantity = FindTextBox(view, "2");
                Assert.IsNotNull(quantity);
                quantity.Text = "abc";
                Click(view, "Изменить количество");
                Assert.AreEqual(2, shop.Cart[0].Quantity);
                quantity.Text = "3";
                Click(view, "Изменить количество");
                Assert.AreEqual(3, shop.Cart[0].Quantity);
                Assert.AreEqual(33.75m, shop.CartTotal);
                SaveImage(view, "AIS_CART_PREVIEW");
                table.SelectedIndex = 0;
                Flush();
                Click(view, "Убрать из корзины");
                Assert.AreEqual(0, table.Items.Count);
                shop.Quantity = "1";
                shop.AddToCartCommand.Execute();
                Flush();
                Assert.AreEqual(1, table.Items.Count);
                Click(view, "Купить всё");
                Assert.AreEqual(0, table.Items.Count);
                Assert.AreEqual(1, shop.History.Count);
                Assert.AreEqual(4, shop.Products[0].Stock);
            }
            finally
            {
                view.Close();
            }
            View secondView = new ViewManager().CreateView(new CartViewModel(shop));
            try
            {
                secondView.Owner = owner;
                secondView.Show();
                Flush();
                Assert.AreEqual(0, FindCartTable(secondView).Items.Count);
            }
            finally
            {
                secondView.Close();
            }
        }

        private static DataGrid FindCartTable(DependencyObject parent)
        {
            DataGrid table = parent as DataGrid;
            if (table != null && table.Columns.Count == 4)
            {
                return table;
            }
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                DataGrid result = FindCartTable(VisualTreeHelper.GetChild(parent, i));
                if (result != null)
                {
                    return result;
                }
            }
            return null;
        }

        private static void Flush()
        {
            Dispatcher.CurrentDispatcher.Invoke(DispatcherPriority.ApplicationIdle, new Action(() =>
            {
            }));
        }

        private static DataGrid FindProductTable(DependencyObject parent)
        {
            DataGrid table = parent as DataGrid;
            if (table != null && table.Columns.Count == 6)
            {
                return table;
            }

            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                DataGrid result = FindProductTable(VisualTreeHelper.GetChild(parent, i));
                if (result != null)
                {
                    return result;
                }
            }

            return null;
        }

        private static TextBox FindTextBox(DependencyObject parent, string text)
        {
            TextBox box = parent as TextBox;
            if (box != null && box.Text == text)
            {
                return box;
            }

            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                TextBox result = FindTextBox(VisualTreeHelper.GetChild(parent, i), text);
                if (result != null)
                {
                    return result;
                }
            }

            return null;
        }

        private static Button FindButton(DependencyObject parent, string text)
        {
            Button button = parent as Button;
            if (button != null && string.Equals(button.Content, text))
            {
                return button;
            }

            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                Button result = FindButton(VisualTreeHelper.GetChild(parent, i), text);
                if (result != null)
                {
                    return result;
                }
            }

            return null;
        }

        private static void Click(View view, string text)
        {
            Button button = FindButton(view, text);
            Assert.IsNotNull(button, text);
            Assert.IsNotNull(button.Command, text);
            Assert.IsTrue(button.Command.CanExecute(null));
            button.Command.Execute(null);
            Flush();
        }

        private static void SaveImage(View view, string environmentName = "AIS_WPF_PREVIEW")
        {
            string path = Environment.GetEnvironmentVariable(environmentName);
            if (string.IsNullOrEmpty(path))
            {
                return;
            }

            var image = new RenderTargetBitmap((int)view.ActualWidth, (int)view.ActualHeight, 96, 96, PixelFormats.Pbgra32);
            image.Render(view);
            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(image));
            using (var file = File.Create(path))
            {
                encoder.Save(file);
            }
        }
    }
}
