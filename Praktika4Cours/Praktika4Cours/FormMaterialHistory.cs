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
    public partial class FormMaterialHistory : Form
    {
        public FormMaterialHistory()
        {
            InitializeComponent();
            FormAuth.SetFontRecursive(this, new Font("Franklin Gothic Medium", 12));
        }

        private void история_изменений_количестваBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.история_изменений_количестваBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.chistka_praktikaDataSet);

        }

        private void FormMaterialHistory_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "chistka_praktikaDataSet.История_изменений_количества". При необходимости она может быть перемещена или удалена.
            this.история_изменений_количестваTableAdapter.Fill(this.chistka_praktikaDataSet.История_изменений_количества);

        }

        private void история_изменений_количестваDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
