namespace Praktika4Cours
{
    partial class FormManagerControlMaterial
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormManagerControlMaterial));
            this.buttonMaterial = new System.Windows.Forms.Button();
            this.buttonMaterialHistory = new System.Windows.Forms.Button();
            this.buttonSklad = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // buttonMaterial
            // 
            this.buttonMaterial.Location = new System.Drawing.Point(16, 15);
            this.buttonMaterial.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.buttonMaterial.Name = "buttonMaterial";
            this.buttonMaterial.Size = new System.Drawing.Size(199, 55);
            this.buttonMaterial.TabIndex = 0;
            this.buttonMaterial.Text = "Панель управления материалами";
            this.buttonMaterial.UseVisualStyleBackColor = true;
            this.buttonMaterial.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // buttonMaterialHistory
            // 
            this.buttonMaterialHistory.Location = new System.Drawing.Point(16, 78);
            this.buttonMaterialHistory.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.buttonMaterialHistory.Name = "buttonMaterialHistory";
            this.buttonMaterialHistory.Size = new System.Drawing.Size(199, 58);
            this.buttonMaterialHistory.TabIndex = 1;
            this.buttonMaterialHistory.Text = "История материалов";
            this.buttonMaterialHistory.UseVisualStyleBackColor = true;
            this.buttonMaterialHistory.Click += new System.EventHandler(this.buttonMaterialHistory_Click);
            // 
            // buttonSklad
            // 
            this.buttonSklad.Location = new System.Drawing.Point(16, 143);
            this.buttonSklad.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.buttonSklad.Name = "buttonSklad";
            this.buttonSklad.Size = new System.Drawing.Size(199, 60);
            this.buttonSklad.TabIndex = 2;
            this.buttonSklad.Text = "Складские операции";
            this.buttonSklad.UseVisualStyleBackColor = true;
            this.buttonSklad.Click += new System.EventHandler(this.buttonSklad_Click);
            // 
            // FormManagerControlMaterial
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1081, 446);
            this.Controls.Add(this.buttonSklad);
            this.Controls.Add(this.buttonMaterialHistory);
            this.Controls.Add(this.buttonMaterial);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "FormManagerControlMaterial";
            this.Text = "Панель управления материалами";
            this.Load += new System.EventHandler(this.FormManagerControlMaterial_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button buttonMaterial;
        private System.Windows.Forms.Button buttonMaterialHistory;
        private System.Windows.Forms.Button buttonSklad;
    }
}