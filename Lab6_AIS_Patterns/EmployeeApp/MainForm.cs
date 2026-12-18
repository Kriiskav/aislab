using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Model;

namespace EmployeeApp
{
    /// <summary>Позволяет добавлять сотрудников, характеристики и менять банковскую стратегию.</summary>
    public partial class MainForm : Form
    {
        private readonly List<Employee> employees = new List<Employee>();
        private readonly List<IBankService> banks = new List<IBankService>();
        private bool updating;
        /// <summary>Создаёт элементы окна и подключает действия пользователя.</summary>
        public MainForm()
        {
            InitializeComponent();
            banks.Add(new Sberbank());
            banks.Add(new Gazprombank());
            foreach (IBankService bank in banks)
            {
                bankBox.Items.Add(bank.Name);
            }

            roleBox.SelectedIndex = 0;
            bankBox.SelectedIndex = 0;
            yearBox.Maximum = DateTime.Today.Year;
            yearBox.Value = DateTime.Today.Year;
            certificateDate.MaxDate = DateTime.Today;
            certificateDate.Value = DateTime.Today;
            newButton.Click += (sender, args) => NewEmployee();
            addButton.Click += (sender, args) => AddEmployee();
            saveButton.Click += (sender, args) => SaveEmployee();
            deleteButton.Click += (sender, args) => DeleteEmployee();
            bankButton.Click += (sender, args) => ChangeBank();
            englishButton.Click += (sender, args) => AddEnglish();
            degreeButton.Click += (sender, args) => AddDegree();
            calculateButton.Click += (sender, args) => CalculateSalary();
            employeesGrid.SelectionChanged += (sender, args) => SelectEmployee();
        }

        private int SelectedIndex()
        {
            if (employeesGrid.SelectedRows.Count == 0)
            {
                return -1;
            }

            return employeesGrid.SelectedRows[0].Index;
        }

        private bool RequireEmployee()
        {
            if (SelectedIndex() < 0)
            {
                messageLabel.Text = "Выберите сотрудника в таблице.";
                return false;
            }

            return true;
        }

        private void NewEmployee()
        {
            employeesGrid.ClearSelection();
            nameBox.Clear();
            salaryBox.Value = 0;
            roleBox.Enabled = true;
            roleBox.SelectedIndex = 0;
            bankBox.SelectedIndex = 0;
            infoBox.Clear();
            messageLabel.Text = "Введите данные и нажмите «Добавить».";
        }

        private void AddEmployee()
        {
            try
            {
                Employee employee;
                string name = nameBox.Text;
                double salary = (double)salaryBox.Value;
                IBankService bank = banks[bankBox.SelectedIndex];
                switch (roleBox.SelectedIndex)
                {
                    case 0:
                        employee = new Engineer(name, salary, bank);
                        break;
                    case 1:
                        employee = new Manager(name, salary, bank);
                        break;
                    default:
                        employee = new Scientist(name, salary, bank);
                        break;
                }

                employees.Add(employee);
                RefreshEmployees(employees.Count - 1);
                messageLabel.Text = "Сотрудник добавлен.";
            }
            catch (ArgumentException error)
            {
                messageLabel.Text = error.Message;
            }
        }

        private void SaveEmployee()
        {
            if (!RequireEmployee())
            {
                return;
            }

            try
            {
                int index = SelectedIndex();
                Employee employee = employees[index];
                employee.Name = nameBox.Text;
                employee.BaseSalary = (double)salaryBox.Value;
                employee.BankService = banks[bankBox.SelectedIndex];
                RefreshEmployees(index);
                messageLabel.Text = "Данные сохранены. Добавленные характеристики остались.";
            }
            catch (ArgumentException error)
            {
                messageLabel.Text = error.Message;
            }
        }

        private void DeleteEmployee()
        {
            if (!RequireEmployee())
            {
                return;
            }

            int index = SelectedIndex();
            employees.RemoveAt(index);
            RefreshEmployees(Math.Min(index, employees.Count - 1));
            if (employees.Count == 0)
            {
                NewEmployee();
            }

            messageLabel.Text = "Сотрудник удалён.";
        }

        private void ChangeBank()
        {
            if (!RequireEmployee())
            {
                return;
            }

            int index = SelectedIndex();
            employees[index].BankService = banks[bankBox.SelectedIndex];
            RefreshEmployees(index);
            messageLabel.Text = "Банк изменён у существующего сотрудника.";
        }

        private void AddEnglish()
        {
            if (!RequireEmployee())
            {
                return;
            }

            try
            {
                int index = SelectedIndex();
                employees[index] = new IntermediateEnglishCertificate(employees[index], certificateBox.Text, certificateDate.Value);
                RefreshEmployees(index);
                messageLabel.Text = "Добавлена характеристика: английский Intermediate.";
            }
            catch (ArgumentException error)
            {
                messageLabel.Text = error.Message;
            }
        }

        private void AddDegree()
        {
            if (!RequireEmployee())
            {
                return;
            }

            try
            {
                int index = SelectedIndex();
                employees[index] = new AcademicDegree(employees[index], scienceBox.Text, dissertationBox.Text, (int)yearBox.Value);
                RefreshEmployees(index);
                messageLabel.Text = "Добавлена характеристика: учёная степень.";
            }
            catch (ArgumentException error)
            {
                messageLabel.Text = error.Message;
            }
        }

        private void CalculateSalary()
        {
            if (!RequireEmployee())
            {
                return;
            }

            Employee employee = employees[SelectedIndex()];
            messageLabel.Text = "Выплата: " + employee.CalculateSalary().ToString("N2") + " руб.; банк: " + employee.BankService.Name + ".";
        }

        private void RefreshEmployees(int selectedIndex)
        {
            updating = true;
            try
            {
                employeesGrid.Rows.Clear();
                foreach (Employee employee in employees)
                {
                    employeesGrid.Rows.Add(employee.Name, employee.BaseSalary.ToString("N2"), employee.BankService.Name, employee.CalculateSalary().ToString("N2"));
                }

                employeesGrid.ClearSelection();
                if (selectedIndex >= 0 && selectedIndex < employees.Count)
                {
                    employeesGrid.Rows[selectedIndex].Selected = true;
                    employeesGrid.CurrentCell = employeesGrid.Rows[selectedIndex].Cells[0];
                }
            }
            finally
            {
                updating = false;
            }

            SelectEmployee();
        }

        private void SelectEmployee()
        {
            if (updating || SelectedIndex() < 0)
            {
                return;
            }

            Employee employee = employees[SelectedIndex()];
            nameBox.Text = employee.Name;
            salaryBox.Value = (decimal)employee.BaseSalary;
            bankBox.SelectedIndex = banks.IndexOf(employee.BankService);
            roleBox.SelectedIndex = roleBox.FindStringExact(employee.GetInfo().Split('\n')[0].Trim());
            roleBox.Enabled = false;
            infoBox.Text = employee.GetInfo();
        }
    }
}
