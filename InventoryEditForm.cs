using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace ProgramInterface
{
    public partial class InventoryEditForm : Form
    {
        public InventoryEditForm()
        {
            InitializeComponent();
            LoadDictionaries();
        }

        private void LoadDictionaries()
        {
            try
            {
                // 1. Загружаем модели товаров
                cmbItemModel.DataSource = DbManager.ExecuteQuery("SELECT id, model_name FROM items");
                cmbItemModel.DisplayMember = "model_name";
                cmbItemModel.ValueMember = "id";

                // 2. Загружаем отделы
                cmbCurrentDept.DataSource = DbManager.ExecuteQuery("SELECT id, name FROM departments");
                cmbCurrentDept.DisplayMember = "name";
                cmbCurrentDept.ValueMember = "id";

                // 3. Загружаем сотрудников
                cmbCurrentEmp.DataSource = DbManager.ExecuteQuery("SELECT id, full_name FROM employees");
                cmbCurrentEmp.DisplayMember = "full_name";
                cmbCurrentEmp.ValueMember = "id";

                // Загрузка поставщиков
                cmbSupplier.DataSource = DbManager.ExecuteQuery("SELECT id, name FROM suppliers");
                cmbSupplier.DisplayMember = "name";
                cmbSupplier.ValueMember = "id";
                cmbSupplier.SelectedIndex = -1; // Чтобы по умолчанию ничего не было выбрано
                if (cmbStatus.Items.Count == 0)
                {
                    cmbStatus.Items.AddRange(new string[] { "На складе", "В эксплуатации", "В ремонте", "Списано" });
                }

                // Сбрасываем выбор
                cmbItemModel.SelectedIndex = -1;
                cmbCurrentDept.SelectedIndex = -1;
                cmbCurrentEmp.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке данных: " + ex.Message);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // валидация
            if (cmbItemModel.SelectedValue == null || string.IsNullOrWhiteSpace(txtInvNumber.Text))
            {
                MessageBox.Show("Заполните модель и инвентарный номер!");
                return;
            }

            // Запрос с добавленным полем supplier_id
            string query = @"INSERT INTO inventory 
                    (inv_number, serial_number, item_id, purchase_price, purchase_date, status, current_dept_id, current_emp_id, supplier_id) 
                    VALUES (@inv, @serial, @item, @price, @date, @status, @dept, @emp, @supplier)";

            // Подготовка параметров
            string priceText = numPurchasePrice.Text.Replace(',', '.');

            MySqlParameter[] parameters = {
        new MySqlParameter("@inv", txtInvNumber.Text.Trim()),
        new MySqlParameter("@serial", txtSerialNumber.Text.Trim()),
        new MySqlParameter("@item", cmbItemModel.SelectedValue),
        new MySqlParameter("@price", string.IsNullOrWhiteSpace(priceText) ? "0" : priceText),
        new MySqlParameter("@date", dtpPurchaseDate.Value),
        new MySqlParameter("@status", cmbStatus.SelectedItem?.ToString() ?? "На складе"),
        new MySqlParameter("@dept", cmbCurrentDept.SelectedValue ?? DBNull.Value),
        new MySqlParameter("@emp", cmbCurrentEmp.SelectedValue ?? DBNull.Value),
        // Добавляем параметр для поставщика
        new MySqlParameter("@supplier", cmbSupplier.SelectedValue ?? DBNull.Value)
    };

            if (DbManager.ExecuteNonQuery(query, parameters) > 0)
            {
                MessageBox.Show("Данные сохранены!");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void InventoryEditForm_Load(object sender, EventArgs e)
        {

        }
    }
}