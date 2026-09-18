namespace MonamiMes.WinForms.UI
{
    partial class FormPdaReceiving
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
            grpPdaReceiving = new GroupBox();
            label1 = new Label();
            label2 = new Label();
            sqlCommand1 = new Microsoft.Data.SqlClient.SqlCommand();
            cmbPo = new ComboBox();
            numReceivedQty = new NumericUpDown();
            btnProcessReceiving = new Button();
            dgvPdaReceivingList = new DataGridView();
            grpPdaReceiving.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numReceivedQty).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPdaReceivingList).BeginInit();
            SuspendLayout();
            // 
            // grpPdaReceiving
            // 
            grpPdaReceiving.Controls.Add(btnProcessReceiving);
            grpPdaReceiving.Controls.Add(numReceivedQty);
            grpPdaReceiving.Controls.Add(cmbPo);
            grpPdaReceiving.Controls.Add(label2);
            grpPdaReceiving.Controls.Add(label1);
            grpPdaReceiving.Dock = DockStyle.Top;
            grpPdaReceiving.Location = new Point(0, 0);
            grpPdaReceiving.Name = "grpPdaReceiving";
            grpPdaReceiving.Size = new Size(834, 100);
            grpPdaReceiving.TabIndex = 0;
            grpPdaReceiving.TabStop = false;
            grpPdaReceiving.Text = "입고 스캔 처리";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(29, 28);
            label1.Name = "label1";
            label1.Size = new Size(63, 15);
            label1.TabIndex = 0;
            label1.Text = "발주(스캔)";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(29, 63);
            label2.Name = "label2";
            label2.Size = new Size(55, 15);
            label2.TabIndex = 1;
            label2.Text = "입고수량";
            // 
            // sqlCommand1
            // 
            sqlCommand1.CommandTimeout = 30;
            sqlCommand1.EnableOptimizedParameterBinding = false;
            // 
            // cmbPo
            // 
            cmbPo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPo.FormattingEnabled = true;
            cmbPo.Location = new Point(98, 25);
            cmbPo.Name = "cmbPo";
            cmbPo.Size = new Size(121, 23);
            cmbPo.TabIndex = 2;
            // 
            // numReceivedQty
            // 
            numReceivedQty.Location = new Point(99, 61);
            numReceivedQty.Maximum = new decimal(new int[] { 99999, 0, 0, 0 });
            numReceivedQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numReceivedQty.Name = "numReceivedQty";
            numReceivedQty.Size = new Size(120, 23);
            numReceivedQty.TabIndex = 3;
            numReceivedQty.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnProcessReceiving
            // 
            btnProcessReceiving.Location = new Point(734, 61);
            btnProcessReceiving.Name = "btnProcessReceiving";
            btnProcessReceiving.Size = new Size(75, 23);
            btnProcessReceiving.TabIndex = 4;
            btnProcessReceiving.Text = "입고 처리";
            btnProcessReceiving.UseVisualStyleBackColor = true;
            btnProcessReceiving.Click += btnProcessReceiving_Click;
            // 
            // dgvPdaReceivingList
            // 
            dgvPdaReceivingList.AllowUserToAddRows = false;
            dgvPdaReceivingList.AllowUserToDeleteRows = false;
            dgvPdaReceivingList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPdaReceivingList.Dock = DockStyle.Fill;
            dgvPdaReceivingList.Location = new Point(0, 100);
            dgvPdaReceivingList.MultiSelect = false;
            dgvPdaReceivingList.Name = "dgvPdaReceivingList";
            dgvPdaReceivingList.ReadOnly = true;
            dgvPdaReceivingList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPdaReceivingList.Size = new Size(834, 311);
            dgvPdaReceivingList.TabIndex = 1;
            // 
            // FormPdaReceiving
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(834, 411);
            Controls.Add(dgvPdaReceivingList);
            Controls.Add(grpPdaReceiving);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormPdaReceiving";
            StartPosition = FormStartPosition.CenterParent;
            Text = "PDA 구매입고 연동";
            Load += FormPdaReceiving_Load;
            grpPdaReceiving.ResumeLayout(false);
            grpPdaReceiving.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numReceivedQty).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPdaReceivingList).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpPdaReceiving;
        private NumericUpDown numReceivedQty;
        private ComboBox cmbPo;
        private Label label2;
        private Label label1;
        private Microsoft.Data.SqlClient.SqlCommand sqlCommand1;
        private Button btnProcessReceiving;
        private DataGridView dgvPdaReceivingList;
    }
}