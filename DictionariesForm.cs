using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using Microsoft.VisualBasic;

namespace ProgramInterface
{
    public partial class DictionariesForm : Form
    {
        public DictionariesForm()
        {
            InitializeComponent();
            cmbTables.Items.Clear();
            cmbTables.Items.Add("Отделы");
            cmbTables.Items.Add("Категории");
            cmbTables.Items.Add("Поставщики");
            cmbTables.SelectedIndex = 0;
        }

        private void DictionariesForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        // Метод будет динамически подставлять имя колонки
        private void LoadData()
        {
            try
            {
                string tableName = "";
                string columnName = "";

                // Определяем таблицу и имя её основной колонки
                switch (cmbTables.SelectedItem.ToString())
                {
                    case "Отделы":
                        tableName = "departments";
                        columnName = "name";
                        break;
                    case "Категории":
                        tableName = "categories";
                        columnName = "category_name";
                        break;
                    case "Поставщики":
                        tableName = "manufacturers";
                        columnName = "name";
                        break;
                    default: return;
                }

                // Формируем запрос
                string query = $"SELECT id, {columnName} AS 'Название' FROM {tableName}";

                dgvData.DataSource = DbManager.ExecuteQuery(query);

                if (dgvData.Columns.Contains("id"))
                    dgvData.Columns["id"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при получении данных: " + ex.Message);
            }
        }
        private string GetTableName()
        {
            switch (cmbTables.SelectedItem.ToString())
            {
                case "Отделы": return "departments";
                case "Категории": return "categories";
                case "Поставщики": return "manufacturers";
                default: return "departments";
            }
        }

        private void cmbTables_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Вызываем окно ввода
            string newName = Interaction.InputBox("Введите название для справочника:", "Добавление записи");

            if (!string.IsNullOrWhiteSpace(newName))
            {
                string tableName = GetTableName();
                string query = $"INSERT INTO {tableName} (name) VALUES (@name)";
                MySqlParameter[] p = { new MySqlParameter("@name", newName) };

                DbManager.ExecuteNonQuery(query, p);
                LoadData(); // Обновляем таблицу
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvData.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvData.CurrentRow.Cells["id"].Value);
                string tableName = GetTableName();

                if (MessageBox.Show("Удалить выбранную запись?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    try
                    {
                        string query = $"DELETE FROM {tableName} WHERE id = @id";
                        MySqlParameter[] p = { new MySqlParameter("@id", id) };
                        DbManager.ExecuteNonQuery(query, p);
                        LoadData();
                    }
                    catch
                    {
                        MessageBox.Show("Нельзя удалить запись, так как она используется в основном инвентаре!");
                    }
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}