using System;
using System.Linq;
using Shared;

namespace ConsoleView
{
    /// <summary>Читает команды пользователя и передаёт их Presenter через события.</summary>
    public class ConsoleMenu : IShopView
    {
        private ShopState state = new ShopState();
        /// <summary>Сообщает Presenter о введённой команде.</summary>
        public event EventHandler<ShopRequest> CommandRequested;
        /// <summary>Получает DTO для последующего показа в меню.</summary>
        /// <param name="state">Снимок данных модели.</param>
        public void Render(ShopState state)
        {
            this.state = state;
        }

        /// <summary>Выводит результат команды от Presenter.</summary>
        /// <param name="message">Текст результата или ошибки.</param>
        public void ShowMessage(string message)
        {
            Console.WriteLine(message);
        }

        /// <summary>Публикует действие пользователя.</summary>
        /// <param name="request">Данные команды.</param>
        private void Send(ShopRequest request)
        {
            CommandRequested?.Invoke(this, request);
        }

        /// <summary>Читает формат цены без выполнения бизнес-правил.</summary>
        /// <param name="text">Строка с точкой или запятой.</param>
        /// <returns>Десятичное значение.</returns>
        private static decimal ReadPrice(string text)
        {
            decimal value;
            if (!decimal.TryParse(text.Replace(',', '.'), System.Globalization.NumberStyles.AllowDecimalPoint | System.Globalization.NumberStyles.AllowLeadingSign, System.Globalization.CultureInfo.InvariantCulture, out value))
                throw new ArgumentException("Введите цену числом.");
            return value;
        }

        /// <summary>Запускает меню каталога, покупателей, корзины и истории.</summary>
        public void Run()
        {
            while (true)
            {
                Console.WriteLine("\n=== МАГАЗИН ГНОМИКОВ ===");
                var user = state.Users.FirstOrDefault(u => u.Id == state.UserId);
                Console.WriteLine("Покупатель: " + (user == null ? "не выбран" : user.Name));
                Console.WriteLine("1 Каталог | 2 Добавить товар | 3 Изменить | 4 Удалить | 5 Скидка | 6 Группировка");
                Console.WriteLine("7 Создать покупателя | 8 Выбрать покупателя | 9 Переименовать покупателя | 10 Удалить покупателя");
                Console.WriteLine("11 Добавить в корзину | 12 Корзина | 13 Количество в корзине | 14 Удалить из корзины");
                Console.WriteLine("15 Оформить покупку | 16 История | 0 Выход");
                try
                {
                    int command = Number("Команда: ");
                    if (command == 0)
                        return;
                    if (command == 1 || command == 6)
                    {
                        if (command == 6)
                            Send(new ShopRequest { Command = ShopCommand.Group });
                        PrintProducts();
                    }
                    else if (command == 2 || command == 3)
                    {
                        int id = command == 2 ? 0 : ChooseProduct();
                        if (command == 3 && id == 0)
                            continue;
                        string name = Text("Название: ");
                        Console.WriteLine("Тип: 1 Лечебная травка, 2 Волшебный порошочек, 3 Отвары");
                        int type = Number("Тип: ");
                        if (type < 1 || type > 3)
                            throw new ArgumentException("Неверный тип.");
                        string category = new[]
                        {
                            "Лечебная травка",
                            "Волшебный порошочек",
                            "Отвары"
                        }[type - 1];
                        string seller = Text("Продавец: ");
                        decimal price = Price();
                        Send(new ShopRequest { Command = ShopCommand.SaveProduct, Id = id, Name = name, Type = category, Seller = seller, Price = price, Stock = Number("Остаток: ") });
                    }
                    else if (command == 4 || command == 5)
                    {
                        int id = ChooseProduct();
                        if (id == 0)
                            continue;
                        if (command == 4)
                            Send(new ShopRequest { Command = ShopCommand.DeleteProduct, Id = id });
                        else
                            Send(new ShopRequest { Command = ShopCommand.Discount, Id = id, Percent = Number("Скидка 1–99%: ") });
                    }
                    else if (command == 7)
                        Send(new ShopRequest { Command = ShopCommand.SaveUser, Name = Text("Имя покупателя: ") });
                    else if (command == 8 || command == 9 || command == 10)
                    {
                        var users = state.Users;
                        for (int i = 0; i < users.Count; i++)
                            Console.WriteLine((i + 1) + ". " + users[i].Name);
                        int index = ChooseIndex(users.Count);
                        if (index < 0)
                            continue;
                        int id = users[index].Id;
                        if (command == 8)
                            Send(new ShopRequest { Command = ShopCommand.SelectUser, UserId = id });
                        else if (command == 9)
                            Send(new ShopRequest { Command = ShopCommand.SaveUser, Id = id, Name = Text("Новое имя: ") });
                        else
                        {
                            Send(new ShopRequest { Command = ShopCommand.DeleteUser, Id = id });
                        }
                    }
                    else if (command >= 11 && command <= 16)
                    {
                        if (state.UserId == 0)
                            throw new ArgumentException("Сначала создайте или выберите покупателя.");
                        if (command == 11)
                        {
                            int id = ChooseProduct();
                            if (id != 0)
                                Send(new ShopRequest { Command = ShopCommand.AddToCart, Id = id, Quantity = Number("Добавить единиц: ") });
                        }
                        else if (command == 12 || command == 13 || command == 14)
                        {
                            var rows = state.Cart;
                            for (int i = 0; i < rows.Count; i++)
                                Console.WriteLine($"{i + 1}. {rows[i].Name} | {rows[i].Quantity} шт. | цена {rows[i].UnitPrice} | сумма {rows[i].Total}");
                            Console.WriteLine("Итого по текущим ценам: " + rows.Sum(r => r.Total));
                            if (command == 12)
                                continue;
                            int index = ChooseIndex(rows.Count);
                            if (index < 0)
                                continue;
                            if (command == 13)
                                Send(new ShopRequest { Command = ShopCommand.ChangeQuantity, Id = rows[index].Id, Quantity = Number("Новое количество: ") });
                            else
                                Send(new ShopRequest { Command = ShopCommand.RemoveCartItem, Id = rows[index].Id });
                        }
                        else if (command == 15)
                            Send(new ShopRequest { Command = ShopCommand.Checkout });
                        else
                        {
                            var history = state.History;
                            if (history.Count == 0)
                                Console.WriteLine("История пуста.");
                            foreach (var row in history)
                                Console.WriteLine($"{row.PurchasedAt:g} | {row.ProductName} | {row.Quantity} шт. | цена {row.UnitPrice} | сумма {row.UnitPrice * row.Quantity} | заказ {row.ReceiptId}");
                        }
                    }
                    else
                        Console.WriteLine("Неизвестная команда.");
                }
                catch (OperationCanceledException)
                {
                    return;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Ошибка: " + ex.GetBaseException().Message);
                }
            }
        }

        /// <summary>Показывает каталог без изменения товаров.</summary>
        private void PrintProducts()
        {
            var products = state.Products;
            if (products.Count == 0)
                Console.WriteLine("Каталог пуст.");
            for (int i = 0; i < products.Count; i++)
                Console.WriteLine($"{i + 1}. {products[i].Name} | {products[i].Type} | {products[i].SellerGnome} | цена {products[i].Price} | остаток {products[i].Stock}");
        }

        /// <summary>Выбирает товар по номеру списка; номер не является ключом базы.</summary>

        /// <returns>Постоянный Id товара либо ноль при отмене.</returns>
        private int ChooseProduct()
        {
            var products = state.Products;
            for (int i = 0; i < products.Count; i++)
                Console.WriteLine($"{i + 1}. {products[i].Name} | {products[i].Type} | цена {products[i].Price} | остаток {products[i].Stock}");
            int index = ChooseIndex(products.Count);
            return index < 0 ? 0 : products[index].Id;
        }

        /// <summary>Читает допустимый номер позиции с возможностью отмены.</summary>
        /// <param name="count">Количество доступных позиций.</param>
        /// <returns>Индекс с нуля либо минус один при отмене или пустом списке.</returns>
        private static int ChooseIndex(int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Список пуст.");
                return -1;
            }

            while (true)
            {
                int number = Number("Номер (0 — назад): ");
                if (number == 0)
                    return -1;
                if (number > 0 && number <= count)
                    return number - 1;
                Console.WriteLine("Такого номера нет.");
            }
        }

        /// <summary>Читает текст и завершает меню при закрытии входного потока.</summary>
        /// <param name="prompt">Приглашение к вводу.</param>
        /// <returns>Введённая строка.</returns>
        private static string Text(string prompt)
        {
            Console.Write(prompt);
            string value = Console.ReadLine();
            if (value == null)
                throw new OperationCanceledException();
            return value;
        }

        /// <summary>Читает целое число с повторным запросом при ошибке формата.</summary>
        /// <param name="prompt">Приглашение.</param>
        /// <returns>Введённое целое число.</returns>
        private static int Number(string prompt)
        {
            while (true)
            {
                int value;
                if (int.TryParse(Text(prompt), out value))
                    return value;
                Console.WriteLine("Введите целое число.");
            }
        }

        /// <summary>Читает неотрицательную цену с запятой или точкой.</summary>
        /// <returns>Проверенная цена с двумя десятичными знаками.</returns>
        private static decimal Price()
        {
            while (true)
            {
                try
                {
                    return ReadPrice(Text("Цена: "));
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }
    }
}
