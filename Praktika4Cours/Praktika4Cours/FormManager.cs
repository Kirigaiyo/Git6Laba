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
    public partial class FormManager : Form
    {
        int manager_id;
        public FormManager(int manager_id)
        {
            InitializeComponent();
            FormAuth.SetFontRecursive(this, new Font("Franklin Gothic Medium", 12));
            this.manager_id = manager_id;
        }

        private void buttonControlPartner_Click(object sender, EventArgs e)
        {
            FormManagerControlPartners form = new FormManagerControlPartners();
            form.ShowDialog();
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormAuth form = new FormAuth();
            form.Show();
        }

        private void buttonMaterialControl_Click(object sender, EventArgs e)
        {
            FormManagerControlMaterial form = new FormManagerControlMaterial();
            form.ShowDialog();
        }

        private void история_поставок_материаловBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {

        }

        private void buttonSupply_Click(object sender, EventArgs e)
        {
            FormSupply form = new FormSupply();
            form.ShowDialog();
        }

        private void FormManager_Load(object sender, EventArgs e)
        {

        }

        private void buttonEmployes_Click(object sender, EventArgs e)
        {
            FormEmployees form = new FormEmployees();
            form.ShowDialog();
        }

        private void buttonOrders_Click(object sender, EventArgs e)
        {
            FormManagerOrder form = new FormManagerOrder(manager_id);
            form.ShowDialog();
        }
    }
}
