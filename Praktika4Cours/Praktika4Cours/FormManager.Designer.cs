namespace Praktika4Cours
{
    partial class FormManager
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormManager));
            this.buttonControlPartner = new System.Windows.Forms.Button();
            this.buttonEmployes = new System.Windows.Forms.Button();
            this.buttonSupply = new System.Windows.Forms.Button();
            this.buttonMaterialControl = new System.Windows.Forms.Button();
            this.buttonExit = new System.Windows.Forms.Button();
            this.buttonOrders = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // buttonControlPartner
            // 
            this.buttonControlPartner.Location = new System.Drawing.Point(17, 16);
            this.buttonControlPartner.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.buttonControlPartner.Name = "buttonControlPartner";
            this.buttonControlPartner.Size = new System.Drawing.Size(243, 64);
            this.buttonControlPartner.TabIndex = 0;
            this.buttonControlPartner.Text = "Управление партнёрами";
            this.buttonControlPartner.UseVisualStyleBackColor = true;
            this.buttonControlPartner.Click += new System.EventHandler(this.buttonControlPartner_Click);
            // 
            // buttonEmployes
            // 
            this.buttonEmployes.Location = new System.Drawing.Point(17, 229);
            this.buttonEmployes.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.buttonEmployes.Name = "buttonEmployes";
            this.buttonEmployes.Size = new System.Drawing.Size(244, 64);
            this.buttonEmployes.TabIndex = 5;
            this.buttonEmployes.Text = "Управление сотрудниками";
            this.buttonEmployes.UseVisualStyleBackColor = true;
            this.buttonEmployes.Click += new System.EventHandler(this.buttonEmployes_Click);
            // 
            // buttonSupply
            // 
            this.buttonSupply.Location = new System.Drawing.Point(17, 158);
            this.buttonSupply.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.buttonSupply.Name = "buttonSupply";
            this.buttonSupply.Size = new System.Drawing.Size(244, 64);
            this.buttonSupply.TabIndex = 6;
            this.buttonSupply.Text = "Управление поставками";
            this.buttonSupply.UseVisualStyleBackColor = true;
            this.buttonSupply.Click += new System.EventHandler(this.buttonSupply_Click);
            // 
            // buttonMaterialControl
            // 
            this.buttonMaterialControl.Location = new System.Drawing.Point(16, 86);
            this.buttonMaterialControl.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.buttonMaterialControl.Name = "buttonMaterialControl";
            this.buttonMaterialControl.Size = new System.Drawing.Size(244, 64);
            this.buttonMaterialControl.TabIndex = 4;
            this.buttonMaterialControl.Text = "Управление материалами и складом";
            this.buttonMaterialControl.UseVisualStyleBackColor = true;
            this.buttonMaterialControl.Click += new System.EventHandler(this.buttonMaterialControl_Click);
            // 
            // buttonExit
            // 
            this.buttonExit.Location = new System.Drawing.Point(872, 446);
            this.buttonExit.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.buttonExit.Name = "buttonExit";
            this.buttonExit.Size = new System.Drawing.Size(179, 94);
            this.buttonExit.TabIndex = 7;
            this.buttonExit.Text = "Выход";
            this.buttonExit.UseVisualStyleBackColor = true;
            this.buttonExit.Click += new System.EventHandler(this.buttonExit_Click);
            // 
            // buttonOrders
            // 
            this.buttonOrders.Location = new System.Drawing.Point(16, 301);
            this.buttonOrders.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.buttonOrders.Name = "buttonOrders";
            this.buttonOrders.Size = new System.Drawing.Size(244, 64);
            this.buttonOrders.TabIndex = 9;
            this.buttonOrders.Text = "Заказы";
            this.buttonOrders.UseVisualStyleBackColor = true;
            this.buttonOrders.Click += new System.EventHandler(this.buttonOrders_Click);
            // 
            // FormManager
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1067, 554);
            this.Controls.Add(this.buttonOrders);
            this.Controls.Add(this.buttonExit);
            this.Controls.Add(this.buttonSupply);
            this.Controls.Add(this.buttonEmployes);
            this.Controls.Add(this.buttonMaterialControl);
            this.Controls.Add(this.buttonControlPartner);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "FormManager";
            this.Text = "Меню Менеджера";
            this.Load += new System.EventHandler(this.FormManager_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button buttonControlPartner;
        private System.Windows.Forms.Button buttonEmployes;
        private System.Windows.Forms.Button buttonSupply;
        private System.Windows.Forms.Button buttonMaterialControl;
        private System.Windows.Forms.Button buttonExit;
        private System.Windows.Forms.Button buttonOrders;
    }
}