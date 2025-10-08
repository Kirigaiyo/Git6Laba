using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace Praktika4Cours
{
    public partial class FormManagerAdd : Form
    {
        private readonly string connStr = FormAuth.connStr;

        public FormManagerAdd()
        {
            InitializeComponent();
            Load += FormManagerAdd_Load;
            FormAuth.SetFontRecursive(this, new Font("Franklin Gothic Medium", 12));
        }

        private void FormManagerAdd_Load(object sender, EventArgs e)
        {
            this.партнерыTableAdapter.Fill(this.chistka_praktikaDataSet.Партнеры);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Считываем данные партнёра из TextBox-ов
            string тип = типTextBox.Text.Trim();
            string наименование = наименованиеTextBox.Text.Trim();
            string юрАдрес = юридический_адресTextBox.Text.Trim();
            string инн = иННTextBox.Text.Trim();
            string фиоРук = фИО_руководителяTextBox.Text.Trim();
            string телефон = телефонTextBox.Text.Trim();
            string email = emailTextBox.Text.Trim();
            string логотип = логотипTextBox.Text.Trim();
            if (!decimal.TryParse(рейтингTextBox.Text, out decimal рейтинг)) рейтинг = 0;
            string адреса = адреса_пунктовTextBox.Text.Trim();

            // Логин и пароль
            string login = textBox2.Text.Trim();
            string passwordInput = textBox1.Text.Trim();
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(passwordInput))
            {
                MessageBox.Show("Введите логин и пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Хешируем пароль
            string passHash;
            using (var sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(passwordInput);
                byte[] hash = sha256.ComputeHash(bytes);
                passHash = Convert.ToBase64String(hash);
            }

            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        // Вставляем партнёра и получаем его ID
                        int newPartnerId;
                        using (var cmd = new SqlCommand(@"
                            INSERT INTO Партнеры
                            (Тип, Наименование, Юридический_адрес, ИНН, ФИО_руководителя, Телефон, Email, Логотип, Рейтинг, Адреса_пунктов)
                            OUTPUT INSERTED.ID_Партнера
                            VALUES
                            (@Тип,@Наименование,@ЮрАдрес,@ИНН,@ФИО,@Телефон,@Email,@Логотип,@Рейтинг,@Адреса)",
                            conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@Тип", тип);
                            cmd.Parameters.AddWithValue("@Наименование", наименование);
                            cmd.Parameters.AddWithValue("@ЮрАдрес", юрАдрес);
                            cmd.Parameters.AddWithValue("@ИНН", инн);
                            cmd.Parameters.AddWithValue("@ФИО", фиоРук);
                            cmd.Parameters.AddWithValue("@Телефон", телефон);
                            cmd.Parameters.AddWithValue("@Email", email);
                            cmd.Parameters.AddWithValue("@Логотип", логотип);
                            cmd.Parameters.AddWithValue("@Рейтинг", рейтинг);
                            cmd.Parameters.AddWithValue("@Адреса", адреса);
                            newPartnerId = (int)cmd.ExecuteScalar();
                        }

                        // Вставляем пользователя
                        using (var cmd = new SqlCommand(@"
                            INSERT INTO Пользователи
                            (ID_Партнера, Логин, Хеш_пароля, Роль)
                            VALUES
                            (@ID,@login,@hash,N'Партнер')",
                            conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@ID", newPartnerId);
                            cmd.Parameters.AddWithValue("@login", login);
                            cmd.Parameters.AddWithValue("@hash", passHash);
                            cmd.ExecuteNonQuery();
                        }

                        tran.Commit();
                        MessageBox.Show("Партнёр и учётная запись созданы.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.партнерыTableAdapter.Fill(this.chistka_praktikaDataSet.Партнеры);
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void партнерыBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.партнерыBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.chistka_praktikaDataSet);
        }

        private void пользователиBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
        }
    }
}
