namespace MonamiMes.WinForms.UI
{
    partial class FormSalesOrder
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
            grpSoInput = new GroupBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtSoNo = new TextBox();
            sqlCommand1 = new Microsoft.Data.SqlClient.SqlCommand();
            cmbItem = new ComboBox();
            numOrderQty = new NumericUpDown();
            dtpDueDate = new DateTimePicker();
            btnSaveSo = new Button();
            btnClearInput = new Button();
            dgvSoList = new DataGridView();
            grpSoInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numOrderQty).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvSoList).BeginInit();
            SuspendLayout();
            // 
            // grpSoInput
            // 
            grpSoInput.Controls.Add(btnClearInput);
            grpSoInput.Controls.Add(btnSaveSo);
            grpSoInput.Controls.Add(dtpDueDate);
            grpSoInput.Controls.Add(numOrderQty);
            grpSoInput.Controls.Add(cmbItem);
            grpSoInput.Controls.Add(txtSoNo);
            grpSoInput.Controls.Add(label4);
            grpSoInput.Controls.Add(label3);
            grpSoInput.Controls.Add(label2);
            grpSoInput.Controls.Add(label1);
            grpSoInput.Dock = DockStyle.Top;
            grpSoInput.Location = new Point(0, 0);
            grpSoInput.Name = "grpSoInput";
            grpSoInput.Size = new Size(884, 100);
            grpSoInput.TabIndex = 0;
            grpSoInput.TabStop = false;
            grpSoInput.Text = "영업수주 입력";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(30, 31);
            label1.Name = "label1";
            label1.Size = new Size(55, 15);
            label1.TabIndex = 0;
            label1.Text = "수주번호";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(30, 63);
            label2.Name = "label2";
            label2.Size = new Size(43, 15);
            label2.TabIndex = 1;
            label2.Text = "완제품";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(303, 31);
            label3.Name = "label3";
            label3.Size = new Size(55, 15);
            label3.TabIndex = 2;
            label3.Text = "수주수량";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(303, 63);
            label4.Name = "label4";
            label4.Size = new Size(67, 15);
            label4.TabIndex = 3;
            label4.Text = "납품예정일";
            // 
            // txtSoNo
            // 
            txtSoNo.Location = new Point(91, 28);
            txtSoNo.Name = "txtSoNo";
            txtSoNo.PlaceholderText = "(자동생성)";
            txtSoNo.ReadOnly = true;
            txtSoNo.Size = new Size(100, 23);
            txtSoNo.TabIndex = 4;
            // 
            // sqlCommand1
            // 
            sqlCommand1.CommandTimeout = 30;
            sqlCommand1.EnableOptimizedParameterBinding = false;
            // 
            // cmbItem
            // 
            cmbItem.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbItem.FormattingEnabled = true;
            cmbItem.Location = new Point(91, 60);
            cmbItem.Name = "cmbItem";
            cmbItem.Size = new Size(121, 23);
            cmbItem.TabIndex = 1;
            // 
            // numOrderQty
            // 
            numOrderQty.Location = new Point(376, 29);
            numOrderQty.Maximum = new decimal(new int[] { 99999, 0, 0, 0 });
            numOrderQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numOrderQty.Name = "numOrderQty";
            numOrderQty.Size = new Size(120, 23);
            numOrderQty.TabIndex = 5;
            numOrderQty.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // dtpDueDate
            // 
            dtpDueDate.Format = DateTimePickerFormat.Short;
            dtpDueDate.Location = new Point(376, 60);
            dtpDueDate.Name = "dtpDueDate";
            dtpDueDate.Size = new Size(200, 23);
            dtpDueDate.TabIndex = 6;
            // 
            // btnSaveSo
            // 
            btnSaveSo.Location = new Point(762, 39);
            btnSaveSo.Name = "btnSaveSo";
            btnSaveSo.Size = new Size(75, 23);
            btnSaveSo.TabIndex = 7;
            btnSaveSo.Text = "등록";
            btnSaveSo.UseVisualStyleBackColor = true;
            btnSaveSo.Click += btnSaveSo_Click;
            // 
            // btnClearInput
            // 
            btnClearInput.Location = new Point(762, 68);
            btnClearInput.Name = "btnClearInput";
            btnClearInput.Size = new Size(75, 23);
            btnClearInput.TabIndex = 8;
            btnClearInput.Text = "초기화";
            btnClearInput.UseVisualStyleBackColor = true;
            btnClearInput.Click += btnClearInput_Click;
            // 
            // dgvSoList
            // 
            dgvSoList.AllowUserToAddRows = false;
            dgvSoList.AllowUserToDeleteRows = false;
            dgvSoList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSoList.Dock = DockStyle.Fill;
            dgvSoList.Location = new Point(0, 100);
            dgvSoList.MultiSelect = false;
            dgvSoList.Name = "dgvSoList";
            dgvSoList.ReadOnly = true;
            dgvSoList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSoList.Size = new Size(884, 361);
            dgvSoList.TabIndex = 1;
            // 
            // FormSalesOrder
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 461);
            Controls.Add(dgvSoList);
            Controls.Add(grpSoInput);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormSalesOrder";
            StartPosition = FormStartPosition.CenterParent;
            Text = "영업수주 관리";
            Load += FormSalesOrder_Load;
            grpSoInput.ResumeLayout(false);
            grpSoInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numOrderQty).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvSoList).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpSoInput;
        private TextBox txtSoNo;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private DateTimePicker dtpDueDate;
        private NumericUpDown numOrderQty;
        private ComboBox cmbItem;
        private Microsoft.Data.SqlClient.SqlCommand sqlCommand1;
        private Button btnClearInput;
        private Button btnSaveSo;
        private DataGridView dgvSoList;
    }
}
