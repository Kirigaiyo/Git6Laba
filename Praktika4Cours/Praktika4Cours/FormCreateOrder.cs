using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ClassLibraryCheckMaterials;

namespace Praktika4Cours
{
    public partial class FormCreateOrder : Form
    {
        private readonly int idPartner;
        private readonly string connStr = FormAuth.connStr;

        public FormCreateOrder(int idPartner)
        {
            InitializeComponent();
            this.idPartner = idPartner;
            FormAuth.SetFontRecursive(this, new Font("Franklin Gothic Medium", 12));
            Load += FormCreateOrder_Load;
            checkBox1.CheckedChanged += OnServiceSelectionChanged;
            checkBox2.CheckedChanged += OnServiceSelectionChanged;
            checkBox3.CheckedChanged += OnServiceSelectionChanged;
            numericUpDown1.ValueChanged += OnServiceSelectionChanged;
            numericUpDown2.ValueChanged += OnServiceSelectionChanged;
            numericUpDown3.ValueChanged += OnServiceSelectionChanged;
            button1.Click += button1_Click;
        }

        private void FormCreateOrder_Load(object sender, EventArgs e)
        {
            способ_полученияTextBox.Text = "Самовывоз";
            срок_выполненияDateTimePicker.Value = DateTime.Today.AddDays(3);
            numericUpDown1.Enabled = numericUpDown2.Enabled = numericUpDown3.Enabled = false;
            UpdateTotalDisplay();
        }

        private void OnServiceSelectionChanged(object sender, EventArgs e)
        {
            numericUpDown1.Enabled = checkBox1.Checked;
            numericUpDown2.Enabled = checkBox2.Checked;
            numericUpDown3.Enabled = checkBox3.Checked;

            if (!checkBox1.Checked) numericUpDown1.Value = 0;
            if (!checkBox2.Checked) numericUpDown2.Value = 0;
            if (!checkBox3.Checked) numericUpDown3.Value = 0;

            UpdateTotalDisplay();
        }

        private void UpdateTotalDisplay()
        {
            decimal total = CalculateTotalCost();
            decimal prepay = Math.Round(total * 0.5m, 2);
            предоплатаLabel2.Text = prepay.ToString("N2") + " руб.";
        }

        private decimal CalculateTotalCost()
        {
            decimal total = 0;
            if (checkBox1.Checked) total += numericUpDown1.Value * 150;
            if (checkBox2.Checked) total += numericUpDown2.Value * 800;
            if (checkBox3.Checked) total += numericUpDown3.Value * 300;
            return total;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!checkBox1.Checked && !checkBox2.Checked && !checkBox3.Checked)
            {
                MessageBox.Show("Выберите хотя бы одну услугу!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var services = new List<ServiceCheckRequest>();
            if (checkBox1.Checked)
                services.Add(new ServiceCheckRequest { ServiceId = 1, Quantity = (int)numericUpDown1.Value, ServiceName = "Стирка обычная" });
            if (checkBox2.Checked)
                services.Add(new ServiceCheckRequest { ServiceId = 3, Quantity = (int)numericUpDown2.Value, ServiceName = "Химчистка костюма" });
            if (checkBox3.Checked)
                services.Add(new ServiceCheckRequest { ServiceId = 5, Quantity = (int)numericUpDown3.Value, ServiceName = "Подшив брюк" });

            var checkResult = ClassMaterials.CheckMaterialsForOrder(connStr, services);
            if (!checkResult.IsOk)
            {
                MessageBox.Show("Недостаточно материалов:\n" + string.Join(Environment.NewLine, checkResult.Errors),
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal totalCost = CalculateTotalCost();
            decimal prepayAmount = Math.Round(totalCost * 0.5m, 2);

            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        int randomManagerId;
                        using (var cmdMgr = new SqlCommand("SELECT TOP 1 ID_Менеджера FROM Менеджеры ORDER BY NEWID()", conn, tran))
                        {
                            randomManagerId = (int)cmdMgr.ExecuteScalar();
                        }

                        var cmdOrder = new SqlCommand(@"
                            INSERT INTO Заказы
                            (ID_Партнера, ID_Менеджера, Предоплата, Полная_оплата, Способ_получения, Статус, Дата_предоплаты)
                            OUTPUT INSERTED.ID_Заказа
                            VALUES (@p, @m, @prepay, @total, @method, N'Создан', @due)", conn, tran);
                        cmdOrder.Parameters.AddWithValue("@p", idPartner);
                        cmdOrder.Parameters.AddWithValue("@m", randomManagerId);
                        cmdOrder.Parameters.AddWithValue("@prepay", prepayAmount);
                        cmdOrder.Parameters.AddWithValue("@total", totalCost);
                        cmdOrder.Parameters.AddWithValue("@method", способ_полученияTextBox.Text);
                        cmdOrder.Parameters.AddWithValue("@due", срок_выполненияDateTimePicker.Value);
                        int orderId = (int)cmdOrder.ExecuteScalar();

                        AddOrderItemWithMaterials(conn, tran, orderId, 1, (int)numericUpDown1.Value, 150);
                        AddOrderItemWithMaterials(conn, tran, orderId, 3, (int)numericUpDown2.Value, 800);
                        AddOrderItemWithMaterials(conn, tran, orderId, 5, (int)numericUpDown3.Value, 300);

                        tran.Commit();
                        MessageBox.Show(
                            $"Заказ #{orderId} создан!\nОбщая стоимость: {totalCost:N2} руб.\n" +
                            $"Предоплата: {prepayAmount:N2} руб.\nМенеджер №{randomManagerId}.",
                            "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Close();
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void AddOrderItemWithMaterials(SqlConnection conn, SqlTransaction tran, int orderId, int serviceId, int qty, decimal price)
        {
            if (qty == 0) return;
            var cmd = new SqlCommand(@"
                INSERT INTO Список_услуг_заказа 
                (ID_Заказа, ID_Услуги, Количество, Стоимость, Срок_выполнения)
                VALUES (@o, @s, @q, @cost, @due)", conn, tran);
            cmd.Parameters.AddWithValue("@o", orderId);
            cmd.Parameters.AddWithValue("@s", serviceId);
            cmd.Parameters.AddWithValue("@q", qty);
            cmd.Parameters.AddWithValue("@cost", price * qty);
            cmd.Parameters.AddWithValue("@due", срок_выполненияDateTimePicker.Value);
            cmd.ExecuteNonQuery();

            // Резерв материалов и запись операций можно вызвать здесь, если необходимо
        }
    }
}
