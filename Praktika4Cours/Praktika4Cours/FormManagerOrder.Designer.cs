namespace Praktika4Cours
{
    partial class FormManagerOrder
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormManagerOrder));
            this.dataGridViewOrders = new System.Windows.Forms.DataGridView();
            this.buttonGoWork = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.dataGridViewOrdersServices = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOrders)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOrdersServices)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewOrders
            // 
            this.dataGridViewOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewOrders.Location = new System.Drawing.Point(300, 14);
            this.dataGridViewOrders.Margin = new System.Windows.Forms.Padding(4);
            this.dataGridViewOrders.Name = "dataGridViewOrders";
            this.dataGridViewOrders.RowHeadersWidth = 51;
            this.dataGridViewOrders.Size = new System.Drawing.Size(794, 318);
            this.dataGridViewOrders.TabIndex = 6;
            // 
            // buttonGoWork
            // 
            this.buttonGoWork.Location = new System.Drawing.Point(12, 492);
            this.buttonGoWork.Name = "buttonGoWork";
            this.buttonGoWork.Size = new System.Drawing.Size(281, 67);
            this.buttonGoWork.TabIndex = 7;
            this.buttonGoWork.Text = "Пустить в работу";
            this.buttonGoWork.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(12, 565);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(281, 67);
            this.button2.TabIndex = 8;
            this.button2.Text = "Пометить готовым к выдаче";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // dataGridViewOrdersServices
            // 
            this.dataGridViewOrdersServices.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewOrdersServices.Location = new System.Drawing.Point(300, 340);
            this.dataGridViewOrdersServices.Margin = new System.Windows.Forms.Padding(4);
            this.dataGridViewOrdersServices.Name = "dataGridViewOrdersServices";
            this.dataGridViewOrdersServices.RowHeadersWidth = 51;
            this.dataGridViewOrdersServices.Size = new System.Drawing.Size(798, 292);
            this.dataGridViewOrdersServices.TabIndex = 9;
            // 
            // FormManagerOrder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1107, 644);
            this.Controls.Add(this.dataGridViewOrdersServices);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.buttonGoWork);
            this.Controls.Add(this.dataGridViewOrders);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FormManagerOrder";
            this.Text = "Панель управления заказами";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOrders)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOrdersServices)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewOrders;
        private System.Windows.Forms.Button buttonGoWork;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.DataGridView dataGridViewOrdersServices;
    }
}