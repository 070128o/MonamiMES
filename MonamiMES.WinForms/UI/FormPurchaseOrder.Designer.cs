namespace MonamiMes.WinForms.UI
{
    partial class FormPurchaseOrder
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
            grpPoInput = new GroupBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtPoNo = new TextBox();
            cmbItem = new ComboBox();
            numOrderQty = new NumericUpDown();
            dtpExpectedDate = new DateTimePicker();
            btnSavePo = new Button();
            btnClearInput = new Button();
            dgvPoList = new DataGridView();
            grpPoInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numOrderQty).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPoList).BeginInit();
            SuspendLayout();
            // 
            // grpPoInput
            // 
            grpPoInput.Controls.Add(btnClearInput);
            grpPoInput.Controls.Add(btnSavePo);
            grpPoInput.Controls.Add(dtpExpectedDate);
            grpPoInput.Controls.Add(numOrderQty);
            grpPoInput.Controls.Add(cmbItem);
            grpPoInput.Controls.Add(txtPoNo);
            grpPoInput.Controls.Add(label4);
            grpPoInput.Controls.Add(label3);
            grpPoInput.Controls.Add(label2);
            grpPoInput.Controls.Add(label1);
            grpPoInput.Dock = DockStyle.Top;
            grpPoInput.Location = new Point(0, 0);
            grpPoInput.Name = "grpPoInput";
            grpPoInput.Size = new Size(884, 100);
            grpPoInput.TabIndex = 0;
            grpPoInput.TabStop = false;
            grpPoInput.Text = "구매발주 입력";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(30, 32);
            label1.Name = "label1";
            label1.Size = new Size(55, 15);
            label1.TabIndex = 0;
            label1.Text = "발주번호";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(30, 62);
            label2.Name = "label2";
            label2.Size = new Size(43, 15);
            label2.TabIndex = 1;
            label2.Text = "원자재";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(312, 32);
            label3.Name = "label3";
            label3.Size = new Size(55, 15);
            label3.TabIndex = 2;
            label3.Text = "발주수량";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(312, 62);
            label4.Name = "label4";
            label4.Size = new Size(67, 15);
            label4.TabIndex = 3;
            label4.Text = "입고예정일";
            // 
            // txtPoNo
            // 
            txtPoNo.Location = new Point(91, 29);
            txtPoNo.Name = "txtPoNo";
            txtPoNo.Size = new Size(100, 23);
            txtPoNo.TabIndex = 4;
            // 
            // cmbItem
            // 
            cmbItem.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbItem.FormattingEnabled = true;
            cmbItem.Location = new Point(91, 59);
            cmbItem.Name = "cmbItem";
            cmbItem.Size = new Size(121, 23);
            cmbItem.TabIndex = 5;
            // 
            // numOrderQty
            // 
            numOrderQty.Location = new Point(385, 29);
            numOrderQty.Maximum = new decimal(new int[] { 99999, 0, 0, 0 });
            numOrderQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numOrderQty.Name = "numOrderQty";
            numOrderQty.Size = new Size(120, 23);
            numOrderQty.TabIndex = 6;
            numOrderQty.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // dtpExpectedDate
            // 
            dtpExpectedDate.Format = DateTimePickerFormat.Short;
            dtpExpectedDate.Location = new Point(385, 59);
            dtpExpectedDate.Name = "dtpExpectedDate";
            dtpExpectedDate.RightToLeft = RightToLeft.No;
            dtpExpectedDate.Size = new Size(200, 23);
            dtpExpectedDate.TabIndex = 7;
            // 
            // btnSavePo
            // 
            btnSavePo.Location = new Point(773, 42);
            btnSavePo.Name = "btnSavePo";
            btnSavePo.Size = new Size(75, 23);
            btnSavePo.TabIndex = 8;
            btnSavePo.Text = "등록";
            btnSavePo.UseVisualStyleBackColor = true;
            btnSavePo.Click += btnSavePo_Click;
            // 
            // btnClearInput
            // 
            btnClearInput.Location = new Point(773, 71);
            btnClearInput.Name = "btnClearInput";
            btnClearInput.Size = new Size(75, 23);
            btnClearInput.TabIndex = 9;
            btnClearInput.Text = "초기화";
            btnClearInput.UseVisualStyleBackColor = true;
            btnClearInput.Click += btnClearInput_Click;
            // 
            // dgvPoList
            // 
            dgvPoList.AllowUserToAddRows = false;
            dgvPoList.AllowUserToDeleteRows = false;
            dgvPoList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPoList.Dock = DockStyle.Fill;
            dgvPoList.Location = new Point(0, 100);
            dgvPoList.MultiSelect = false;
            dgvPoList.Name = "dgvPoList";
            dgvPoList.ReadOnly = true;
            dgvPoList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPoList.Size = new Size(884, 361);
            dgvPoList.TabIndex = 1;
            // 
            // FormPurchaseOrder
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 461);
            Controls.Add(dgvPoList);
            Controls.Add(grpPoInput);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormPurchaseOrder";
            StartPosition = FormStartPosition.CenterParent;
            Text = "구매발주 관리";
            Load += FormPurchaseOrder_Load;
            grpPoInput.ResumeLayout(false);
            grpPoInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numOrderQty).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPoList).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpPoInput;
        private Label label3;
        private Label label2;
        private Label label1;
        private DateTimePicker dtpExpectedDate;
        private NumericUpDown numOrderQty;
        private ComboBox cmbItem;
        private TextBox txtPoNo;
        private Label label4;
        private Button btnClearInput;
        private Button btnSavePo;
        private DataGridView dgvPoList;
    }
}