namespace MonamiMes.WinForms.UI
{
    partial class FormPurchaseReceiving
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
            grpReceivingInput = new GroupBox();
            label1 = new Label();
            label2 = new Label();
            numReceivedQty = new NumericUpDown();
            cmbPo = new ComboBox();
            btnSaveReceiving = new Button();
            btnClearInput = new Button();
            dgvReceivingList = new DataGridView();
            grpReceivingInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numReceivedQty).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvReceivingList).BeginInit();
            SuspendLayout();
            // 
            // grpReceivingInput
            // 
            grpReceivingInput.Controls.Add(btnClearInput);
            grpReceivingInput.Controls.Add(btnSaveReceiving);
            grpReceivingInput.Controls.Add(cmbPo);
            grpReceivingInput.Controls.Add(numReceivedQty);
            grpReceivingInput.Controls.Add(label2);
            grpReceivingInput.Controls.Add(label1);
            grpReceivingInput.Dock = DockStyle.Top;
            grpReceivingInput.Location = new Point(0, 0);
            grpReceivingInput.Name = "grpReceivingInput";
            grpReceivingInput.Size = new Size(934, 100);
            grpReceivingInput.TabIndex = 0;
            grpReceivingInput.TabStop = false;
            grpReceivingInput.Text = "구매입고 입력";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(38, 28);
            label1.Name = "label1";
            label1.Size = new Size(31, 15);
            label1.TabIndex = 0;
            label1.Text = "발주";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(38, 59);
            label2.Name = "label2";
            label2.Size = new Size(55, 15);
            label2.TabIndex = 1;
            label2.Text = "입고수량";
            // 
            // numReceivedQty
            // 
            numReceivedQty.Location = new Point(99, 57);
            numReceivedQty.Maximum = new decimal(new int[] { 99999, 0, 0, 0 });
            numReceivedQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numReceivedQty.Name = "numReceivedQty";
            numReceivedQty.Size = new Size(120, 23);
            numReceivedQty.TabIndex = 2;
            numReceivedQty.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // cmbPo
            // 
            cmbPo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPo.FormattingEnabled = true;
            cmbPo.Location = new Point(99, 25);
            cmbPo.Name = "cmbPo";
            cmbPo.Size = new Size(121, 23);
            cmbPo.TabIndex = 3;
            // 
            // btnSaveReceiving
            // 
            btnSaveReceiving.Location = new Point(830, 40);
            btnSaveReceiving.Name = "btnSaveReceiving";
            btnSaveReceiving.Size = new Size(75, 23);
            btnSaveReceiving.TabIndex = 4;
            btnSaveReceiving.Text = "등록";
            btnSaveReceiving.UseVisualStyleBackColor = true;
            btnSaveReceiving.Click += btnSaveReceiving_Click;
            // 
            // btnClearInput
            // 
            btnClearInput.Location = new Point(830, 69);
            btnClearInput.Name = "btnClearInput";
            btnClearInput.Size = new Size(75, 23);
            btnClearInput.TabIndex = 5;
            btnClearInput.Text = "초기화";
            btnClearInput.UseVisualStyleBackColor = true;
            btnClearInput.Click += btnClearInput_Click;
            // 
            // dgvReceivingList
            // 
            dgvReceivingList.AllowUserToAddRows = false;
            dgvReceivingList.AllowUserToDeleteRows = false;
            dgvReceivingList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReceivingList.Dock = DockStyle.Fill;
            dgvReceivingList.Location = new Point(0, 100);
            dgvReceivingList.MultiSelect = false;
            dgvReceivingList.Name = "dgvReceivingList";
            dgvReceivingList.ReadOnly = true;
            dgvReceivingList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReceivingList.Size = new Size(934, 361);
            dgvReceivingList.TabIndex = 1;
            // 
            // FormPurchaseReceiving
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(934, 461);
            Controls.Add(dgvReceivingList);
            Controls.Add(grpReceivingInput);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormPurchaseReceiving";
            StartPosition = FormStartPosition.CenterParent;
            Text = "구매입고 관리";
            Load += FormPurchaseReceiving_Load;
            grpReceivingInput.ResumeLayout(false);
            grpReceivingInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numReceivedQty).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvReceivingList).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpReceivingInput;
        private Label label2;
        private Label label1;
        private Button btnClearInput;
        private Button btnSaveReceiving;
        private ComboBox cmbPo;
        private NumericUpDown numReceivedQty;
        private DataGridView dgvReceivingList;
    }
}