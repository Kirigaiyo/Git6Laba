namespace Praktika4Cours
{
    partial class FormMaterialHistory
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMaterialHistory));
            this.chistka_praktikaDataSet = new Praktika4Cours.chistka_praktikaDataSet();
            this.история_изменений_количестваBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.история_изменений_количестваTableAdapter = new Praktika4Cours.chistka_praktikaDataSetTableAdapters.История_изменений_количестваTableAdapter();
            this.tableAdapterManager = new Praktika4Cours.chistka_praktikaDataSetTableAdapters.TableAdapterManager();
            this.история_изменений_количестваBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
            this.bindingNavigatorAddNewItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorCountItem = new System.Windows.Forms.ToolStripLabel();
            this.bindingNavigatorDeleteItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveFirstItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMovePreviousItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorPositionItem = new System.Windows.Forms.ToolStripTextBox();
            this.bindingNavigatorSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorMoveNextItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveLastItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.история_изменений_количестваBindingNavigatorSaveItem = new System.Windows.Forms.ToolStripButton();
            this.история_изменений_количестваDataGridView = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.chistka_praktikaDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.история_изменений_количестваBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.история_изменений_количестваBindingNavigator)).BeginInit();
            this.история_изменений_количестваBindingNavigator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.история_изменений_количестваDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // chistka_praktikaDataSet
            // 
            this.chistka_praktikaDataSet.DataSetName = "chistka_praktikaDataSet";
            this.chistka_praktikaDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // история_изменений_количестваBindingSource
            // 
            this.история_изменений_количестваBindingSource.DataMember = "История_изменений_количества";
            this.история_изменений_количестваBindingSource.DataSource = this.chistka_praktikaDataSet;
            // 
            // история_изменений_количестваTableAdapter
            // 
            this.история_изменений_количестваTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.UpdateOrder = Praktika4Cours.chistka_praktikaDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.Данные_перемещенийTableAdapter = null;
            this.tableAdapterManager.ЗаказыTableAdapter = null;
            this.tableAdapterManager.История_изменений_количестваTableAdapter = this.история_изменений_количестваTableAdapter;
            this.tableAdapterManager.История_изменений_рейтингаTableAdapter = null;
            this.tableAdapterManager.История_оказанных_услугTableAdapter = null;
            this.tableAdapterManager.История_поставок_материаловTableAdapter = null;
            this.tableAdapterManager.Карты_доступаTableAdapter = null;
            this.tableAdapterManager.МатериалыTableAdapter = null;
            this.tableAdapterManager.МенеджерыTableAdapter = null;
            this.tableAdapterManager.Необходимые_материалыTableAdapter = null;
            this.tableAdapterManager.ПартнерыTableAdapter = null;
            this.tableAdapterManager.ПользователиTableAdapter = null;
            this.tableAdapterManager.ПоставщикиTableAdapter = null;
            this.tableAdapterManager.Производственный_персоналTableAdapter = null;
            this.tableAdapterManager.Складские_операцииTableAdapter = null;
            this.tableAdapterManager.СотрудникиTableAdapter = null;
            this.tableAdapterManager.Список_услуг_заказаTableAdapter = null;
            this.tableAdapterManager.Технолог_производстваTableAdapter = null;
            this.tableAdapterManager.УслугиTableAdapter = null;
            // 
            // история_изменений_количестваBindingNavigator
            // 
            this.история_изменений_количестваBindingNavigator.AddNewItem = this.bindingNavigatorAddNewItem;
            this.история_изменений_количестваBindingNavigator.BindingSource = this.история_изменений_количестваBindingSource;
            this.история_изменений_количестваBindingNavigator.CountItem = this.bindingNavigatorCountItem;
            this.история_изменений_количестваBindingNavigator.DeleteItem = this.bindingNavigatorDeleteItem;
            this.история_изменений_количестваBindingNavigator.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.история_изменений_количестваBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.bindingNavigatorMoveFirstItem,
            this.bindingNavigatorMovePreviousItem,
            this.bindingNavigatorSeparator,
            this.bindingNavigatorPositionItem,
            this.bindingNavigatorCountItem,
            this.bindingNavigatorSeparator1,
            this.bindingNavigatorMoveNextItem,
            this.bindingNavigatorMoveLastItem,
            this.bindingNavigatorSeparator2,
            this.bindingNavigatorAddNewItem,
            this.bindingNavigatorDeleteItem,
            this.история_изменений_количестваBindingNavigatorSaveItem});
            this.история_изменений_количестваBindingNavigator.Location = new System.Drawing.Point(0, 0);
            this.история_изменений_количестваBindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.история_изменений_количестваBindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.история_изменений_количестваBindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.история_изменений_количестваBindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.история_изменений_количестваBindingNavigator.Name = "история_изменений_количестваBindingNavigator";
            this.история_изменений_количестваBindingNavigator.PositionItem = this.bindingNavigatorPositionItem;
            this.история_изменений_количестваBindingNavigator.Size = new System.Drawing.Size(1067, 31);
            this.история_изменений_количестваBindingNavigator.TabIndex = 0;
            this.история_изменений_количестваBindingNavigator.Text = "bindingNavigator1";
            // 
            // bindingNavigatorAddNewItem
            // 
            this.bindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorAddNewItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorAddNewItem.Image")));
            this.bindingNavigatorAddNewItem.Name = "bindingNavigatorAddNewItem";
            this.bindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorAddNewItem.Size = new System.Drawing.Size(29, 28);
            this.bindingNavigatorAddNewItem.Text = "Добавить";
            // 
            // bindingNavigatorCountItem
            // 
            this.bindingNavigatorCountItem.Name = "bindingNavigatorCountItem";
            this.bindingNavigatorCountItem.Size = new System.Drawing.Size(55, 24);
            this.bindingNavigatorCountItem.Text = "для {0}";
            this.bindingNavigatorCountItem.ToolTipText = "Общее число элементов";
            // 
            // bindingNavigatorDeleteItem
            // 
            this.bindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorDeleteItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorDeleteItem.Image")));
            this.bindingNavigatorDeleteItem.Name = "bindingNavigatorDeleteItem";
            this.bindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorDeleteItem.Size = new System.Drawing.Size(29, 24);
            this.bindingNavigatorDeleteItem.Text = "Удалить";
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
            this.bindingNavigatorPositionItem.Size = new System.Drawing.Size(65, 27);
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
            // история_изменений_количестваBindingNavigatorSaveItem
            // 
            this.история_изменений_количестваBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.история_изменений_количестваBindingNavigatorSaveItem.Image = ((System.Drawing.Image)(resources.GetObject("история_изменений_количестваBindingNavigatorSaveItem.Image")));
            this.история_изменений_количестваBindingNavigatorSaveItem.Name = "история_изменений_количестваBindingNavigatorSaveItem";
            this.история_изменений_количестваBindingNavigatorSaveItem.Size = new System.Drawing.Size(29, 24);
            this.история_изменений_количестваBindingNavigatorSaveItem.Text = "Сохранить данные";
            this.история_изменений_количестваBindingNavigatorSaveItem.Click += new System.EventHandler(this.история_изменений_количестваBindingNavigatorSaveItem_Click);
            // 
            // история_изменений_количестваDataGridView
            // 
            this.история_изменений_количестваDataGridView.AutoGenerateColumns = false;
            this.история_изменений_количестваDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.история_изменений_количестваDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn6});
            this.история_изменений_количестваDataGridView.DataSource = this.история_изменений_количестваBindingSource;
            this.история_изменений_количестваDataGridView.Location = new System.Drawing.Point(16, 34);
            this.история_изменений_количестваDataGridView.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.история_изменений_количестваDataGridView.Name = "история_изменений_количестваDataGridView";
            this.история_изменений_количестваDataGridView.RowHeadersWidth = 51;
            this.история_изменений_количестваDataGridView.Size = new System.Drawing.Size(1035, 271);
            this.история_изменений_количестваDataGridView.TabIndex = 1;
            this.история_изменений_количестваDataGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.история_изменений_количестваDataGridView_CellContentClick);
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "ID_Записи";
            this.dataGridViewTextBoxColumn1.HeaderText = "ID_Записи";
            this.dataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.Width = 125;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "ID_Материала";
            this.dataGridViewTextBoxColumn2.HeaderText = "ID_Материала";
            this.dataGridViewTextBoxColumn2.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.Width = 125;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "Дата_изменения";
            this.dataGridViewTextBoxColumn3.HeaderText = "Дата_изменения";
            this.dataGridViewTextBoxColumn3.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.Width = 125;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "Старое_количество";
            this.dataGridViewTextBoxColumn4.HeaderText = "Старое_количество";
            this.dataGridViewTextBoxColumn4.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.Width = 125;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.DataPropertyName = "Новое_количество";
            this.dataGridViewTextBoxColumn5.HeaderText = "Новое_количество";
            this.dataGridViewTextBoxColumn5.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.Width = 125;
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.DataPropertyName = "Причина_изменения";
            this.dataGridViewTextBoxColumn6.HeaderText = "Причина_изменения";
            this.dataGridViewTextBoxColumn6.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            this.dataGridViewTextBoxColumn6.Width = 125;
            // 
            // FormMaterialHistory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1067, 554);
            this.Controls.Add(this.история_изменений_количестваDataGridView);
            this.Controls.Add(this.история_изменений_количестваBindingNavigator);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "FormMaterialHistory";
            this.Text = "Панель управления историей материалов";
            this.Load += new System.EventHandler(this.FormMaterialHistory_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chistka_praktikaDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.история_изменений_количестваBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.история_изменений_количестваBindingNavigator)).EndInit();
            this.история_изменений_количестваBindingNavigator.ResumeLayout(false);
            this.история_изменений_количестваBindingNavigator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.история_изменений_количестваDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private chistka_praktikaDataSet chistka_praktikaDataSet;
        private System.Windows.Forms.BindingSource история_изменений_количестваBindingSource;
        private chistka_praktikaDataSetTableAdapters.История_изменений_количестваTableAdapter история_изменений_количестваTableAdapter;
        private chistka_praktikaDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.BindingNavigator история_изменений_количестваBindingNavigator;
        private System.Windows.Forms.ToolStripButton bindingNavigatorAddNewItem;
        private System.Windows.Forms.ToolStripLabel bindingNavigatorCountItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorDeleteItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveFirstItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMovePreviousItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator;
        private System.Windows.Forms.ToolStripTextBox bindingNavigatorPositionItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator1;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveNextItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveLastItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator2;
        private System.Windows.Forms.ToolStripButton история_изменений_количестваBindingNavigatorSaveItem;
        private System.Windows.Forms.DataGridView история_изменений_количестваDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
    }
}