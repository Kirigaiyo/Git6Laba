using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace Praktika4Cours
{
    public partial class FormManagerControlPartners : Form
    {
        private readonly string connStr = FormAuth.connStr;

        public FormManagerControlPartners()
        {
            InitializeComponent();
            Load += FormManagerControlPartners_Load_1;
            FormAuth.SetFontRecursive(this, new Font("Franklin Gothic Medium", 12));
            партнерыDataGridView.CellDoubleClick += ПартнерыDataGridView_CellDoubleClick;
        }

        private void FormManagerControlPartners_Load_1(object sender, EventArgs e)
        {
            this.партнерыTableAdapter.Fill(this.chistka_praktikaDataSet.Партнеры);
        }

        private void ПартнерыDataGridView_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var cell = партнерыDataGridView.Rows[e.RowIndex].Cells[0]; // первый столбец
            if (cell?.Value == null)
            {
                MessageBox.Show("Не удалось получить ID партнера.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(cell.Value.ToString(), out int idPartner))
            {
                MessageBox.Show("Некорректный ID партнера.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var form = new FormManagerEdit(idPartner))
            {
                form.ShowDialog();
            }

            this.партнерыTableAdapter.Fill(this.chistka_praktikaDataSet.Партнеры);
        }



        private void buttonRating_Click(object sender, EventArgs e)
        {
            if (партнерыDataGridView.SelectedRows.Count == 0) return;
            int idPartner = Convert.ToInt32(партнерыDataGridView.SelectedRows[0].Cells["ID_Партнера"].Value);
            decimal newRate = numericUpDownRating.Value;
            string reason = richTextBoxRating.Text.Trim();
            if (string.IsNullOrEmpty(reason))
            {
                MessageBox.Show("Укажите причину изменения рейтинга.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        decimal oldRate;
                        using (var cmd = new SqlCommand("SELECT Рейтинг FROM Партнеры WHERE ID_Партнера=@id", conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@id", idPartner);
                            oldRate = Convert.ToDecimal(cmd.ExecuteScalar());
                        }
                        if (oldRate == newRate)
                        {
                            MessageBox.Show("Новый рейтинг совпадает с текущим.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                        using (var cmd = new SqlCommand("UPDATE Партнеры SET Рейтинг=@new WHERE ID_Партнера=@id", conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@new", newRate);
                            cmd.Parameters.AddWithValue("@id", idPartner);
                            cmd.ExecuteNonQuery();
                        }
                        using (var cmd = new SqlCommand(@"
                            INSERT INTO История_изменений_рейтинга
                            (ID_Партнера, Старый_рейтинг, Новый_рейтинг, Причина_изменения)
                            VALUES(@id,@old,@new,@why)", conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@id", idPartner);
                            cmd.Parameters.AddWithValue("@old", oldRate);
                            cmd.Parameters.AddWithValue("@new", newRate);
                            cmd.Parameters.AddWithValue("@why", reason);
                            cmd.ExecuteNonQuery();
                        }
                        tran.Commit();
                        MessageBox.Show($"Рейтинг изменен с {oldRate} на {newRate}.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.партнерыTableAdapter.Fill(this.chistka_praktikaDataSet.Партнеры);
                        richTextBoxRating.Clear();
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void buttonRatingHistory_Click(object sender, EventArgs e)
        {
            using (var form = new FormRatingHistory())
                form.ShowDialog();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            using (var form = new FormManagerAdd())
                form.ShowDialog();
            this.партнерыTableAdapter.Fill(this.chistka_praktikaDataSet.Партнеры);
        }
    }
}
