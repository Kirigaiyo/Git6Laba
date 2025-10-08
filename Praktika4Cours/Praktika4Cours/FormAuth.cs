using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Praktika4Cours
{
    public partial class FormAuth : Form
    {

        
        public delegate DialogResult MessageBoxShowDelegate(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon);
        public MessageBoxShowDelegate MessageBoxShowCallback { get; set; }

        // Изменить все вызовы ShowMessage на:
        private void ShowMessage(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon)
        {
            if (MessageBoxShowCallback != null)
                MessageBoxShowCallback(text, caption, buttons, icon);
            else
                ShowMessage(text, caption, buttons, icon);
        }

        public static void SetFontRecursive(Control control, Font font)
        {
            control.Font = font;
            foreach (Control child in control.Controls)
            {
                SetFontRecursive(child, font);
            }
            ApplyThemeRecursive(control);
        }

        public static void ApplyThemeRecursive(Control control)
        {
            Color mainColor = Color.White;
            Color additionalColor = ColorTranslator.FromHtml("#E0FFFF");
            Color accentColor = ColorTranslator.FromHtml("#00CED1");

            if (control is DataGridView dgv)
            {
                control.BackColor = additionalColor;
                dgv.BackgroundColor = additionalColor;
                dgv.DefaultCellStyle.BackColor = additionalColor;
                dgv.RowsDefaultCellStyle.BackColor = additionalColor;
                dgv.AlternatingRowsDefaultCellStyle.BackColor = mainColor;
                dgv.ColumnHeadersDefaultCellStyle.BackColor = accentColor;
            }
            else if (control is GroupBox)
                control.BackColor = additionalColor;
            else if (control is Button)
                control.BackColor = accentColor;
            else
                control.BackColor = mainColor;

            foreach (Control child in control.Controls)
                ApplyThemeRecursive(child);
        }


        static public string connStr = @"Data Source=DESKTOP-VJAI76M\SQLEXPRESS;Initial Catalog=Chistka_praktika;Integrated Security=true";
        private chistka_praktikaDataSet dataSet;
        private chistka_praktikaDataSet.ПользователиDataTable usersTable;
        private chistka_praktikaDataSetTableAdapters.ПользователиTableAdapter usersTableAdapter;

        public FormAuth()
        {
            InitializeComponent();
            SetFontRecursive(this, new Font("Franklin Gothic Medium", 12));
            dataSet = new chistka_praktikaDataSet();
            usersTable = new chistka_praktikaDataSet.ПользователиDataTable();
            usersTableAdapter = new chistka_praktikaDataSetTableAdapters.ПользователиTableAdapter();
        }

        private void buttonAuth_Click(object sender, EventArgs e)
        {
            string username = textBoxLogin.Text.Trim();
            string password = textBoxPassword.Text;

            if (string.IsNullOrEmpty(username) && string.IsNullOrEmpty(password))
            {
                ShowMessage("Пожалуйста, введите логин и пароль.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string hashedPassword = HashPassword(password);


            usersTable.Clear();
            usersTableAdapter.Fill(usersTable);


            var user = usersTable.FirstOrDefault(u =>
                u.Логин.Equals(username, StringComparison.OrdinalIgnoreCase) &&
                u.Хеш_пароля == hashedPassword);

            if (user != null)
            {
                string role = user.Роль;
                ShowMessage($"Успешный вход. Ваша роль: {role}.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (role == "Админ")
                {
                    //FormAdmin form = new FormAdmin();
                    //form.Show();
                }
                if (role == "Партнер")
                {
                    int id = user.ID_Партнера;
                    FormPartner form = new FormPartner(id);
                    form.Show();
                }
                if (role == "Менеджер")
                {
                    int id = user.ID_Менеджера;
                    FormManager form = new FormManager(id);
                    form.Show();
                }
                this.Hide();
            }
            else
            {
                ShowMessage("Неверный логин или пароль.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(password);
                byte[] hash = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }
    }
}
