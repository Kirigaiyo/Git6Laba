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
    public partial class FormProizvodEmp : Form
    {
        public FormProizvodEmp()
        {
            InitializeComponent();
            FormAuth.SetFontRecursive(this, new Font("Franklin Gothic Medium", 12));
        }

        private void производственный_персоналBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.производственный_персоналBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.chistka_praktikaDataSet);

        }

        private void FormProizvodEmp_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "chistka_praktikaDataSet.Производственный_персонал". При необходимости она может быть перемещена или удалена.
            this.производственный_персоналTableAdapter.Fill(this.chistka_praktikaDataSet.Производственный_персонал);

        }

        private void производственный_персоналDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
