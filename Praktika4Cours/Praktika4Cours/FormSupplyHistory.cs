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
    public partial class FormSupplyHistory : Form
    {
        public FormSupplyHistory()
        {
            InitializeComponent();
            FormAuth.SetFontRecursive(this, new Font("Franklin Gothic Medium", 12));
        }

        private void история_поставок_материаловBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.история_поставок_материаловBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.chistka_praktikaDataSet);

        }

        private void FormSupplyHistory_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "chistka_praktikaDataSet.История_поставок_материалов". При необходимости она может быть перемещена или удалена.
            this.история_поставок_материаловTableAdapter.Fill(this.chistka_praktikaDataSet.История_поставок_материалов);

        }

        private void история_поставок_материаловDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
