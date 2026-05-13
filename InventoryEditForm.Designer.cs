
namespace ProgramInterface
{
    partial class InventoryEditForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(InventoryEditForm));
            this.lblItemHeader = new System.Windows.Forms.Label();
            this.lblInvNumber = new System.Windows.Forms.Label();
            this.lblSerialNumber = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.cmbItemModel = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblDepartment = new System.Windows.Forms.Label();
            this.lblEmployee = new System.Windows.Forms.Label();
            this.txtInvNumber = new System.Windows.Forms.TextBox();
            this.txtSerialNumber = new System.Windows.Forms.TextBox();
            this.numPurchasePrice = new System.Windows.Forms.NumericUpDown();
            this.dtpPurchaseDate = new System.Windows.Forms.DateTimePicker();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.cmbCurrentDept = new System.Windows.Forms.ComboBox();
            this.cmbCurrentEmp = new System.Windows.Forms.ComboBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.cmbSupplier = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numPurchasePrice)).BeginInit();
            this.SuspendLayout();
            // 
            // lblItemHeader
            // 
            this.lblItemHeader.AutoSize = true;
            this.lblItemHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblItemHeader.Location = new System.Drawing.Point(29, 45);
            this.lblItemHeader.Name = "lblItemHeader";
            this.lblItemHeader.Size = new System.Drawing.Size(257, 20);
            this.lblItemHeader.TabIndex = 0;
            this.lblItemHeader.Text = "Выбор номенклатуры (Items):";
            // 
            // lblInvNumber
            // 
            this.lblInvNumber.AutoSize = true;
            this.lblInvNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblInvNumber.Location = new System.Drawing.Point(29, 85);
            this.lblInvNumber.Name = "lblInvNumber";
            this.lblInvNumber.Size = new System.Drawing.Size(185, 20);
            this.lblInvNumber.TabIndex = 1;
            this.lblInvNumber.Text = "Инвентарный номер:";
            // 
            // lblSerialNumber
            // 
            this.lblSerialNumber.AutoSize = true;
            this.lblSerialNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblSerialNumber.Location = new System.Drawing.Point(29, 123);
            this.lblSerialNumber.Name = "lblSerialNumber";
            this.lblSerialNumber.Size = new System.Drawing.Size(155, 20);
            this.lblSerialNumber.TabIndex = 2;
            this.lblSerialNumber.Text = "Серийный номер:";
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblPrice.Location = new System.Drawing.Point(29, 157);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(177, 20);
            this.lblPrice.TabIndex = 3;
            this.lblPrice.Text = "Стоимость закупки:";
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblDate.Location = new System.Drawing.Point(29, 193);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(228, 20);
            this.lblDate.TabIndex = 4;
            this.lblDate.Text = "Дата постановки на учет:";
            // 
            // cmbItemModel
            // 
            this.cmbItemModel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.cmbItemModel.FormattingEnabled = true;
            this.cmbItemModel.Location = new System.Drawing.Point(389, 42);
            this.cmbItemModel.Name = "cmbItemModel";
            this.cmbItemModel.Size = new System.Drawing.Size(324, 28);
            this.cmbItemModel.TabIndex = 5;
            this.cmbItemModel.Text = "Список моделей из таблицы items";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblStatus.Location = new System.Drawing.Point(29, 234);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(146, 20);
            this.lblStatus.TabIndex = 6;
            this.lblStatus.Text = "Текущий статус:";
            // 
            // lblDepartment
            // 
            this.lblDepartment.AutoSize = true;
            this.lblDepartment.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblDepartment.Location = new System.Drawing.Point(29, 277);
            this.lblDepartment.Name = "lblDepartment";
            this.lblDepartment.Size = new System.Drawing.Size(209, 20);
            this.lblDepartment.TabIndex = 6;
            this.lblDepartment.Text = "Закрепить за отделом:";
            // 
            // lblEmployee
            // 
            this.lblEmployee.AutoSize = true;
            this.lblEmployee.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblEmployee.Location = new System.Drawing.Point(29, 318);
            this.lblEmployee.Name = "lblEmployee";
            this.lblEmployee.Size = new System.Drawing.Size(192, 20);
            this.lblEmployee.TabIndex = 6;
            this.lblEmployee.Text = "Ответственное лицо:";
            // 
            // txtInvNumber
            // 
            this.txtInvNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtInvNumber.Location = new System.Drawing.Point(389, 79);
            this.txtInvNumber.Name = "txtInvNumber";
            this.txtInvNumber.Size = new System.Drawing.Size(324, 26);
            this.txtInvNumber.TabIndex = 7;
            this.txtInvNumber.Text = "Поле для ввода кода (inv_number)";
            // 
            // txtSerialNumber
            // 
            this.txtSerialNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtSerialNumber.Location = new System.Drawing.Point(389, 117);
            this.txtSerialNumber.Name = "txtSerialNumber";
            this.txtSerialNumber.Size = new System.Drawing.Size(324, 26);
            this.txtSerialNumber.TabIndex = 7;
            this.txtSerialNumber.Text = "Поле для кода производителя";
            // 
            // numPurchasePrice
            // 
            this.numPurchasePrice.DecimalPlaces = 2;
            this.numPurchasePrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.numPurchasePrice.Location = new System.Drawing.Point(389, 151);
            this.numPurchasePrice.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numPurchasePrice.Name = "numPurchasePrice";
            this.numPurchasePrice.Size = new System.Drawing.Size(324, 26);
            this.numPurchasePrice.TabIndex = 8;
            // 
            // dtpPurchaseDate
            // 
            this.dtpPurchaseDate.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.dtpPurchaseDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.dtpPurchaseDate.Location = new System.Drawing.Point(389, 187);
            this.dtpPurchaseDate.Name = "dtpPurchaseDate";
            this.dtpPurchaseDate.Size = new System.Drawing.Size(200, 26);
            this.dtpPurchaseDate.TabIndex = 9;
            // 
            // cmbStatus
            // 
            this.cmbStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Items.AddRange(new object[] {
            "На складе",
            "В эксплуатации",
            "Списано"});
            this.cmbStatus.Location = new System.Drawing.Point(389, 226);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(361, 28);
            this.cmbStatus.TabIndex = 5;
            this.cmbStatus.Text = "На складе / В эксплуатации / Списано";
            // 
            // cmbCurrentDept
            // 
            this.cmbCurrentDept.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.cmbCurrentDept.FormattingEnabled = true;
            this.cmbCurrentDept.Location = new System.Drawing.Point(389, 274);
            this.cmbCurrentDept.Name = "cmbCurrentDept";
            this.cmbCurrentDept.Size = new System.Drawing.Size(324, 28);
            this.cmbCurrentDept.TabIndex = 5;
            this.cmbCurrentDept.Text = "Список из таблицы departments";
            // 
            // cmbCurrentEmp
            // 
            this.cmbCurrentEmp.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.cmbCurrentEmp.FormattingEnabled = true;
            this.cmbCurrentEmp.Location = new System.Drawing.Point(389, 315);
            this.cmbCurrentEmp.Name = "cmbCurrentEmp";
            this.cmbCurrentEmp.Size = new System.Drawing.Size(324, 28);
            this.cmbCurrentEmp.TabIndex = 5;
            this.cmbCurrentEmp.Text = "Список из таблицы employees";
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.LawnGreen;
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnSave.Location = new System.Drawing.Point(52, 429);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(123, 44);
            this.btnSave.TabIndex = 10;
            this.btnSave.Text = "Сохранить";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.Orange;
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnCancel.Location = new System.Drawing.Point(285, 429);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(123, 44);
            this.btnCancel.TabIndex = 10;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // cmbSupplier
            // 
            this.cmbSupplier.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.cmbSupplier.FormattingEnabled = true;
            this.cmbSupplier.Location = new System.Drawing.Point(389, 360);
            this.cmbSupplier.Name = "cmbSupplier";
            this.cmbSupplier.Size = new System.Drawing.Size(324, 28);
            this.cmbSupplier.TabIndex = 5;
            this.cmbSupplier.Text = "Список из таблицы";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(29, 363);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(109, 20);
            this.label1.TabIndex = 6;
            this.label1.Text = "Поставщик:";
            // 
            // InventoryEditForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SeaGreen;
            this.ClientSize = new System.Drawing.Size(850, 529);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.dtpPurchaseDate);
            this.Controls.Add(this.numPurchasePrice);
            this.Controls.Add(this.txtSerialNumber);
            this.Controls.Add(this.txtInvNumber);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblEmployee);
            this.Controls.Add(this.lblDepartment);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.cmbSupplier);
            this.Controls.Add(this.cmbCurrentEmp);
            this.Controls.Add(this.cmbCurrentDept);
            this.Controls.Add(this.cmbStatus);
            this.Controls.Add(this.cmbItemModel);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.lblSerialNumber);
            this.Controls.Add(this.lblInvNumber);
            this.Controls.Add(this.lblItemHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "InventoryEditForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Редактирование единицы инвентаря";
            this.Load += new System.EventHandler(this.InventoryEditForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numPurchasePrice)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblItemHeader;
        private System.Windows.Forms.Label lblInvNumber;
        private System.Windows.Forms.Label lblSerialNumber;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.ComboBox cmbItemModel;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblDepartment;
        private System.Windows.Forms.Label lblEmployee;
        private System.Windows.Forms.TextBox txtInvNumber;
        private System.Windows.Forms.TextBox txtSerialNumber;
        private System.Windows.Forms.NumericUpDown numPurchasePrice;
        private System.Windows.Forms.DateTimePicker dtpPurchaseDate;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.ComboBox cmbCurrentDept;
        private System.Windows.Forms.ComboBox cmbCurrentEmp;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.ComboBox cmbSupplier;
        private System.Windows.Forms.Label label1;
    }
}