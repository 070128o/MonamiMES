namespace MonamiMes.WinForms.UI
{
    partial class FormMaterialInput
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
            grpInputScan = new GroupBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            cmbWorkOrder = new ComboBox();
            cmbItem = new ComboBox();
            numInputQty = new NumericUpDown();
            btnSaveInput = new Button();
            btnClearInput = new Button();
            dgvInputList = new DataGridView();
            grpInputScan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numInputQty).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvInputList).BeginInit();
            SuspendLayout();
            // 
            // grpInputScan
            // 
            grpInputScan.Controls.Add(btnClearInput);
            grpInputScan.Controls.Add(btnSaveInput);
            grpInputScan.Controls.Add(numInputQty);
            grpInputScan.Controls.Add(cmbItem);
            grpInputScan.Controls.Add(cmbWorkOrder);
            grpInputScan.Controls.Add(label3);
            grpInputScan.Controls.Add(label2);
            grpInputScan.Controls.Add(label1);
            grpInputScan.Dock = DockStyle.Top;
            grpInputScan.Location = new Point(0, 0);
            grpInputScan.Name = "grpInputScan";
            grpInputScan.Size = new Size(884, 100);
            grpInputScan.TabIndex = 0;
            grpInputScan.TabStop = false;
            grpInputScan.Text = "자재 스캔 투입";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(32, 27);
            label1.Name = "label1";
            label1.Size = new Size(87, 15);
            label1.TabIndex = 0;
            label1.Text = "작업지시(스캔)";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(35, 57);
            label2.Name = "label2";
            label2.Size = new Size(63, 15);
            label2.TabIndex = 1;
            label2.Text = "자재(스캔)";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(310, 27);
            label3.Name = "label3";
            label3.Size = new Size(55, 15);
            label3.TabIndex = 2;
            label3.Text = "투입수량";
            label3.Click += label3_Click;
            // 
            // cmbWorkOrder
            // 
            cmbWorkOrder.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbWorkOrder.FormattingEnabled = true;
            cmbWorkOrder.Location = new Point(125, 24);
            cmbWorkOrder.Name = "cmbWorkOrder";
            cmbWorkOrder.Size = new Size(121, 23);
            cmbWorkOrder.TabIndex = 3;
            cmbWorkOrder.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // cmbItem
            // 
            cmbItem.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbItem.FormattingEnabled = true;
            cmbItem.Location = new Point(125, 54);
            cmbItem.Name = "cmbItem";
            cmbItem.Size = new Size(121, 23);
            cmbItem.TabIndex = 4;
            // 
            // numInputQty
            // 
            numInputQty.Location = new Point(371, 24);
            numInputQty.Maximum = new decimal(new int[] { 99999, 0, 0, 0 });
            numInputQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numInputQty.Name = "numInputQty";
            numInputQty.Size = new Size(120, 23);
            numInputQty.TabIndex = 5;
            numInputQty.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnSaveInput
            // 
            btnSaveInput.Location = new Point(768, 38);
            btnSaveInput.Name = "btnSaveInput";
            btnSaveInput.Size = new Size(75, 23);
            btnSaveInput.TabIndex = 6;
            btnSaveInput.Text = "투입등록";
            btnSaveInput.UseVisualStyleBackColor = true;
            btnSaveInput.Click += btnSaveInput_Click;
            // 
            // btnClearInput
            // 
            btnClearInput.Location = new Point(768, 67);
            btnClearInput.Name = "btnClearInput";
            btnClearInput.Size = new Size(75, 23);
            btnClearInput.TabIndex = 7;
            btnClearInput.Text = "초기화";
            btnClearInput.UseVisualStyleBackColor = true;
            btnClearInput.Click += btnClearInput_Click;
            // 
            // dgvInputList
            // 
            dgvInputList.AllowUserToAddRows = false;
            dgvInputList.AllowUserToDeleteRows = false;
            dgvInputList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInputList.Dock = DockStyle.Fill;
            dgvInputList.Location = new Point(0, 100);
            dgvInputList.MultiSelect = false;
            dgvInputList.Name = "dgvInputList";
            dgvInputList.ReadOnly = true;
            dgvInputList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInputList.Size = new Size(884, 361);
            dgvInputList.TabIndex = 1;
            // 
            // FormMaterialInput
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 461);
            Controls.Add(dgvInputList);
            Controls.Add(grpInputScan);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormMaterialInput";
            StartPosition = FormStartPosition.CenterParent;
            Text = "PDA 원자재투입 연동";
            Load += FormMaterialInput_Load;
            grpInputScan.ResumeLayout(false);
            grpInputScan.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numInputQty).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvInputList).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpInputScan;
        private ComboBox cmbItem;
        private ComboBox cmbWorkOrder;
        private Label label3;
        private Label label2;
        private Label label1;
        private NumericUpDown numInputQty;
        private Button btnSaveInput;
        private Button btnClearInput;
        private DataGridView dgvInputList;
    }
}