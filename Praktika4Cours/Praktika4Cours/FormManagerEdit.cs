using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace Praktika4Cours
{
    public partial class FormManagerEdit : Form
    {
        private readonly int partner_id;
        private readonly string connStr = FormAuth.connStr;

        public FormManagerEdit(int partner_id)
        {
            InitializeComponent();
            this.partner_id = partner_id;
            FormAuth.SetFontRecursive(this, new Font("Franklin Gothic Medium", 12));
        }

        private void FormManagerEdit_Load(object sender, EventArgs e)
        {
            // Загружаем данные партнера
            LoadPartnerData();
        }

        private void LoadPartnerData()
        {
            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(@"
                SELECT p.Тип, p.Наименование, p.Юридический_адрес, p.ИНН,
                       p.ФИО_руководителя, p.Телефон, p.Email, p.Логотип,
                       p.Рейтинг, p.Адреса_пунктов,
                       u.Логин
                  FROM Партнеры p
                  LEFT JOIN Пользователи u ON u.ID_Партнера = p.ID_Партнера
                 WHERE p.ID_Партнера = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", partner_id);
                conn.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        типTextBox.Text = rdr.GetString(0);
                        наименованиеTextBox.Text = rdr.GetString(1);
                        юридический_адресTextBox.Text = rdr.GetString(2);
                        иННTextBox.Text = rdr.GetString(3);
                        фИО_руководителяTextBox.Text = rdr.GetString(4);
                        телефонTextBox.Text = rdr.GetString(5);
                        emailTextBox.Text = rdr.GetString(6);
                        логотипTextBox.Text = rdr.GetString(7);
                        рейтингTextBox.Text = rdr.GetDecimal(8).ToString();
                        адреса_пунктовTextBox.Text = rdr.GetString(9);
                        textBoxLogin.Text = rdr.IsDBNull(10) ? "" : rdr.GetString(10);
                        textBoxPassword.Text = "";
                    }
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Считываем поля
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

            string login = textBoxLogin.Text.Trim();
            string newPassword = textBoxPassword.Text.Trim();

            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        // Обновление данных партнера
                        using (var cmd = new SqlCommand(@"
                            UPDATE Партнеры SET
                              Тип=@Тип, Наименование=@Наименование,
                              Юридический_адрес=@ЮрАдрес, ИНН=@ИНН,
                              ФИО_руководителя=@ФИО, Телефон=@Телефон,
                              Email=@Email, Логотип=@Логотип,
                              Рейтинг=@Рейтинг, Адреса_пунктов=@Адреса
                            WHERE ID_Партнера=@ID", conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@ID", partner_id);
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
                            cmd.ExecuteNonQuery();
                        }

                        // Обновление логина
                        using (var cmd = new SqlCommand(@"
                            UPDATE Пользователи
                              SET Логин=@login
                            WHERE ID_Партнера=@ID", conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@ID", partner_id);
                            cmd.Parameters.AddWithValue("@login", login);
                            cmd.ExecuteNonQuery();
                        }

                        // Если задан новый пароль — обновляем хеш
                        if (!string.IsNullOrEmpty(newPassword))
                        {
                            string passHash;
                            using (var sha256 = SHA256.Create())
                            {
                                byte[] bytes = Encoding.UTF8.GetBytes(newPassword);
                                passHash = Convert.ToBase64String(sha256.ComputeHash(bytes));
                            }
                            using (var cmd = new SqlCommand(@"
                                UPDATE Пользователи
                                   SET Хеш_пароля=@hash
                                 WHERE ID_Партнера=@ID", conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@ID", partner_id);
                                cmd.Parameters.AddWithValue("@hash", passHash);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        tran.Commit();
                        MessageBox.Show("Данные успешно сохранены.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Close();
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
