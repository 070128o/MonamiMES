namespace MonamiMes.WinForms.UI
{
    partial class FormSalesShipping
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
            grpShippingInput = new GroupBox();
            btnClearInput = new Button();
            btnSaveShipping = new Button();
            numShippedQty = new NumericUpDown();
            cmbSo = new ComboBox();
            label2 = new Label();
            label1 = new Label();
            sqlCommand1 = new Microsoft.Data.SqlClient.SqlCommand();
            dgvShippingList = new DataGridView();
            grpShippingInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numShippedQty).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvShippingList).BeginInit();
            SuspendLayout();
            // 
            // grpShippingInput
            // 
            grpShippingInput.Controls.Add(btnClearInput);
            grpShippingInput.Controls.Add(btnSaveShipping);
            grpShippingInput.Controls.Add(numShippedQty);
            grpShippingInput.Controls.Add(cmbSo);
            grpShippingInput.Controls.Add(label2);
            grpShippingInput.Controls.Add(label1);
            grpShippingInput.Dock = DockStyle.Top;
            grpShippingInput.Location = new Point(0, 0);
            grpShippingInput.Name = "grpShippingInput";
            grpShippingInput.Size = new Size(934, 100);
            grpShippingInput.TabIndex = 0;
            grpShippingInput.TabStop = false;
            grpShippingInput.Text = "영업출하 입력";
            // 
            // btnClearInput
            // 
            btnClearInput.Location = new Point(798, 70);
            btnClearInput.Name = "btnClearInput";
            btnClearInput.Size = new Size(75, 23);
            btnClearInput.TabIndex = 5;
            btnClearInput.Text = "초기화";
            btnClearInput.UseVisualStyleBackColor = true;
            btnClearInput.Click += btnClearInput_Click;
            // 
            // btnSaveShipping
            // 
            btnSaveShipping.Location = new Point(798, 41);
            btnSaveShipping.Name = "btnSaveShipping";
            btnSaveShipping.Size = new Size(75, 23);
            btnSaveShipping.TabIndex = 4;
            btnSaveShipping.Text = "등록";
            btnSaveShipping.UseVisualStyleBackColor = true;
            btnSaveShipping.Click += btnSaveShipping_Click;
            // 
            // numShippedQty
            // 
            numShippedQty.Increment = new decimal(new int[] { 99999, 0, 0, 0 });
            numShippedQty.Location = new Point(95, 62);
            numShippedQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numShippedQty.Name = "numShippedQty";
            numShippedQty.Size = new Size(120, 23);
            numShippedQty.TabIndex = 3;
            numShippedQty.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // cmbSo
            // 
            cmbSo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSo.FormattingEnabled = true;
            cmbSo.Location = new Point(95, 29);
            cmbSo.Name = "cmbSo";
            cmbSo.Size = new Size(121, 23);
            cmbSo.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(34, 64);
            label2.Name = "label2";
            label2.Size = new Size(55, 15);
            label2.TabIndex = 1;
            label2.Text = "출하수량";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(34, 32);
            label1.Name = "label1";
            label1.Size = new Size(31, 15);
            label1.TabIndex = 0;
            label1.Text = "수주";
            // 
            // sqlCommand1
            // 
            sqlCommand1.CommandTimeout = 30;
            sqlCommand1.EnableOptimizedParameterBinding = false;
            // 
            // dgvShippingList
            // 
            dgvShippingList.AllowUserToAddRows = false;
            dgvShippingList.AllowUserToDeleteRows = false;
            dgvShippingList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvShippingList.Dock = DockStyle.Fill;
            dgvShippingList.Location = new Point(0, 100);
            dgvShippingList.MultiSelect = false;
            dgvShippingList.Name = "dgvShippingList";
            dgvShippingList.ReadOnly = true;
            dgvShippingList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvShippingList.Size = new Size(934, 361);
            dgvShippingList.TabIndex = 1;
            // 
            // FormSalesShipping
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(934, 461);
            Controls.Add(dgvShippingList);
            Controls.Add(grpShippingInput);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormSalesShipping";
            StartPosition = FormStartPosition.CenterParent;
            Text = "영업출하 관리";
            Load += FormSalesShipping_Load;
            grpShippingInput.ResumeLayout(false);
            grpShippingInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numShippedQty).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvShippingList).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpShippingInput;
        private Label label2;
        private Label label1;
        private Button btnSaveShipping;
        private NumericUpDown numShippedQty;
        private ComboBox cmbSo;
        private Button btnClearInput;
        private Microsoft.Data.SqlClient.SqlCommand sqlCommand1;
        private DataGridView dgvShippingList;
    }
}