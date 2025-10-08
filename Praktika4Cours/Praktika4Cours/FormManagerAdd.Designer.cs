namespace Praktika4Cours
{
    partial class FormManagerAdd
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.Label типLabel;
            System.Windows.Forms.Label наименованиеLabel;
            System.Windows.Forms.Label юридический_адресLabel;
            System.Windows.Forms.Label иННLabel;
            System.Windows.Forms.Label фИО_руководителяLabel;
            System.Windows.Forms.Label телефонLabel;
            System.Windows.Forms.Label emailLabel;
            System.Windows.Forms.Label логотипLabel;
            System.Windows.Forms.Label рейтингLabel;
            System.Windows.Forms.Label адреса_пунктовLabel;
            System.Windows.Forms.Label label1;
            System.Windows.Forms.Label label2;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormManagerAdd));
            this.типTextBox = new System.Windows.Forms.TextBox();
            this.наименованиеTextBox = new System.Windows.Forms.TextBox();
            this.юридический_адресTextBox = new System.Windows.Forms.TextBox();
            this.иННTextBox = new System.Windows.Forms.TextBox();
            this.фИО_руководителяTextBox = new System.Windows.Forms.TextBox();
            this.телефонTextBox = new System.Windows.Forms.TextBox();
            this.emailTextBox = new System.Windows.Forms.TextBox();
            this.логотипTextBox = new System.Windows.Forms.TextBox();
            this.рейтингTextBox = new System.Windows.Forms.TextBox();
            this.адреса_пунктовTextBox = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.chistka_praktikaDataSet = new Praktika4Cours.chistka_praktikaDataSet();
            this.партнерыBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.партнерыTableAdapter = new Praktika4Cours.chistka_praktikaDataSetTableAdapters.ПартнерыTableAdapter();
            this.tableAdapterManager = new Praktika4Cours.chistka_praktikaDataSetTableAdapters.TableAdapterManager();
            типLabel = new System.Windows.Forms.Label();
            наименованиеLabel = new System.Windows.Forms.Label();
            юридический_адресLabel = new System.Windows.Forms.Label();
            иННLabel = new System.Windows.Forms.Label();
            фИО_руководителяLabel = new System.Windows.Forms.Label();
            телефонLabel = new System.Windows.Forms.Label();
            emailLabel = new System.Windows.Forms.Label();
            логотипLabel = new System.Windows.Forms.Label();
            рейтингLabel = new System.Windows.Forms.Label();
            адреса_пунктовLabel = new System.Windows.Forms.Label();
            label1 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.chistka_praktikaDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.партнерыBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // типLabel
            // 
            типLabel.AutoSize = true;
            типLabel.Location = new System.Drawing.Point(12, 37);
            типLabel.Name = "типLabel";
            типLabel.Size = new System.Drawing.Size(35, 16);
            типLabel.TabIndex = 3;
            типLabel.Text = "Тип:";
            // 
            // наименованиеLabel
            // 
            наименованиеLabel.AutoSize = true;
            наименованиеLabel.Location = new System.Drawing.Point(12, 65);
            наименованиеLabel.Name = "наименованиеLabel";
            наименованиеLabel.Size = new System.Drawing.Size(109, 16);
            наименованиеLabel.TabIndex = 5;
            наименованиеLabel.Text = "Наименование:";
            // 
            // юридический_адресLabel
            // 
            юридический_адресLabel.AutoSize = true;
            юридический_адресLabel.Location = new System.Drawing.Point(12, 93);
            юридический_адресLabel.Name = "юридический_адресLabel";
            юридический_адресLabel.Size = new System.Drawing.Size(141, 16);
            юридический_адресLabel.TabIndex = 7;
            юридический_адресLabel.Text = "Юридический адрес:";
            // 
            // иННLabel
            // 
            иННLabel.AutoSize = true;
            иННLabel.Location = new System.Drawing.Point(12, 121);
            иННLabel.Name = "иННLabel";
            иННLabel.Size = new System.Drawing.Size(40, 16);
            иННLabel.TabIndex = 9;
            иННLabel.Text = "ИНН:";
            // 
            // фИО_руководителяLabel
            // 
            фИО_руководителяLabel.AutoSize = true;
            фИО_руководителяLabel.Location = new System.Drawing.Point(12, 149);
            фИО_руководителяLabel.Name = "фИО_руководителяLabel";
            фИО_руководителяLabel.Size = new System.Drawing.Size(137, 16);
            фИО_руководителяLabel.TabIndex = 11;
            фИО_руководителяLabel.Text = "ФИО руководителя:";
            // 
            // телефонLabel
            // 
            телефонLabel.AutoSize = true;
            телефонLabel.Location = new System.Drawing.Point(12, 177);
            телефонLabel.Name = "телефонLabel";
            телефонLabel.Size = new System.Drawing.Size(70, 16);
            телефонLabel.TabIndex = 13;
            телефонLabel.Text = "Телефон:";
            // 
            // emailLabel
            // 
            emailLabel.AutoSize = true;
            emailLabel.Location = new System.Drawing.Point(12, 205);
            emailLabel.Name = "emailLabel";
            emailLabel.Size = new System.Drawing.Size(44, 16);
            emailLabel.TabIndex = 15;
            emailLabel.Text = "Email:";
            // 
            // логотипLabel
            // 
            логотипLabel.AutoSize = true;
            логотипLabel.Location = new System.Drawing.Point(12, 233);
            логотипLabel.Name = "логотипLabel";
            логотипLabel.Size = new System.Drawing.Size(64, 16);
            логотипLabel.TabIndex = 17;
            логотипLabel.Text = "Логотип:";
            // 
            // рейтингLabel
            // 
            рейтингLabel.AutoSize = true;
            рейтингLabel.Location = new System.Drawing.Point(12, 261);
            рейтингLabel.Name = "рейтингLabel";
            рейтингLabel.Size = new System.Drawing.Size(64, 16);
            рейтингLabel.TabIndex = 19;
            рейтингLabel.Text = "Рейтинг:";
            // 
            // адреса_пунктовLabel
            // 
            адреса_пунктовLabel.AutoSize = true;
            адреса_пунктовLabel.Location = new System.Drawing.Point(12, 289);
            адреса_пунктовLabel.Name = "адреса_пунктовLabel";
            адреса_пунктовLabel.Size = new System.Drawing.Size(115, 16);
            адреса_пунктовLabel.TabIndex = 21;
            адреса_пунктовLabel.Text = "Адреса пунктов:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(280, 43);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(59, 16);
            label1.TabIndex = 25;
            label1.Text = "Пароль:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(280, 12);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(49, 16);
            label2.TabIndex = 27;
            label2.Text = "Логин:";
            // 
            // типTextBox
            // 
            this.типTextBox.Location = new System.Drawing.Point(159, 34);
            this.типTextBox.Name = "типTextBox";
            this.типTextBox.Size = new System.Drawing.Size(100, 22);
            this.типTextBox.TabIndex = 4;
            // 
            // наименованиеTextBox
            // 
            this.наименованиеTextBox.Location = new System.Drawing.Point(159, 62);
            this.наименованиеTextBox.Name = "наименованиеTextBox";
            this.наименованиеTextBox.Size = new System.Drawing.Size(100, 22);
            this.наименованиеTextBox.TabIndex = 6;
            // 
            // юридический_адресTextBox
            // 
            this.юридический_адресTextBox.Location = new System.Drawing.Point(159, 90);
            this.юридический_адресTextBox.Name = "юридический_адресTextBox";
            this.юридический_адресTextBox.Size = new System.Drawing.Size(100, 22);
            this.юридический_адресTextBox.TabIndex = 8;
            // 
            // иННTextBox
            // 
            this.иННTextBox.Location = new System.Drawing.Point(159, 118);
            this.иННTextBox.Name = "иННTextBox";
            this.иННTextBox.Size = new System.Drawing.Size(100, 22);
            this.иННTextBox.TabIndex = 10;
            // 
            // фИО_руководителяTextBox
            // 
            this.фИО_руководителяTextBox.Location = new System.Drawing.Point(159, 146);
            this.фИО_руководителяTextBox.Name = "фИО_руководителяTextBox";
            this.фИО_руководителяTextBox.Size = new System.Drawing.Size(100, 22);
            this.фИО_руководителяTextBox.TabIndex = 12;
            // 
            // телефонTextBox
            // 
            this.телефонTextBox.Location = new System.Drawing.Point(159, 174);
            this.телефонTextBox.Name = "телефонTextBox";
            this.телефонTextBox.Size = new System.Drawing.Size(100, 22);
            this.телефонTextBox.TabIndex = 14;
            // 
            // emailTextBox
            // 
            this.emailTextBox.Location = new System.Drawing.Point(159, 202);
            this.emailTextBox.Name = "emailTextBox";
            this.emailTextBox.Size = new System.Drawing.Size(100, 22);
            this.emailTextBox.TabIndex = 16;
            // 
            // логотипTextBox
            // 
            this.логотипTextBox.Location = new System.Drawing.Point(159, 230);
            this.логотипTextBox.Name = "логотипTextBox";
            this.логотипTextBox.Size = new System.Drawing.Size(100, 22);
            this.логотипTextBox.TabIndex = 18;
            // 
            // рейтингTextBox
            // 
            this.рейтингTextBox.Location = new System.Drawing.Point(159, 258);
            this.рейтингTextBox.Name = "рейтингTextBox";
            this.рейтингTextBox.Size = new System.Drawing.Size(100, 22);
            this.рейтингTextBox.TabIndex = 20;
            // 
            // адреса_пунктовTextBox
            // 
            this.адреса_пунктовTextBox.Location = new System.Drawing.Point(159, 286);
            this.адреса_пунктовTextBox.Name = "адреса_пунктовTextBox";
            this.адреса_пунктовTextBox.Size = new System.Drawing.Size(100, 22);
            this.адреса_пунктовTextBox.TabIndex = 22;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(15, 337);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(244, 63);
            this.button1.TabIndex = 23;
            this.button1.Text = "Добавить";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(345, 40);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 22);
            this.textBox1.TabIndex = 24;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(336, 6);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(100, 22);
            this.textBox2.TabIndex = 26;
            // 
            // chistka_praktikaDataSet
            // 
            this.chistka_praktikaDataSet.DataSetName = "chistka_praktikaDataSet";
            this.chistka_praktikaDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // партнерыBindingSource
            // 
            this.партнерыBindingSource.DataMember = "Партнеры";
            this.партнерыBindingSource.DataSource = this.chistka_praktikaDataSet;
            // 
            // партнерыTableAdapter
            // 
            this.партнерыTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.UpdateOrder = Praktika4Cours.chistka_praktikaDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.Данные_перемещенийTableAdapter = null;
            this.tableAdapterManager.ЗаказыTableAdapter = null;
            this.tableAdapterManager.История_изменений_количестваTableAdapter = null;
            this.tableAdapterManager.История_изменений_рейтингаTableAdapter = null;
            this.tableAdapterManager.История_оказанных_услугTableAdapter = null;
            this.tableAdapterManager.История_поставок_материаловTableAdapter = null;
            this.tableAdapterManager.Карты_доступаTableAdapter = null;
            this.tableAdapterManager.МатериалыTableAdapter = null;
            this.tableAdapterManager.МенеджерыTableAdapter = null;
            this.tableAdapterManager.Необходимые_материалыTableAdapter = null;
            this.tableAdapterManager.ПартнерыTableAdapter = this.партнерыTableAdapter;
            this.tableAdapterManager.ПользователиTableAdapter = null;
            this.tableAdapterManager.ПоставщикиTableAdapter = null;
            this.tableAdapterManager.Производственный_персоналTableAdapter = null;
            this.tableAdapterManager.Складские_операцииTableAdapter = null;
            this.tableAdapterManager.СотрудникиTableAdapter = null;
            this.tableAdapterManager.Список_услуг_заказаTableAdapter = null;
            this.tableAdapterManager.Технолог_производстваTableAdapter = null;
            this.tableAdapterManager.УслугиTableAdapter = null;
            // 
            // FormManagerAdd
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(533, 417);
            this.Controls.Add(label2);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(label1);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.button1);
            this.Controls.Add(типLabel);
            this.Controls.Add(this.типTextBox);
            this.Controls.Add(наименованиеLabel);
            this.Controls.Add(this.наименованиеTextBox);
            this.Controls.Add(юридический_адресLabel);
            this.Controls.Add(this.юридический_адресTextBox);
            this.Controls.Add(иННLabel);
            this.Controls.Add(this.иННTextBox);
            this.Controls.Add(фИО_руководителяLabel);
            this.Controls.Add(this.фИО_руководителяTextBox);
            this.Controls.Add(телефонLabel);
            this.Controls.Add(this.телефонTextBox);
            this.Controls.Add(emailLabel);
            this.Controls.Add(this.emailTextBox);
            this.Controls.Add(логотипLabel);
            this.Controls.Add(this.логотипTextBox);
            this.Controls.Add(рейтингLabel);
            this.Controls.Add(this.рейтингTextBox);
            this.Controls.Add(адреса_пунктовLabel);
            this.Controls.Add(this.адреса_пунктовTextBox);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FormManagerAdd";
            this.Text = "FormManagerAdd";
            this.Load += new System.EventHandler(this.FormManagerAdd_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chistka_praktikaDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.партнерыBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox типTextBox;
        private System.Windows.Forms.TextBox наименованиеTextBox;
        private System.Windows.Forms.TextBox юридический_адресTextBox;
        private System.Windows.Forms.TextBox иННTextBox;
        private System.Windows.Forms.TextBox фИО_руководителяTextBox;
        private System.Windows.Forms.TextBox телефонTextBox;
        private System.Windows.Forms.TextBox emailTextBox;
        private System.Windows.Forms.TextBox логотипTextBox;
        private System.Windows.Forms.TextBox рейтингTextBox;
        private System.Windows.Forms.TextBox адреса_пунктовTextBox;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private chistka_praktikaDataSet chistka_praktikaDataSet;
        private System.Windows.Forms.BindingSource партнерыBindingSource;
        private chistka_praktikaDataSetTableAdapters.ПартнерыTableAdapter партнерыTableAdapter;
        private chistka_praktikaDataSetTableAdapters.TableAdapterManager tableAdapterManager;
    }
}