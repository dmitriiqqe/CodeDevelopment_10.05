using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient; 

namespace ProgramInterface
{
    public partial class TransferForm : Form
    {
        // Сюда мы передадим ID выбранного предмета из главной формы
        public int InventoryId { get; set; }

        public TransferForm()
        {
            InitializeComponent();
        }

        // Событие загрузки формы 
        private void TransferForm_Load(object sender, EventArgs e)
        {
            try
            {
                // Заполняем список новых отделов из базы данных
                cmbNewDept.DataSource = DbManager.ExecuteQuery("SELECT id, name FROM departments");
                cmbNewDept.DisplayMember = "name";
                cmbNewDept.ValueMember = "id";
                cmbNewDept.SelectedIndex = -1; // По умолчанию ничего не выбрано

                // Заполняем список сотрудников
                cmbNewEmp.DataSource = DbManager.ExecuteQuery("SELECT id, full_name FROM employees");
                cmbNewEmp.DisplayMember = "full_name";
                cmbNewEmp.ValueMember = "id";
                cmbNewEmp.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке справочников: " + ex.Message);
            }
        }

        // Кнопка "Оформить" (btnConfirm)
        private void btnConfirm_Click(object sender, EventArgs e)
        {
            // выбран ли отдел
            if (cmbNewDept.SelectedValue == null)
            {
                MessageBox.Show("Выберите новый отдел!");
                return;
            }

            try
            {
                // 1. Обновляем местоположение вещи в основной таблице inventory
                string updateQuery = @"UPDATE inventory 
                                     SET current_dept_id = @dept, 
                                         current_emp_id = @emp,
                                         status = 'Перемещено' 
                                     WHERE id = @id";

                MySqlParameter[] updateParams = {
                    new MySqlParameter("@dept", cmbNewDept.SelectedValue),
                    new MySqlParameter("@emp", cmbNewEmp.SelectedValue ?? DBNull.Value),
                    new MySqlParameter("@id", InventoryId)
                };

                // 2. Записываем факт перемещения в историю (таблица movements)
                string historyQuery = @"INSERT INTO movements (inventory_id, to_emp_id, to_dept_id, move_date, reason) 
                                      VALUES (@id, @toEmp, @toDept, @date, @reason)";

                MySqlParameter[] historyParams = {
                    new MySqlParameter("@id", InventoryId),
                    new MySqlParameter("@toEmp", cmbNewEmp.SelectedValue ?? DBNull.Value),
                    new MySqlParameter("@toDept", cmbNewDept.SelectedValue),
                    new MySqlParameter("@date", dtpTransferDate.Value),
                    new MySqlParameter("@reason", txtReason.Text.Trim())
                };

                // Выполняем запросы через менеджер БД
                DbManager.ExecuteNonQuery(updateQuery, updateParams);
                DbManager.ExecuteNonQuery(historyQuery, historyParams);

                MessageBox.Show("Перемещение успешно оформлено!");

                // Закрываем форму и возвращаем результат OK, чтобы главная форма обновила таблицу
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при оформлении перемещения: " + ex.Message);
            }
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close(); 
        }
    }
}