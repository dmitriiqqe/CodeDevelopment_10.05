using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace ProgramInterface
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            LoadInventoryData();
            LoadMovementsHistory();
        }

        // МЕТОД 1: Загрузка данных
        private void LoadInventoryData()
        {
            string query = @"
        SELECT 
            i.id, 
            i.inv_number AS 'Инв. №',
            m.name AS 'Производитель',
            it.model_name AS 'Модель',
            c.category_name AS 'Категория',
            i.purchase_price AS 'Цена',
            i.status AS 'Статус',
            d.name AS 'Отдел',
            e.full_name AS 'Ответственный'
        FROM inventory i
        JOIN items it ON i.item_id = it.id
        JOIN manufacturers m ON it.manufacturer_id = m.id
        JOIN categories c ON it.category_id = c.id
        JOIN departments d ON i.current_dept_id = d.id
        LEFT JOIN employees e ON i.current_emp_id = e.id";

            dgvInventory.DataSource = DbManager.ExecuteQuery(query);

            // Скрываем колонку ID, чтобы пользователь её не видел
            if (dgvInventory.Columns.Contains("id"))
            {
                dgvInventory.Columns["id"].Visible = false;
            }
        }

        // МЕТОД 2: Поиск
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string search = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(search))
            {
                LoadInventoryData();
                return;
            }

            // Здесь тоже добавляем i.id в SELECT
            string query = @"
        SELECT i.id, i.inv_number AS 'Инв. №', m.name AS 'Производитель', it.model_name AS 'Модель', 
               c.category_name AS 'Категория', i.purchase_price AS 'Цена', i.status AS 'Статус', 
               d.name AS 'Отдел', e.full_name AS 'Ответственный'
        FROM inventory i
        JOIN items it ON i.item_id = it.id
        JOIN manufacturers m ON it.manufacturer_id = m.id
        JOIN categories c ON it.category_id = c.id
        JOIN departments d ON i.current_dept_id = d.id
        LEFT JOIN employees e ON i.current_emp_id = e.id
        WHERE i.inv_number LIKE @search";

            MySqlParameter[] ps = { new MySqlParameter("@search", "%" + search + "%") };
            dgvInventory.DataSource = DbManager.ExecuteQuery(query, ps);

            // Скрываем ID после поиска
            if (dgvInventory.Columns.Contains("id"))
            {
                dgvInventory.Columns["id"].Visible = false;
            }
        }

        private void buttonOpenAddForm_Click(object sender, EventArgs e)
        {
            InventoryEditForm addForm = new InventoryEditForm();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                LoadInventoryData();
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
        }

        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadInventoryData();
        }

        private void buttonOpenMoveForm_Click(object sender, EventArgs e)
        {
            // Теперь dgvInventory.CurrentRow.Cells["id"] найдет значение, так как оно есть в DataSource
            if (dgvInventory.CurrentRow != null)
            {
                try
                {
                    int selectedId = Convert.ToInt32(dgvInventory.CurrentRow.Cells["id"].Value);

                    TransferForm moveForm = new TransferForm();
                    moveForm.InventoryId = selectedId;

                    if (moveForm.ShowDialog() == DialogResult.OK)
                    {
                        LoadInventoryData();
                        LoadMovementsHistory();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при получении ID: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите в таблице предмет, который хотите переместить.");
            }
        }
        private void LoadMovementsHistory()
        {
            // Запрос вытягивает инв. номер, модель, дату, куда переместили и причину
            string query = @"
        SELECT 
            i.inv_number AS 'Инв. №',
            it.model_name AS 'Предмет',
            m.move_date AS 'Дата',
            d.name AS 'Новый отдел',
            e.full_name AS 'Новый ответственный',
            m.reason AS 'Причина'
        FROM movements m
        JOIN inventory i ON m.inventory_id = i.id
        JOIN items it ON i.item_id = it.id
        JOIN departments d ON m.to_dept_id = d.id
        LEFT JOIN employees e ON m.to_emp_id = e.id
        ORDER BY m.move_date DESC"; // Сначала новые

            dgvMovements.DataSource = DbManager.ExecuteQuery(query);
        }

        private void btnFilterHistory_Click(object sender, EventArgs e)
        {
            string search = txtHistorySearch.Text.Trim();

            // Если поле пустое, просто загружаем всё
            if (string.IsNullOrEmpty(search))
            {
                LoadMovementsHistory();
                return;
            }

            // Запрос с фильтром по инв. номеру или названию модели
            string query = @"
        SELECT i.inv_number AS 'Инв. №', it.model_name AS 'Предмет', m.move_date AS 'Дата',
               d.name AS 'Новый отдел', e.full_name AS 'Новый ответственный', m.reason AS 'Причина'
        FROM movements m
        JOIN inventory i ON m.inventory_id = i.id
        JOIN items it ON i.item_id = it.id
        JOIN departments d ON m.to_dept_id = d.id
        LEFT JOIN employees e ON m.to_emp_id = e.id
        WHERE i.inv_number LIKE @s OR it.model_name LIKE @s";

            // Используем один параметр @s для обоих полей
            MySqlParameter[] ps = { new MySqlParameter("@s", "%" + search + "%") };
            dgvMovements.DataSource = DbManager.ExecuteQuery(query, ps);
        }

        private void btnResetHistory_Click(object sender, EventArgs e)
        {
            txtHistorySearch.Clear();
            LoadMovementsHistory();
        }

        private void отделыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Создаем экземпляр нашей формы справочников
            DictionariesForm dict = new DictionariesForm();

            // Показываем её пользователю
            dict.ShowDialog();

            // После закрытия справочников обновляем главную таблицу (вдруг отделы изменились)
            LoadInventoryData();
        }

        private void ExportToCSV(DataGridView dgv)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV файлы (*.csv)|*.csv";
            sfd.FileName = "Отчет.csv";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (System.IO.StreamWriter sw = new System.IO.StreamWriter(sfd.FileName, false, System.Text.Encoding.UTF8))
                    {
                        // Записываем заголовки колонок
                        for (int i = 0; i < dgv.ColumnCount; i++)
                        {
                            sw.Write(dgv.Columns[i].HeaderText + (i == dgv.ColumnCount - 1 ? "" : ";"));
                        }
                        sw.WriteLine();

                        // Записываем данные
                        foreach (DataGridViewRow row in dgv.Rows)
                        {
                            if (!row.IsNewRow)
                            {
                                for (int i = 0; i < dgv.ColumnCount; i++)
                                {
                                    sw.Write(row.Cells[i].Value?.ToString() + (i == dgv.ColumnCount - 1 ? "" : ";"));
                                }
                                sw.WriteLine();
                            }
                        }
                    }
                    MessageBox.Show("Отчет успешно сохранен!", "Готово");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при сохранении: " + ex.Message);
                }
            }
        }

        private void остаткиНаСкладеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // dgvInventory — главная таблица со склада
            ExportToCSV(dgvInventory);
        }

        private void историяПоСотрудникуToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Экспор таблицы истории
            ExportToCSV(dgvMovements);
        }
    }
}