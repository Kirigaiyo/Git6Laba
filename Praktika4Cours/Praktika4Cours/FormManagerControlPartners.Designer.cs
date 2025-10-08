namespace Praktika4Cours
{
    partial class FormManagerControlPartners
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
            System.Windows.Forms.Label рейтингLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormManagerControlPartners));
            this.buttonRatingHistory = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.richTextBoxRating = new System.Windows.Forms.RichTextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.numericUpDownRating = new System.Windows.Forms.NumericUpDown();
            this.рейтингLabel1 = new System.Windows.Forms.Label();
            this.buttonRating = new System.Windows.Forms.Button();
            this.chistka_praktikaDataSet = new Praktika4Cours.chistka_praktikaDataSet();
            this.партнерыBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.партнерыTableAdapter = new Praktika4Cours.chistka_praktikaDataSetTableAdapters.ПартнерыTableAdapter();
            this.tableAdapterManager = new Praktika4Cours.chistka_praktikaDataSetTableAdapters.TableAdapterManager();
            this.партнерыBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
            this.bindingNavigatorCountItem = new System.Windows.Forms.ToolStripLabel();
            this.bindingNavigatorMoveFirstItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMovePreviousItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorPositionItem = new System.Windows.Forms.ToolStripTextBox();
            this.bindingNavigatorSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorMoveNextItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveLastItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.партнерыDataGridView = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.buttonAdd = new System.Windows.Forms.Button();
            рейтингLabel = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownRating)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chistka_praktikaDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.партнерыBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.партнерыBindingNavigator)).BeginInit();
            this.партнерыBindingNavigator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.партнерыDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // рейтингLabel
            // 
            рейтингLabel.AutoSize = true;
            рейтингLabel.Location = new System.Drawing.Point(8, 26);
            рейтингLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            рейтингLabel.Name = "рейтингLabel";
            рейтингLabel.Size = new System.Drawing.Size(64, 16);
            рейтингLabel.TabIndex = 30;
            рейтингLabel.Text = "Рейтинг:";
            // 
            // buttonRatingHistory
            // 
            this.buttonRatingHistory.Location = new System.Drawing.Point(816, 339);
            this.buttonRatingHistory.Margin = new System.Windows.Forms.Padding(4);
            this.buttonRatingHistory.Name = "buttonRatingHistory";
            this.buttonRatingHistory.Size = new System.Drawing.Size(235, 64);
            this.buttonRatingHistory.TabIndex = 62;
            this.buttonRatingHistory.Text = "История изменений рейтинга";
            this.buttonRatingHistory.UseVisualStyleBackColor = true;
            this.buttonRatingHistory.Click += new System.EventHandler(this.buttonRatingHistory_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.richTextBoxRating);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.numericUpDownRating);
            this.groupBox1.Controls.Add(рейтингLabel);
            this.groupBox1.Controls.Add(this.рейтингLabel1);
            this.groupBox1.Controls.Add(this.buttonRating);
            this.groupBox1.Location = new System.Drawing.Point(499, 327);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.Size = new System.Drawing.Size(285, 224);
            this.groupBox1.TabIndex = 61;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Управление рейтингом";
            // 
            // richTextBoxRating
            // 
            this.richTextBoxRating.Location = new System.Drawing.Point(9, 95);
            this.richTextBoxRating.Margin = new System.Windows.Forms.Padding(4);
            this.richTextBoxRating.Name = "richTextBoxRating";
            this.richTextBoxRating.Size = new System.Drawing.Size(248, 66);
            this.richTextBoxRating.TabIndex = 34;
            this.richTextBoxRating.Text = "";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(8, 65);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(109, 16);
            this.label3.TabIndex = 33;
            this.label3.Text = "Новый рейтинг:";
            // 
            // numericUpDownRating
            // 
            this.numericUpDownRating.Location = new System.Drawing.Point(132, 63);
            this.numericUpDownRating.Margin = new System.Windows.Forms.Padding(4);
            this.numericUpDownRating.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numericUpDownRating.Name = "numericUpDownRating";
            this.numericUpDownRating.Size = new System.Drawing.Size(127, 22);
            this.numericUpDownRating.TabIndex = 32;
            // 
            // рейтингLabel1
            // 
            this.рейтингLabel1.Location = new System.Drawing.Point(84, 26);
            this.рейтингLabel1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.рейтингLabel1.Name = "рейтингLabel1";
            this.рейтингLabel1.Size = new System.Drawing.Size(133, 28);
            this.рейтингLabel1.TabIndex = 31;
            // 
            // buttonRating
            // 
            this.buttonRating.Location = new System.Drawing.Point(8, 169);
            this.buttonRating.Margin = new System.Windows.Forms.Padding(4);
            this.buttonRating.Name = "buttonRating";
            this.buttonRating.Size = new System.Drawing.Size(251, 31);
            this.buttonRating.TabIndex = 30;
            this.buttonRating.Text = "Изменить рейтинг";
            this.buttonRating.UseVisualStyleBackColor = true;
            this.buttonRating.Click += new System.EventHandler(this.buttonRating_Click);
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
            // партнерыBindingNavigator
            // 
            this.партнерыBindingNavigator.AddNewItem = null;
            this.партнерыBindingNavigator.BindingSource = this.партнерыBindingSource;
            this.партнерыBindingNavigator.CountItem = this.bindingNavigatorCountItem;
            this.партнерыBindingNavigator.DeleteItem = null;
            this.партнерыBindingNavigator.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.партнерыBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.bindingNavigatorMoveFirstItem,
            this.bindingNavigatorMovePreviousItem,
            this.bindingNavigatorSeparator,
            this.bindingNavigatorPositionItem,
            this.bindingNavigatorCountItem,
            this.bindingNavigatorSeparator1,
            this.bindingNavigatorMoveNextItem,
            this.bindingNavigatorMoveLastItem,
            this.bindingNavigatorSeparator2});
            this.партнерыBindingNavigator.Location = new System.Drawing.Point(0, 0);
            this.партнерыBindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.партнерыBindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.партнерыBindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.партнерыBindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.партнерыBindingNavigator.Name = "партнерыBindingNavigator";
            this.партнерыBindingNavigator.PositionItem = this.bindingNavigatorPositionItem;
            this.партнерыBindingNavigator.Size = new System.Drawing.Size(1079, 27);
            this.партнерыBindingNavigator.TabIndex = 63;
            this.партнерыBindingNavigator.Text = "bindingNavigator1";
            // 
            // bindingNavigatorCountItem
            // 
            this.bindingNavigatorCountItem.Name = "bindingNavigatorCountItem";
            this.bindingNavigatorCountItem.Size = new System.Drawing.Size(55, 24);
            this.bindingNavigatorCountItem.Text = "для {0}";
            this.bindingNavigatorCountItem.ToolTipText = "Общее число элементов";
            // 
            // bindingNavigatorMoveFirstItem
            // 
            this.bindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveFirstItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveFirstItem.Image")));
            this.bindingNavigatorMoveFirstItem.Name = "bindingNavigatorMoveFirstItem";
            this.bindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveFirstItem.Size = new System.Drawing.Size(29, 24);
            this.bindingNavigatorMoveFirstItem.Text = "Переместить в начало";
            // 
            // bindingNavigatorMovePreviousItem
            // 
            this.bindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMovePreviousItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMovePreviousItem.Image")));
            this.bindingNavigatorMovePreviousItem.Name = "bindingNavigatorMovePreviousItem";
            this.bindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMovePreviousItem.Size = new System.Drawing.Size(29, 24);
            this.bindingNavigatorMovePreviousItem.Text = "Переместить назад";
            // 
            // bindingNavigatorSeparator
            // 
            this.bindingNavigatorSeparator.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator.Size = new System.Drawing.Size(6, 27);
            // 
            // bindingNavigatorPositionItem
            // 
            this.bindingNavigatorPositionItem.AccessibleName = "Положение";
            this.bindingNavigatorPositionItem.AutoSize = false;
            this.bindingNavigatorPositionItem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.bindingNavigatorPositionItem.Name = "bindingNavigatorPositionItem";
            this.bindingNavigatorPositionItem.Size = new System.Drawing.Size(50, 27);
            this.bindingNavigatorPositionItem.Text = "0";
            this.bindingNavigatorPositionItem.ToolTipText = "Текущее положение";
            // 
            // bindingNavigatorSeparator1
            // 
            this.bindingNavigatorSeparator1.Name = "bindingNavigatorSeparator1";
            this.bindingNavigatorSeparator1.Size = new System.Drawing.Size(6, 27);
            // 
            // bindingNavigatorMoveNextItem
            // 
            this.bindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveNextItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveNextItem.Image")));
            this.bindingNavigatorMoveNextItem.Name = "bindingNavigatorMoveNextItem";
            this.bindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveNextItem.Size = new System.Drawing.Size(29, 24);
            this.bindingNavigatorMoveNextItem.Text = "Переместить вперед";
            // 
            // bindingNavigatorMoveLastItem
            // 
            this.bindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveLastItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveLastItem.Image")));
            this.bindingNavigatorMoveLastItem.Name = "bindingNavigatorMoveLastItem";
            this.bindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveLastItem.Size = new System.Drawing.Size(29, 24);
            this.bindingNavigatorMoveLastItem.Text = "Переместить в конец";
            // 
            // bindingNavigatorSeparator2
            // 
            this.bindingNavigatorSeparator2.Name = "bindingNavigatorSeparator2";
            this.bindingNavigatorSeparator2.Size = new System.Drawing.Size(6, 27);
            // 
            // партнерыDataGridView
            // 
            this.партнерыDataGridView.AutoGenerateColumns = false;
            this.партнерыDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.партнерыDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn6,
            this.dataGridViewTextBoxColumn7,
            this.dataGridViewTextBoxColumn8,
            this.dataGridViewTextBoxColumn9,
            this.dataGridViewTextBoxColumn10,
            this.dataGridViewTextBoxColumn11});
            this.партнерыDataGridView.DataSource = this.партнерыBindingSource;
            this.партнерыDataGridView.Location = new System.Drawing.Point(0, 30);
            this.партнерыDataGridView.Name = "партнерыDataGridView";
            this.партнерыDataGridView.RowHeadersWidth = 51;
            this.партнерыDataGridView.RowTemplate.Height = 24;
            this.партнерыDataGridView.Size = new System.Drawing.Size(1079, 290);
            this.партнерыDataGridView.TabIndex = 63;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "ID_Партнера";
            this.dataGridViewTextBoxColumn1.HeaderText = "ID_Партнера";
            this.dataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.Width = 125;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "Тип";
            this.dataGridViewTextBoxColumn2.HeaderText = "Тип";
            this.dataGridViewTextBoxColumn2.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.Width = 125;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "Наименование";
            this.dataGridViewTextBoxColumn3.HeaderText = "Наименование";
            this.dataGridViewTextBoxColumn3.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.Width = 125;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "Юридический_адрес";
            this.dataGridViewTextBoxColumn4.HeaderText = "Юридический_адрес";
            this.dataGridViewTextBoxColumn4.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.Width = 125;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.DataPropertyName = "ИНН";
            this.dataGridViewTextBoxColumn5.HeaderText = "ИНН";
            this.dataGridViewTextBoxColumn5.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.Width = 125;
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.DataPropertyName = "ФИО_руководителя";
            this.dataGridViewTextBoxColumn6.HeaderText = "ФИО_руководителя";
            this.dataGridViewTextBoxColumn6.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            this.dataGridViewTextBoxColumn6.Width = 125;
            // 
            // dataGridViewTextBoxColumn7
            // 
            this.dataGridViewTextBoxColumn7.DataPropertyName = "Телефон";
            this.dataGridViewTextBoxColumn7.HeaderText = "Телефон";
            this.dataGridViewTextBoxColumn7.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            this.dataGridViewTextBoxColumn7.Width = 125;
            // 
            // dataGridViewTextBoxColumn8
            // 
            this.dataGridViewTextBoxColumn8.DataPropertyName = "Email";
            this.dataGridViewTextBoxColumn8.HeaderText = "Email";
            this.dataGridViewTextBoxColumn8.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            this.dataGridViewTextBoxColumn8.Width = 125;
            // 
            // dataGridViewTextBoxColumn9
            // 
            this.dataGridViewTextBoxColumn9.DataPropertyName = "Логотип";
            this.dataGridViewTextBoxColumn9.HeaderText = "Логотип";
            this.dataGridViewTextBoxColumn9.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            this.dataGridViewTextBoxColumn9.Width = 125;
            // 
            // dataGridViewTextBoxColumn10
            // 
            this.dataGridViewTextBoxColumn10.DataPropertyName = "Рейтинг";
            this.dataGridViewTextBoxColumn10.HeaderText = "Рейтинг";
            this.dataGridViewTextBoxColumn10.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
            this.dataGridViewTextBoxColumn10.Width = 125;
            // 
            // dataGridViewTextBoxColumn11
            // 
            this.dataGridViewTextBoxColumn11.DataPropertyName = "Адреса_пунктов";
            this.dataGridViewTextBoxColumn11.HeaderText = "Адреса_пунктов";
            this.dataGridViewTextBoxColumn11.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn11.Name = "dataGridViewTextBoxColumn11";
            this.dataGridViewTextBoxColumn11.Width = 125;
            // 
            // buttonAdd
            // 
            this.buttonAdd.Location = new System.Drawing.Point(12, 339);
            this.buttonAdd.Name = "buttonAdd";
            this.buttonAdd.Size = new System.Drawing.Size(228, 80);
            this.buttonAdd.TabIndex = 64;
            this.buttonAdd.Text = "Добавить партнёра";
            this.buttonAdd.UseVisualStyleBackColor = true;
            this.buttonAdd.Click += new System.EventHandler(this.buttonAdd_Click);
            // 
            // FormManagerControlPartners
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1079, 571);
            this.Controls.Add(this.buttonAdd);
            this.Controls.Add(this.партнерыDataGridView);
            this.Controls.Add(this.партнерыBindingNavigator);
            this.Controls.Add(this.buttonRatingHistory);
            this.Controls.Add(this.groupBox1);
            this.Name = "FormManagerControlPartners";
            this.Text = "FormManagerControlPartners";
            this.Load += new System.EventHandler(this.FormManagerControlPartners_Load_1);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownRating)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chistka_praktikaDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.партнерыBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.партнерыBindingNavigator)).EndInit();
            this.партнерыBindingNavigator.ResumeLayout(false);
            this.партнерыBindingNavigator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.партнерыDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonRatingHistory;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RichTextBox richTextBoxRating;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown numericUpDownRating;
        private System.Windows.Forms.Label рейтингLabel1;
        private System.Windows.Forms.Button buttonRating;
        private chistka_praktikaDataSet chistka_praktikaDataSet;
        private System.Windows.Forms.BindingSource партнерыBindingSource;
        private chistka_praktikaDataSetTableAdapters.ПартнерыTableAdapter партнерыTableAdapter;
        private chistka_praktikaDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.BindingNavigator партнерыBindingNavigator;
        private System.Windows.Forms.ToolStripLabel bindingNavigatorCountItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveFirstItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMovePreviousItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator;
        private System.Windows.Forms.ToolStripTextBox bindingNavigatorPositionItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator1;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveNextItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveLastItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator2;
        private System.Windows.Forms.DataGridView партнерыDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn11;
        private System.Windows.Forms.Button buttonAdd;
    }
}