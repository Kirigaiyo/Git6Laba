using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Praktika4Cours
{
    public partial class FormManagerOrder : Form
    {
        private readonly int manager_id;

        public FormManagerOrder(int manager_id)
        {
            InitializeComponent();
            FormAuth.SetFontRecursive(this, new Font("Franklin Gothic Medium", 12));
            this.manager_id = manager_id;

            LoadOrders();
            dataGridViewOrders.SelectionChanged += DataGridViewOrders_SelectionChanged;
            buttonGoWork.Click += ButtonGoWork_Click;
            button2.Click += ButtonMarkReady_Click;
            UpdateButtonsState();
        }

        private void LoadOrders()
        {
            string sql = @"
                SELECT
                    o.ID_Заказа    AS [Номер заказа],
                    o.ID_Партнера  AS [ID партнера],
                    o.Предоплата   AS [Предоплата],
                    o.Полная_оплата AS [Полная оплата],
                    o.Способ_получения AS [Способ получения],
                    o.Статус       AS [Статус]
                FROM Заказы o
                WHERE o.ID_Менеджера = @mgr
                ORDER BY o.ID_Заказа";

            var dt = new DataTable();
            using (var conn = new SqlConnection(FormAuth.connStr))
            using (var cmd = new SqlCommand(sql, conn))
            using (var da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddWithValue("@mgr", manager_id);
                da.Fill(dt);
            }

            dataGridViewOrders.DataSource = dt;
            dataGridViewOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void DataGridViewOrders_SelectionChanged(object sender, EventArgs e)
        {
            LoadOrderServices();
            UpdateButtonsState();
        }

        private void LoadOrderServices()
        {
            if (dataGridViewOrders.SelectedRows.Count == 0)
            {
                dataGridViewOrdersServices.DataSource = null;
                return;
            }

            int orderId = (int)dataGridViewOrders.SelectedRows[0].Cells["Номер заказа"].Value;
            string sql = @"
        SELECT 
            s.Тип           AS [Тип услуги],
            s.Наименование  AS [Услуга],
            ls.Количество   AS [Количество],
            ls.Стоимость    AS [Стоимость]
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

            dataGridViewOrdersServices.DataSource = dt;
            dataGridViewOrdersServices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }


        private void UpdateButtonsState()
        {
            if (dataGridViewOrders.SelectedRows.Count == 0)
            {
                buttonGoWork.Enabled = button2.Enabled = false;
                return;
            }

            string status = dataGridViewOrders.SelectedRows[0].Cells["Статус"].Value.ToString();
            buttonGoWork.Enabled = status == "Предоплата внесена";
            button2.Enabled = status == "В работе";
        }

        private void ButtonGoWork_Click(object sender, EventArgs e)
        {
            ChangeOrderStatus(
                "UPDATE Заказы SET Статус = N'В работе' WHERE ID_Заказа = @id AND Статус = N'Предоплата внесена'",
                "Заказ переведен в работу");
        }

        private void ButtonMarkReady_Click(object sender, EventArgs e)
        {
            ChangeOrderStatus(
                "UPDATE Заказы SET Статус = N'Готов к выдаче' WHERE ID_Заказа = @id AND Статус = N'В работе'",
                "Заказ готов к выдаче");
        }

        private void ChangeOrderStatus(string sql, string message)
        {
            if (dataGridViewOrders.SelectedRows.Count == 0) return;

            int orderId = (int)dataGridViewOrders.SelectedRows[0].Cells["Номер заказа"].Value;
            using (var conn = new SqlConnection(FormAuth.connStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", orderId);
                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                if (rows > 0)
                {
                    MessageBox.Show(message, "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadOrders();
                    LoadOrderServices();
                }
                else
                {
                    MessageBox.Show("Действие невозможно для выбранного статуса.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
}
