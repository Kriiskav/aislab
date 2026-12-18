using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Model;

namespace Verification
{
    /// <summary>Проверяет декораторы, банковские стратегии и единое состояние сотрудника.</summary>
    [TestClass]
    public class PatternChecks
    {
        /// <summary>Проверяет исходные должности и обе комиссии.</summary>
        [TestMethod]
        public void RolesAndBanks()
        {
            Employee[] employees =
            {
                new Engineer("Анна", 10000, new Sberbank()),
                new Manager("Борис", 10000, new Sberbank()),
                new Scientist("Вера", 10000, new Sberbank())
            };
            string[] roles =
            {
                "Инженер",
                "Менеджер",
                "Учёный"
            };
            for (int i = 0; i < employees.Length; i++)
            {
                Assert.AreEqual(roles[i], employees[i].GetInfo());
                Assert.AreEqual(9900d, employees[i].CalculateSalary());
                employees[i].BankService = new Gazprombank();
                Assert.AreEqual(9850d, employees[i].CalculateSalary());
            }
        }

        /// <summary>Сохраняет обе характеристики независимо от порядка их добавления.</summary>
        /// <param name = "englishFirst">Признак добавления английского первым.</param>
        [DataTestMethod]
        [DataRow(true)]
        [DataRow(false)]
        public void DecoratorOrder(bool englishFirst)
        {
            Employee employee = new Engineer("Анна", 10000, new Sberbank());
            if (englishFirst)
            {
                employee = new IntermediateEnglishCertificate(employee, "B1 Certificate", new DateTime(2020, 5, 12));
                employee = new AcademicDegree(employee, "Физика", "Измерения", 2021);
            }
            else
            {
                employee = new AcademicDegree(employee, "Физика", "Измерения", 2021);
                employee = new IntermediateEnglishCertificate(employee, "B1 Certificate", new DateTime(2020, 5, 12));
            }

            string info = employee.GetInfo();
            Assert.IsTrue(info.StartsWith("Инженер"));
            StringAssert.Contains(info, "Intermediate");
            StringAssert.Contains(info, "B1 Certificate");
            StringAssert.Contains(info, "12.05.2020");
            StringAssert.Contains(info, "Физика");
            StringAssert.Contains(info, "Измерения");
            StringAssert.Contains(info, "2021");
            Assert.AreEqual(9900d, employee.CalculateSalary());
        }

        /// <summary>Проверяет смену банка до и после оборачивания без двойной комиссии.</summary>
        [TestMethod]
        public void BankAfterDecoration()
        {
            Employee original = new Scientist("Вера", 10000, new Sberbank());
            Employee wrapped = new AcademicDegree(original, "Химия", "Растворы", 2020);
            wrapped.BankService = new Gazprombank();
            Assert.AreSame(original.BankService, wrapped.BankService);
            Assert.AreEqual(9850d, original.CalculateSalary());
            Assert.AreEqual(9850d, wrapped.CalculateSalary());
            wrapped = new IntermediateEnglishCertificate(wrapped, "B1", DateTime.Today);
            Assert.AreEqual(9850d, wrapped.CalculateSalary());
            original.BankService = new Sberbank();
            Assert.AreEqual(9900d, wrapped.CalculateSalary());
            wrapped.BankService = new Gazprombank();
            Assert.AreEqual(9850d, wrapped.CalculateSalary());
        }

        /// <summary>Изменения имени и зарплаты доступны с любой стороны цепочки.</summary>
        [TestMethod]
        public void SharedEmployeeState()
        {
            Employee original = new Manager("Борис", 10000, new Sberbank());
            Employee first = new AcademicDegree(original, "Экономика", "Управление", 2020);
            Employee last = new IntermediateEnglishCertificate(first, "B1", DateTime.Today);
            last.Name = "Борис Иванов";
            last.BaseSalary = 20000;
            Assert.AreEqual("Борис Иванов", original.Name);
            Assert.AreEqual("Борис Иванов", first.Name);
            Assert.AreEqual(20000d, original.BaseSalary);
            Assert.AreEqual(19800d, last.CalculateSalary());
            original.BaseSalary = 30000;
            Assert.AreEqual(30000d, last.BaseSalary);
            Assert.AreEqual(29700d, last.CalculateSalary());
        }

        /// <summary>Допускает несколько характеристик одного вида без потери предыдущих.</summary>
        [TestMethod]
        public void MultipleCertificates()
        {
            Employee employee = new Engineer("Анна", 100, new Sberbank());
            employee = new IntermediateEnglishCertificate(employee, "Первый", DateTime.Today);
            employee = new IntermediateEnglishCertificate(employee, "Второй", DateTime.Today);
            StringAssert.Contains(employee.GetInfo(), "Первый");
            StringAssert.Contains(employee.GetInfo(), "Второй");
            Assert.AreEqual(99d, employee.CalculateSalary());
        }

        /// <summary>Разделяет стратегии разных сотрудников и допускает нулевую зарплату.</summary>
        [TestMethod]
        public void IndependentEmployeesAndRounding()
        {
            Employee first = new Engineer("Анна", 10000, new Sberbank());
            Employee second = new Manager("Борис", 10000, new Sberbank());
            first.BankService = new Gazprombank();
            Assert.AreEqual(9900d, second.CalculateSalary());
            Assert.AreEqual(9850d, first.CalculateSalary());
            first.BaseSalary = 0;
            Assert.AreEqual(0d, first.CalculateSalary());
            first.BaseSalary = 12.50;
            Assert.AreEqual(12.31d, first.CalculateSalary());
        }

        /// <summary>Отклоняет недопустимые суммы также при прямом вызове стратегии.</summary>
        /// <param name = "salary">Проверяемая сумма.</param>
        [DataTestMethod]
        [DataRow(-1d)]
        [DataRow(double.NaN)]
        [DataRow(double.PositiveInfinity)]
        [DataRow(1000000001d)]
        public void InvalidSalary(double salary)
        {
            Assert.ThrowsException<ArgumentException>(() => new Engineer("Анна", salary, new Sberbank()));
            Assert.ThrowsException<ArgumentException>(() => new Sberbank().CalculateSalary(salary));
            Assert.ThrowsException<ArgumentException>(() => new Gazprombank().CalculateSalary(salary));
        }

        /// <summary>Не допускает пустые данные, отсутствие банка и будущие даты.</summary>
        [TestMethod]
        public void InvalidData()
        {
            Employee employee = new Engineer("Анна", 100, new Sberbank());
            Assert.ThrowsException<ArgumentException>(() => employee.Name = " ");
            Assert.ThrowsException<ArgumentNullException>(() => employee.BankService = null);
            Assert.ThrowsException<ArgumentNullException>(() => new AcademicDegree(null, "Физика", "Тема", 2020));
            Assert.ThrowsException<ArgumentException>(() => new AcademicDegree(employee, "", "Тема", 2020));
            Assert.ThrowsException<ArgumentException>(() => new AcademicDegree(employee, "Физика", "", 2020));
            Assert.ThrowsException<ArgumentException>(() => new AcademicDegree(employee, "Физика", "Тема", DateTime.Today.Year + 1));
            Assert.ThrowsException<ArgumentException>(() => new IntermediateEnglishCertificate(employee, "", DateTime.Today));
            Assert.ThrowsException<ArgumentException>(() => new IntermediateEnglishCertificate(employee, "B1", DateTime.Today.AddDays(1)));
            Assert.AreEqual("Инженер", employee.GetInfo());
            Assert.AreEqual("Анна", employee.Name);
        }

        /// <summary>Обёртка сохраняет полиморфное поведение новой должности и нового банка.</summary>
        [TestMethod]
        public void FutureEmployeeAndBank()
        {
            Employee employee = new FutureEmployee("Тест", 100, new Sberbank());
            employee = new AcademicDegree(employee, "Физика", "Тема", 2020);
            Assert.IsTrue(employee.GetInfo().StartsWith("Новая должность"));
            Assert.AreEqual(100d, employee.CalculateSalary());
            employee.BankService = new FutureBank();
            Assert.AreEqual(98d, employee.CalculateSalary());
        }

        private class FutureEmployee : Employee
        {
            /// <summary>Создаёт дополнительную должность для проверки расширения.</summary>
            /// <param name = "name">Имя сотрудника.</param>
            /// <param name = "salary">Зарплата.</param>
            /// <param name = "bank">Стратегия выплаты.</param>
            public FutureEmployee(string name, double salary, IBankService bank) : base(name, salary, bank)
            {
            }

            /// <summary>Возвращает название дополнительной должности.</summary>
            /// <returns>Название должности.</returns>
            public override string GetInfo()
            {
                return "Новая должность";
            }

            /// <summary>Проверяет сохранение переопределённого поведения после оборачивания.</summary>
            /// <returns>Выплата с тестовым дополнением.</returns>
            public override double CalculateSalary()
            {
                return base.CalculateSalary() + 1;
            }
        }

        private class FutureBank : IBankService
        {
            /// <summary>Название дополнительной стратегии для теста.</summary>
            public string Name
            {
                get
                {
                    return "Новый банк";
                }
            }

            /// <summary>Проверяет подключение новой стратегии без изменения Employee.</summary>
            /// <param name = "baseSalary">Зарплата до комиссии.</param>
            /// <returns>Тестовая выплата после комиссии 3%.</returns>
            public double CalculateSalary(double baseSalary)
            {
                return baseSalary * 0.97;
            }
        }
    }
}
