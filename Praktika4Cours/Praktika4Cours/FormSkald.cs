using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Praktika4Cours
{
    public partial class FormSkald : Form
    {
        public FormSkald()
        {
            InitializeComponent();
            FormAuth.SetFontRecursive(this, new Font("Franklin Gothic Medium", 12));
        }

        private void складские_операцииBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.складские_операцииBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.chistka_praktikaDataSet);

        }

        private void FormSkald_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "chistka_praktikaDataSet.Складские_операции". При необходимости она может быть перемещена или удалена.
            this.складские_операцииTableAdapter.Fill(this.chistka_praktikaDataSet.Складские_операции);

        }

        private void складские_операцииDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
