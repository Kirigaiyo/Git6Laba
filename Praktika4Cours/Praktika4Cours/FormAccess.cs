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
    public partial class FormAccess : Form
    {
        public FormAccess()
        {
            InitializeComponent();
            FormAuth.SetFontRecursive(this, new Font("Franklin Gothic Medium", 12));
        }

        private void карты_доступаBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.карты_доступаBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.chistka_praktikaDataSet);

        }

        private void FormAccess_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "chistka_praktikaDataSet.Карты_доступа". При необходимости она может быть перемещена или удалена.
            this.карты_доступаTableAdapter.Fill(this.chistka_praktikaDataSet.Карты_доступа);

        }

        private void карты_доступаDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
