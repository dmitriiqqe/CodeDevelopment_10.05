
namespace ProgramInterface
{
    partial class MainForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnClearSearch = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.buttonOpenMoveForm = new System.Windows.Forms.Button();
            this.buttonOpenAddForm = new System.Windows.Forms.Button();
            this.dgvInventory = new System.Windows.Forms.DataGridView();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.panelMovementsFilter = new System.Windows.Forms.Panel();
            this.btnResetHistory = new System.Windows.Forms.Button();
            this.btnFilterHistory = new System.Windows.Forms.Button();
            this.txtHistorySearch = new System.Windows.Forms.TextBox();
            this.lblHistorySearch = new System.Windows.Forms.Label();
            this.dgvMovements = new System.Windows.Forms.DataGridView();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.справочникиToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.категорииToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.номенклатураItemsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.сотрудникиToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.отделыToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.отчетыToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.остаткиНаСкладеToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.историяПоСотрудникуToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventory)).BeginInit();
            this.tabPage2.SuspendLayout();
            this.panelMovementsFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMovements)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(0, 27);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(985, 561);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.panel1);
            this.tabPage1.Controls.Add(this.buttonOpenMoveForm);
            this.tabPage1.Controls.Add(this.buttonOpenAddForm);
            this.tabPage1.Controls.Add(this.dgvInventory);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(977, 535);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Склад";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnClearSearch);
            this.panel1.Controls.Add(this.btnSearch);
            this.panel1.Controls.Add(this.txtSearch);
            this.panel1.Controls.Add(this.lblSearch);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(971, 35);
            this.panel1.TabIndex = 2;
            // 
            // btnClearSearch
            // 
            this.btnClearSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnClearSearch.Location = new System.Drawing.Point(589, 6);
            this.btnClearSearch.Name = "btnClearSearch";
            this.btnClearSearch.Size = new System.Drawing.Size(308, 23);
            this.btnClearSearch.TabIndex = 2;
            this.btnClearSearch.Text = "Сброс (чтобы вернуть весь список)";
            this.btnClearSearch.UseVisualStyleBackColor = true;
            this.btnClearSearch.Click += new System.EventHandler(this.btnClearSearch_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnSearch.Location = new System.Drawing.Point(497, 6);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(75, 23);
            this.btnSearch.TabIndex = 2;
            this.btnSearch.Text = "Найти";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtSearch.Location = new System.Drawing.Point(185, 5);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(271, 22);
            this.txtSearch.TabIndex = 1;
            this.txtSearch.Text = "Сюда пользователь будет вводить цифры";
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblSearch.Location = new System.Drawing.Point(5, 6);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(174, 20);
            this.lblSearch.TabIndex = 0;
            this.lblSearch.Text = "Поиск по инв. номеру:";
            // 
            // buttonOpenMoveForm
            // 
            this.buttonOpenMoveForm.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.buttonOpenMoveForm.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonOpenMoveForm.Location = new System.Drawing.Point(500, 453);
            this.buttonOpenMoveForm.Name = "buttonOpenMoveForm";
            this.buttonOpenMoveForm.Size = new System.Drawing.Size(155, 49);
            this.buttonOpenMoveForm.TabIndex = 1;
            this.buttonOpenMoveForm.Text = "Оформить перемещение";
            this.buttonOpenMoveForm.UseVisualStyleBackColor = true;
            this.buttonOpenMoveForm.Click += new System.EventHandler(this.buttonOpenMoveForm_Click);
            // 
            // buttonOpenAddForm
            // 
            this.buttonOpenAddForm.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.buttonOpenAddForm.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonOpenAddForm.Location = new System.Drawing.Point(250, 453);
            this.buttonOpenAddForm.Name = "buttonOpenAddForm";
            this.buttonOpenAddForm.Size = new System.Drawing.Size(155, 49);
            this.buttonOpenAddForm.TabIndex = 1;
            this.buttonOpenAddForm.Text = "Принять на склад";
            this.buttonOpenAddForm.UseVisualStyleBackColor = true;
            this.buttonOpenAddForm.Click += new System.EventHandler(this.buttonOpenAddForm_Click);
            // 
            // dgvInventory
            // 
            this.dgvInventory.AllowUserToAddRows = false;
            this.dgvInventory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvInventory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInventory.Location = new System.Drawing.Point(0, 44);
            this.dgvInventory.Name = "dgvInventory";
            this.dgvInventory.ReadOnly = true;
            this.dgvInventory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvInventory.Size = new System.Drawing.Size(973, 403);
            this.dgvInventory.TabIndex = 0;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.panelMovementsFilter);
            this.tabPage2.Controls.Add(this.dgvMovements);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(977, 535);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "История перемещений";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // panelMovementsFilter
            // 
            this.panelMovementsFilter.Controls.Add(this.btnResetHistory);
            this.panelMovementsFilter.Controls.Add(this.btnFilterHistory);
            this.panelMovementsFilter.Controls.Add(this.txtHistorySearch);
            this.panelMovementsFilter.Controls.Add(this.lblHistorySearch);
            this.panelMovementsFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelMovementsFilter.Location = new System.Drawing.Point(3, 3);
            this.panelMovementsFilter.Name = "panelMovementsFilter";
            this.panelMovementsFilter.Size = new System.Drawing.Size(971, 38);
            this.panelMovementsFilter.TabIndex = 1;
            // 
            // btnResetHistory
            // 
            this.btnResetHistory.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnResetHistory.Location = new System.Drawing.Point(598, 6);
            this.btnResetHistory.Name = "btnResetHistory";
            this.btnResetHistory.Size = new System.Drawing.Size(136, 23);
            this.btnResetHistory.TabIndex = 2;
            this.btnResetHistory.Text = "Сбросить";
            this.btnResetHistory.UseVisualStyleBackColor = true;
            this.btnResetHistory.Click += new System.EventHandler(this.btnResetHistory_Click);
            // 
            // btnFilterHistory
            // 
            this.btnFilterHistory.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnFilterHistory.Location = new System.Drawing.Point(434, 6);
            this.btnFilterHistory.Name = "btnFilterHistory";
            this.btnFilterHistory.Size = new System.Drawing.Size(136, 23);
            this.btnFilterHistory.TabIndex = 2;
            this.btnFilterHistory.Text = "Фильтровать";
            this.btnFilterHistory.UseVisualStyleBackColor = true;
            this.btnFilterHistory.Click += new System.EventHandler(this.btnFilterHistory_Click);
            // 
            // txtHistorySearch
            // 
            this.txtHistorySearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtHistorySearch.Location = new System.Drawing.Point(190, 3);
            this.txtHistorySearch.Name = "txtHistorySearch";
            this.txtHistorySearch.Size = new System.Drawing.Size(171, 26);
            this.txtHistorySearch.TabIndex = 1;
            // 
            // lblHistorySearch
            // 
            this.lblHistorySearch.AutoSize = true;
            this.lblHistorySearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblHistorySearch.Location = new System.Drawing.Point(6, 4);
            this.lblHistorySearch.Name = "lblHistorySearch";
            this.lblHistorySearch.Size = new System.Drawing.Size(177, 20);
            this.lblHistorySearch.TabIndex = 0;
            this.lblHistorySearch.Text = "Поиск по предмету:";
            // 
            // dgvMovements
            // 
            this.dgvMovements.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMovements.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMovements.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvMovements.Location = new System.Drawing.Point(3, 47);
            this.dgvMovements.Name = "dgvMovements";
            this.dgvMovements.ReadOnly = true;
            this.dgvMovements.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMovements.Size = new System.Drawing.Size(971, 485);
            this.dgvMovements.TabIndex = 0;
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.справочникиToolStripMenuItem,
            this.отчетыToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(980, 24);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // справочникиToolStripMenuItem
            // 
            this.справочникиToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.категорииToolStripMenuItem,
            this.номенклатураItemsToolStripMenuItem,
            this.сотрудникиToolStripMenuItem,
            this.отделыToolStripMenuItem});
            this.справочникиToolStripMenuItem.Name = "справочникиToolStripMenuItem";
            this.справочникиToolStripMenuItem.Size = new System.Drawing.Size(94, 20);
            this.справочникиToolStripMenuItem.Text = "Справочники";
            this.справочникиToolStripMenuItem.Click += new System.EventHandler(this.отделыToolStripMenuItem_Click);
            // 
            // категорииToolStripMenuItem
            // 
            this.категорииToolStripMenuItem.Name = "категорииToolStripMenuItem";
            this.категорииToolStripMenuItem.Size = new System.Drawing.Size(195, 22);
            this.категорииToolStripMenuItem.Text = "Категории";
            this.категорииToolStripMenuItem.Click += new System.EventHandler(this.отделыToolStripMenuItem_Click);
            // 
            // номенклатураItemsToolStripMenuItem
            // 
            this.номенклатураItemsToolStripMenuItem.Name = "номенклатураItemsToolStripMenuItem";
            this.номенклатураItemsToolStripMenuItem.Size = new System.Drawing.Size(195, 22);
            this.номенклатураItemsToolStripMenuItem.Text = "Номенклатура (Items)";
            this.номенклатураItemsToolStripMenuItem.Click += new System.EventHandler(this.отделыToolStripMenuItem_Click);
            // 
            // сотрудникиToolStripMenuItem
            // 
            this.сотрудникиToolStripMenuItem.Name = "сотрудникиToolStripMenuItem";
            this.сотрудникиToolStripMenuItem.Size = new System.Drawing.Size(195, 22);
            this.сотрудникиToolStripMenuItem.Text = "Сотрудники";
            this.сотрудникиToolStripMenuItem.Click += new System.EventHandler(this.отделыToolStripMenuItem_Click);
            // 
            // отделыToolStripMenuItem
            // 
            this.отделыToolStripMenuItem.Name = "отделыToolStripMenuItem";
            this.отделыToolStripMenuItem.Size = new System.Drawing.Size(195, 22);
            this.отделыToolStripMenuItem.Text = "Отделы";
            this.отделыToolStripMenuItem.Click += new System.EventHandler(this.отделыToolStripMenuItem_Click);
            // 
            // отчетыToolStripMenuItem
            // 
            this.отчетыToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.остаткиНаСкладеToolStripMenuItem,
            this.историяПоСотрудникуToolStripMenuItem});
            this.отчетыToolStripMenuItem.Name = "отчетыToolStripMenuItem";
            this.отчетыToolStripMenuItem.Size = new System.Drawing.Size(60, 20);
            this.отчетыToolStripMenuItem.Text = "Отчеты";
            // 
            // остаткиНаСкладеToolStripMenuItem
            // 
            this.остаткиНаСкладеToolStripMenuItem.Name = "остаткиНаСкладеToolStripMenuItem";
            this.остаткиНаСкладеToolStripMenuItem.Size = new System.Drawing.Size(204, 22);
            this.остаткиНаСкладеToolStripMenuItem.Text = "Остатки на складе";
            this.остаткиНаСкладеToolStripMenuItem.Click += new System.EventHandler(this.остаткиНаСкладеToolStripMenuItem_Click);
            // 
            // историяПоСотрудникуToolStripMenuItem
            // 
            this.историяПоСотрудникуToolStripMenuItem.Name = "историяПоСотрудникуToolStripMenuItem";
            this.историяПоСотрудникуToolStripMenuItem.Size = new System.Drawing.Size(204, 22);
            this.историяПоСотрудникуToolStripMenuItem.Text = "История по сотруднику";
            this.историяПоСотрудникуToolStripMenuItem.Click += new System.EventHandler(this.историяПоСотрудникуToolStripMenuItem_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Bisque;
            this.ClientSize = new System.Drawing.Size(980, 608);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.tabControl1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "MainForm";
            this.Text = "Учет материальных ценностей";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventory)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.panelMovementsFilter.ResumeLayout(false);
            this.panelMovementsFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMovements)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Button buttonOpenMoveForm;
        private System.Windows.Forms.Button buttonOpenAddForm;
        private System.Windows.Forms.DataGridView dgvInventory;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem справочникиToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem категорииToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem номенклатураItemsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem сотрудникиToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem отделыToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem отчетыToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem остаткиНаСкладеToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem историяПоСотрудникуToolStripMenuItem;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnClearSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.Panel panelMovementsFilter;
        private System.Windows.Forms.Button btnResetHistory;
        private System.Windows.Forms.Button btnFilterHistory;
        private System.Windows.Forms.TextBox txtHistorySearch;
        private System.Windows.Forms.Label lblHistorySearch;
        private System.Windows.Forms.DataGridView dgvMovements;
    }
}

