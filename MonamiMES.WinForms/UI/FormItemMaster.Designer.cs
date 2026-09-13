namespace MonamiMes.WinForms.UI
{
    partial class FormItemMaster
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
            grpItemInput = new GroupBox();
            btnClearInput = new Button();
            btnSaveItem = new Button();
            chkUseYn = new CheckBox();
            numSafetyStock = new NumericUpDown();
            label4 = new Label();
            txtUnit = new TextBox();
            label3 = new Label();
            cmbItemType = new ComboBox();
            label2 = new Label();
            txtItemName = new TextBox();
            품목명 = new Label();
            txtItemCode = new TextBox();
            label1 = new Label();
            dgvItemList = new DataGridView();
            grpItemInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numSafetyStock).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvItemList).BeginInit();
            SuspendLayout();
            // 
            // grpItemInput
            // 
            grpItemInput.Controls.Add(btnClearInput);
            grpItemInput.Controls.Add(btnSaveItem);
            grpItemInput.Controls.Add(chkUseYn);
            grpItemInput.Controls.Add(numSafetyStock);
            grpItemInput.Controls.Add(label4);
            grpItemInput.Controls.Add(txtUnit);
            grpItemInput.Controls.Add(label3);
            grpItemInput.Controls.Add(cmbItemType);
            grpItemInput.Controls.Add(label2);
            grpItemInput.Controls.Add(txtItemName);
            grpItemInput.Controls.Add(품목명);
            grpItemInput.Controls.Add(txtItemCode);
            grpItemInput.Controls.Add(label1);
            grpItemInput.Dock = DockStyle.Top;
            grpItemInput.Location = new Point(0, 0);
            grpItemInput.Name = "grpItemInput";
            grpItemInput.Size = new Size(884, 100);
            grpItemInput.TabIndex = 0;
            grpItemInput.TabStop = false;
            grpItemInput.Text = "품목 입력";
            // 
            // btnClearInput
            // 
            btnClearInput.Location = new Point(754, 66);
            btnClearInput.Name = "btnClearInput";
            btnClearInput.Size = new Size(75, 23);
            btnClearInput.TabIndex = 12;
            btnClearInput.Text = "초기화";
            btnClearInput.UseVisualStyleBackColor = true;
            btnClearInput.Click += btnClearInput_Click;
            // 
            // btnSaveItem
            // 
            btnSaveItem.Location = new Point(754, 37);
            btnSaveItem.Name = "btnSaveItem";
            btnSaveItem.Size = new Size(75, 23);
            btnSaveItem.TabIndex = 11;
            btnSaveItem.Text = "저장";
            btnSaveItem.UseVisualStyleBackColor = true;
            btnSaveItem.Click += btnSaveItem_Click;
            // 
            // chkUseYn
            // 
            chkUseYn.AutoSize = true;
            chkUseYn.Checked = true;
            chkUseYn.CheckState = CheckState.Checked;
            chkUseYn.Location = new Point(496, 72);
            chkUseYn.Name = "chkUseYn";
            chkUseYn.Size = new Size(62, 19);
            chkUseYn.TabIndex = 10;
            chkUseYn.Text = "사용함";
            chkUseYn.UseVisualStyleBackColor = true;
            // 
            // numSafetyStock
            // 
            numSafetyStock.Location = new Point(552, 27);
            numSafetyStock.Maximum = new decimal(new int[] { 99999, 0, 0, 0 });
            numSafetyStock.Name = "numSafetyStock";
            numSafetyStock.Size = new Size(120, 23);
            numSafetyStock.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(491, 29);
            label4.Name = "label4";
            label4.Size = new Size(55, 15);
            label4.TabIndex = 8;
            label4.Text = "안전재고";
            label4.Click += label4_Click;
            // 
            // txtUnit
            // 
            txtUnit.Location = new Point(326, 67);
            txtUnit.Name = "txtUnit";
            txtUnit.Size = new Size(100, 23);
            txtUnit.TabIndex = 7;
            txtUnit.Text = "EA";
            txtUnit.TextChanged += textBox1_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(265, 70);
            label3.Name = "label3";
            label3.Size = new Size(55, 15);
            label3.TabIndex = 6;
            label3.Text = "수량단위";
            // 
            // cmbItemType
            // 
            cmbItemType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbItemType.FormattingEnabled = true;
            cmbItemType.Location = new Point(326, 26);
            cmbItemType.Name = "cmbItemType";
            cmbItemType.Size = new Size(121, 23);
            cmbItemType.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(265, 29);
            label2.Name = "label2";
            label2.Size = new Size(55, 15);
            label2.TabIndex = 4;
            label2.Text = "품목구분";
            // 
            // txtItemName
            // 
            txtItemName.Location = new Point(104, 64);
            txtItemName.Name = "txtItemName";
            txtItemName.Size = new Size(100, 23);
            txtItemName.TabIndex = 3;
            // 
            // 품목명
            // 
            품목명.AutoSize = true;
            품목명.Location = new Point(40, 67);
            품목명.Name = "품목명";
            품목명.Size = new Size(43, 15);
            품목명.TabIndex = 2;
            품목명.Text = "품목명";
            // 
            // txtItemCode
            // 
            txtItemCode.Location = new Point(104, 26);
            txtItemCode.Name = "txtItemCode";
            txtItemCode.Size = new Size(100, 23);
            txtItemCode.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(40, 29);
            label1.Name = "label1";
            label1.Size = new Size(55, 15);
            label1.TabIndex = 0;
            label1.Text = "품목코드";
            label1.Click += label1_Click;
            // 
            // dgvItemList
            // 
            dgvItemList.AllowUserToAddRows = false;
            dgvItemList.AllowUserToDeleteRows = false;
            dgvItemList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvItemList.Dock = DockStyle.Fill;
            dgvItemList.Location = new Point(0, 100);
            dgvItemList.MultiSelect = false;
            dgvItemList.Name = "dgvItemList";
            dgvItemList.ReadOnly = true;
            dgvItemList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvItemList.Size = new Size(884, 361);
            dgvItemList.TabIndex = 1;
            // 
            // FormItemMaster
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 461);
            Controls.Add(dgvItemList);
            Controls.Add(grpItemInput);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormItemMaster";
            StartPosition = FormStartPosition.CenterParent;
            Text = "품목정보 관리";
            Load += FormItemMaster_Load_1;
            grpItemInput.ResumeLayout(false);
            grpItemInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numSafetyStock).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvItemList).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpItemInput;
        private Label label1;
        private Label 품목명;
        private TextBox txtItemCode;
        private ComboBox cmbItemType;
        private Label label2;
        private TextBox txtItemName;
        private TextBox txtUnit;
        private Label label3;
        private Label label4;
        private NumericUpDown numSafetyStock;
        private Button btnClearInput;
        private Button btnSaveItem;
        private CheckBox chkUseYn;
        private DataGridView dgvItemList;
    }
}