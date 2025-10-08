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
    public partial class FormMaterial : Form
    {
        public FormMaterial()
        {
            InitializeComponent();
            FormAuth.SetFontRecursive(this, new Font("Franklin Gothic Medium", 12));
        }

        private void материалыBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.материалыBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.chistka_praktikaDataSet);

        }

        private void FormMaterial_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "chistka_praktikaDataSet.Материалы". При необходимости она может быть перемещена или удалена.
            this.материалыTableAdapter.Fill(this.chistka_praktikaDataSet.Материалы);

        }
    }
}
