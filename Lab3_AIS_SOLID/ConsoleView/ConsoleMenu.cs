using System;
using System.Linq;
using BusinessLogic;
namespace ConsoleView
{
    /// <summary>Читает команды консоли и передаёт проверенные значения службам магазина.</summary>
    public static class ConsoleMenu
    {
        /// <summary>Запускает меню каталога, покупателей, корзины и истории.</summary>
        /// <param name="shop">Готовые службы магазина.</param>
        public static void Run(ShopServices shop)
        {
            int userId = 0;
            while (true)
            {
                Console.WriteLine("\n=== МАГАЗИН ГНОМИКОВ ===");
                var user = shop.Users.GetAll().FirstOrDefault(u => u.Id == userId);
                Console.WriteLine("Покупатель: " + (user == null ? "не выбран" : user.Name));
                Console.WriteLine("1 Каталог | 2 Добавить товар | 3 Изменить | 4 Удалить | 5 Скидка | 6 Группировка");
                Console.WriteLine("7 Создать покупателя | 8 Выбрать покупателя | 9 Переименовать покупателя | 10 Удалить покупателя");
                Console.WriteLine("11 Добавить в корзину | 12 Корзина | 13 Количество в корзине | 14 Удалить из корзины");
                Console.WriteLine("15 Оформить покупку | 16 История | 0 Выход");
                try
                {
                    int command = Number("Команда: ");
                    if (command == 0) return;
                    if (command == 1 || command == 6) PrintProducts(shop, command == 6);
                    else if (command == 2 || command == 3)
                    {
                        int id = command == 2 ? 0 : ChooseProduct(shop);
                        if (command == 3 && id == 0) continue;
                        string name = Text("Название: ");
                        Console.WriteLine("Тип: 1 Лечебная травка, 2 Волшебный порошочек, 3 Отвары");
                        int type = Number("Тип: ");
                        if (type < 1 || type > 3) throw new ArgumentException("Неверный тип.");
                        string category = new[] { "Лечебная травка", "Волшебный порошочек", "Отвары" }[type - 1];
                        string seller = Text("Продавец: ");
                        decimal price = Price();
                        shop.Products.Save(id, name, category, seller, price, Number("Остаток: "));
                        Console.WriteLine("Товар сохранён.");
                    }
                    else if (command == 4 || command == 5)
                    {
                        int id = ChooseProduct(shop);
                        if (id == 0) continue;
                        if (command == 4) shop.Products.Delete(id);
                        else shop.Products.Discount(id, Number("Скидка 1–99%: "));
                        Console.WriteLine("Готово.");
                    }
                    else if (command == 7) userId = shop.Users.Save(0, Text("Имя покупателя: "));
                    else if (command == 8 || command == 9 || command == 10)
                    {
                        var users = shop.Users.GetAll();
                        for (int i = 0; i < users.Count; i++) Console.WriteLine((i + 1) + ". " + users[i].Name);
                        int index = ChooseIndex(users.Count);
                        if (index < 0) continue;
                        int id = users[index].Id;
                        if (command == 8) userId = id;
                        else if (command == 9) shop.Users.Save(id, Text("Новое имя: "));
                        else { shop.Users.Delete(id); if (userId == id) userId = 0; }
                    }
                    else if (command >= 11 && command <= 16)
                    {
                        if (userId == 0) throw new ArgumentException("Сначала создайте или выберите покупателя.");
                        if (command == 11)
                        {
                            int id = ChooseProduct(shop);
                            if (id != 0) shop.Cart.Add(userId, id, Number("Добавить единиц: "));
                        }
                        else if (command == 12 || command == 13 || command == 14)
                        {
                            var rows = shop.Cart.GetAll(userId);
                            for (int i = 0; i < rows.Count; i++)
                                Console.WriteLine($"{i + 1}. {rows[i].Name} | {rows[i].Quantity} шт. | цена {rows[i].UnitPrice} | сумма {rows[i].Total}");
                            Console.WriteLine("Итого по текущим ценам: " + rows.Sum(r => r.Total));
                            if (command == 12) continue;
                            int index = ChooseIndex(rows.Count);
                            if (index < 0) continue;
                            if (command == 13) shop.Cart.ChangeQuantity(userId, rows[index].Id, Number("Новое количество: "));
                            else shop.Cart.Remove(userId, rows[index].Id);
                        }
                        else if (command == 15) Console.WriteLine("Заказ оформлен: " + shop.Cart.Checkout(userId));
                        else
                        {
                            var history = shop.History.GetAll(userId);
                            if (history.Count == 0) Console.WriteLine("История пуста.");
                            foreach (var row in history)
                                Console.WriteLine($"{row.PurchasedAt:g} | {row.ProductName} | {row.Quantity} шт. | цена {row.UnitPrice} | сумма {row.UnitPrice * row.Quantity} | заказ {row.ReceiptId}");
                        }
                    }
                    else Console.WriteLine("Неизвестная команда.");
                }
                catch (OperationCanceledException) { return; }
                catch (Exception ex) { Console.WriteLine("Ошибка: " + ex.GetBaseException().Message); }
            }
        }
        /// <summary>Показывает каталог без изменения товаров.</summary>
        /// <param name="shop">Службы магазина.</param>
        /// <param name="grouped">Сортировать ли по категории.</param>
        private static void PrintProducts(ShopServices shop, bool grouped)
        {
            var products = shop.Products.GetAll(grouped);
            if (products.Count == 0) Console.WriteLine("Каталог пуст.");
            for (int i = 0; i < products.Count; i++)
                Console.WriteLine($"{i + 1}. {products[i].Name} | {products[i].Type} | {products[i].SellerGnome} | цена {products[i].Price} | остаток {products[i].Stock}");
        }
        /// <summary>Выбирает товар по номеру списка; номер не является ключом базы.</summary>
        /// <param name="shop">Службы магазина.</param>
        /// <returns>Постоянный Id товара либо ноль при отмене.</returns>
        private static int ChooseProduct(ShopServices shop)
        {
            var products = shop.Products.GetAll();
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
            if (count == 0) { Console.WriteLine("Список пуст."); return -1; }
            while (true)
            {
                int number = Number("Номер (0 — назад): ");
                if (number == 0) return -1;
                if (number > 0 && number <= count) return number - 1;
                Console.WriteLine("Такого номера нет.");
            }
        }
        /// <summary>Читает текст и завершает меню при закрытии входного потока.</summary>
        /// <param name="prompt">Приглашение к вводу.</param>
        /// <returns>Введённая строка.</returns>
        private static string Text(string prompt)
        { Console.Write(prompt); string value = Console.ReadLine(); if (value == null) throw new OperationCanceledException(); return value; }
        /// <summary>Читает целое число с повторным запросом при ошибке формата.</summary>
        /// <param name="prompt">Приглашение.</param>
        /// <returns>Введённое целое число.</returns>
        private static int Number(string prompt)
        {
            while (true) { int value; if (int.TryParse(Text(prompt), out value)) return value; Console.WriteLine("Введите целое число."); }
        }
        /// <summary>Читает неотрицательную цену с запятой или точкой.</summary>
        /// <returns>Проверенная цена с двумя десятичными знаками.</returns>
        private static decimal Price()
        {
            while (true) { try { return Validation.ReadPrice(Text("Цена: ")); } catch (ArgumentException ex) { Console.WriteLine(ex.Message); } }
        }
    }
}
