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
    public partial class FormManagerControlMaterial : Form
    {
        public FormManagerControlMaterial()
        {
            InitializeComponent();
            FormAuth.SetFontRecursive(this, new Font("Franklin Gothic Medium", 12));
        }


        private void FormManagerControlMaterial_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            FormMaterial form = new FormMaterial();
            form.ShowDialog();
            this.Hide();
        }

        private void buttonMaterialHistory_Click(object sender, EventArgs e)
        {
            FormMaterialHistory form = new FormMaterialHistory();
            form.ShowDialog();
            this.Hide();

        }

        private void buttonSklad_Click(object sender, EventArgs e)
        {
            FormSkald form = new FormSkald();
            form.ShowDialog();
            this.Hide();
        }
    }
}
