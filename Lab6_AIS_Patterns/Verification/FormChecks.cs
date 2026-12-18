using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using EmployeeApp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Verification
{
    /// <summary>Проверяет реальные действия в форме без рефлексии.</summary>
    [TestClass]
    public class FormChecks
    {
        /// <summary>Добавляет сотрудников, декораторы и меняет банк через кнопки окна.</summary>
        [TestMethod]
        public void UserWorkflow()
        {
            Exception failure = null;
            var thread = new Thread(() =>
            {
                try
                {
                    CheckForm();
                }
                catch (Exception error)
                {
                    failure = error;
                }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            Assert.IsTrue(thread.Join(30000), "Окно не завершило проверку.");
            if (failure != null)
            {
                throw new AssertFailedException(failure.ToString());
            }
        }

        private static void CheckForm()
        {
            using (var form = new MainForm())
            {
                form.Show();
                Application.DoEvents();
                var name = (TextBox)form.Controls.Find("nameBox", true)[0];
                var salary = (NumericUpDown)form.Controls.Find("salaryBox", true)[0];
                var role = (ComboBox)form.Controls.Find("roleBox", true)[0];
                var bank = (ComboBox)form.Controls.Find("bankBox", true)[0];
                var grid = (DataGridView)form.Controls.Find("employeesGrid", true)[0];
                var info = (TextBox)form.Controls.Find("infoBox", true)[0];
                var status = (Label)form.Controls.Find("messageLabel", true)[0];
                Click(form, "bankButton");
                StringAssert.Contains(status.Text, "Выберите сотрудника");
                Click(form, "addButton");
                Assert.AreEqual(0, grid.Rows.Count);
                name.Text = "Анна";
                salary.Value = 10000;
                role.SelectedIndex = 0;
                Click(form, "addButton");
                Assert.AreEqual(1, grid.Rows.Count);
                Assert.AreEqual("Инженер", info.Text);
                var certificate = (TextBox)form.Controls.Find("certificateBox", true)[0];
                certificate.Text = "B1 Certificate";
                Click(form, "englishButton");
                ((TextBox)form.Controls.Find("scienceBox", true)[0]).Text = "Физика";
                ((TextBox)form.Controls.Find("dissertationBox", true)[0]).Text = "Исследование материалов";
                Click(form, "degreeButton");
                StringAssert.Contains(info.Text, "Инженер");
                StringAssert.Contains(info.Text, "Intermediate");
                StringAssert.Contains(info.Text, "Физика");
                bank.SelectedIndex = 1;
                Click(form, "bankButton");
                Click(form, "calculateButton");
                StringAssert.Contains(status.Text, "Газпромбанк");
                Assert.AreEqual(9850d, ReadAmount(grid));
                name.Text = "Анна Иванова";
                salary.Value = 20000;
                Click(form, "saveButton");
                Assert.AreEqual(19700d, ReadAmount(grid));
                StringAssert.Contains(info.Text, "B1 Certificate");
                StringAssert.Contains(info.Text, "Исследование материалов");
                string path = Environment.GetEnvironmentVariable("AIS_LAB6_PREVIEW");
                if (!string.IsNullOrEmpty(path))
                {
                    using (var image = new Bitmap(form.Width, form.Height))
                    {
                        form.DrawToBitmap(image, new Rectangle(0, 0, image.Width, image.Height));
                        image.Save(path);
                    }
                }

                Click(form, "newButton");
                name.Text = "Борис";
                role.SelectedIndex = 1;
                salary.Value = 10000;
                Click(form, "addButton");
                Assert.AreEqual("Менеджер", info.Text);
                grid.ClearSelection();
                grid.Rows[0].Selected = true;
                grid.CurrentCell = grid.Rows[0].Cells[0];
                Application.DoEvents();
                Assert.AreEqual(0, role.SelectedIndex);
                Assert.AreEqual("Анна Иванова", name.Text);
                Assert.AreEqual(19700d, ReadAmount(grid));
                Click(form, "deleteButton");
                Assert.AreEqual(1, grid.Rows.Count);
                Assert.AreEqual("Борис", name.Text);
                Assert.AreEqual("Менеджер", info.Text);
                Click(form, "deleteButton");
                Assert.AreEqual(0, grid.Rows.Count);
                Assert.AreEqual("", info.Text);
                form.Close();
            }
        }

        private static double ReadAmount(DataGridView grid)
        {
            return double.Parse(grid.SelectedRows[0].Cells[3].Value.ToString());
        }

        private static void Click(Form form, string name)
        {
            ((Button)form.Controls.Find(name, true)[0]).PerformClick();
            Application.DoEvents();
        }
    }
}
