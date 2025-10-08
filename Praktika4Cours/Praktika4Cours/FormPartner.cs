using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Praktika4Cours
{
    public partial class FormPartner : Form
    {
        private readonly int id_partner;

        public FormPartner(int id_partner)
        {
            InitializeComponent();
            FormAuth.SetFontRecursive(this, new Font("Franklin Gothic Medium", 12));
            this.id_partner = id_partner;

            Load += FormPartner_Load;
            dataGridViewOrders.SelectionChanged += DataGridViewOrders_SelectionChanged;
            buttonPrepay.Click += buttonPrepay_Click;
            buttonPay.Click += buttonPay_Click;
            buttonCancel.Click += buttonCancel_Click;
            button1.Click += button1_Click;
        }

        private void FormPartner_Load(object sender, EventArgs e)
        {
            LoadPartnerOrders();
            UpdateButtonsState();
            dataGridViewOrdersService.DataSource = null;
        }

        private void LoadPartnerOrders()
        {
            string connStr = FormAuth.connStr;
            string sql = @"
                SELECT
                    ID_Заказа        AS [Номер заказа],
                    Дата_предоплаты  AS [Дата предоплаты],
                    Полная_оплата    AS [Полная оплата],
                    Способ_получения AS [Способ получения],
                    Статус           AS [Статус]
                FROM Заказы
                WHERE ID_Партнера = @ID_Partner
                ORDER BY Дата_предоплаты DESC";

            var dt = new DataTable();
            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(sql, conn))
            using (var da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddWithValue("@ID_Partner", id_partner);
                da.Fill(dt);
            }

            dataGridViewOrders.DataSource = dt;
            dataGridViewOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewOrders.ReadOnly = true;
        }

        private void DataGridViewOrders_SelectionChanged(object sender, EventArgs e)
        {
            UpdateButtonsState();
            LoadOrderServices();
        }

        private void UpdateButtonsState()
        {
            bool hasRow = dataGridViewOrders.SelectedRows.Count > 0;
            if (!hasRow)
            {
                buttonPrepay.Enabled = buttonPay.Enabled = buttonCancel.Enabled = false;
                return;
            }
            string status = dataGridViewOrders.SelectedRows[0].Cells["Статус"].Value.ToString();
            buttonPrepay.Enabled = status == "Создан";
            buttonCancel.Enabled = status == "Создан";
            buttonPay.Enabled = status == "Готов к выдаче";
        }

        private void LoadOrderServices()
        {
            if (dataGridViewOrders.SelectedRows.Count == 0)
            {
                dataGridViewOrdersService.DataSource = null;
                return;
            }
            int orderId = (int)dataGridViewOrders.SelectedRows[0].Cells["Номер заказа"].Value;
            string sql = @"
                SELECT
                    s.Тип               AS [Тип услуги],
                    s.Наименование      AS [Услуга],
                    ls.Количество      AS [Количество],
                    ls.Стоимость       AS [Стоимость],
                    ls.Срок_выполнения AS [Срок выполнения]
                FROM Список_услуг_заказа ls
                JOIN Услуги s ON ls.ID_Услуги = s.ID_Услуги
                WHERE ls.ID_Заказа = @oid";

            var dt = new DataTable();
            using (var conn = new SqlConnection(FormAuth.connStr))
            using (var cmd = new SqlCommand(sql, conn))
            using (var da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddWithValue("@oid", orderId);
                da.Fill(dt);
            }

            dataGridViewOrdersService.DataSource = dt;
            dataGridViewOrdersService.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewOrdersService.ReadOnly = true;
        }

        private void ChangeOrder(string sql, string msg)
        {
            if (dataGridViewOrders.SelectedRows.Count == 0) return;
            int id = (int)dataGridViewOrders.SelectedRows[0].Cells["Номер заказа"].Value;
            using (var conn = new SqlConnection(FormAuth.connStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                if (cmd.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show(msg, "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadPartnerOrders();
                    LoadOrderServices();
                }
                else
                    MessageBox.Show("Невозможно выполнить действие для текущего статуса.",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void buttonPrepay_Click(object s, EventArgs e)
            => ChangeOrder(
                @"UPDATE Заказы SET Предоплата=Полная_оплата*0.5, Статус=N'Предоплата внесена'
                  WHERE ID_Заказа=@id AND Статус=N'Создан'",
                "Предоплата внесена");

        private void buttonPay_Click(object s, EventArgs e)
            => ChangeOrder(
                "UPDATE Заказы SET Статус=N'Завершен', Полная_оплата=Предоплата*2 WHERE ID_Заказа=@id AND Статус=N'Готов к выдаче'",
                "Заказ оплачен");

        private void buttonCancel_Click(object s, EventArgs e)
            => ChangeOrder(
                "UPDATE Заказы SET Статус=N'Отменен' WHERE ID_Заказа=@id AND Статус=N'Создан'",
                "Заказ отменен");

        private void button1_Click(object s, EventArgs e)
        {
            using (var f = new FormCreateOrder(id_partner))
                f.ShowDialog();
            LoadPartnerOrders();
        }

        private void buttonExit_Click(object s, EventArgs e)
        {
            Hide();
            new FormAuth().Show();
        }
    }
}
