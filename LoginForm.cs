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
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string userLogin = txtLogin.Text.Trim();
            string userPass = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(userLogin) || string.IsNullOrEmpty(userPass))
            {
                MessageBox.Show("Введите логин и пароль!");
                return;
            }

            try
            {
                string query = "SELECT id, role FROM users WHERE login = @login AND password = @pass";

                MySql.Data.MySqlClient.MySqlParameter[] p = {
            new MySql.Data.MySqlClient.MySqlParameter("@login", userLogin),
            new MySql.Data.MySqlClient.MySqlParameter("@pass", userPass)
        };

                System.Data.DataTable dt = DbManager.ExecuteQuery(query, p);

                if (dt.Rows.Count > 0)
                {
                    // Успешный вход
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка БД: " + ex.Message);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
