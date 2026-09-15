namespace MonamiMes.WinForms.UI
{
    partial class FormInjectionResult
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
            grpResultInput = new GroupBox();
            btnClearInput = new Button();
            btnSaveResult = new Button();
            cmbDefectType = new ComboBox();
            label8 = new Label();
            numDefectQty = new NumericUpDown();
            label7 = new Label();
            numGoodQty = new NumericUpDown();
            label6 = new Label();
            numInputQty = new NumericUpDown();
            label5 = new Label();
            txtLotNo = new TextBox();
            label4 = new Label();
            cmbEquipment = new ComboBox();
            label3 = new Label();
            cmbProcess = new ComboBox();
            label2 = new Label();
            cmbWorkOrder = new ComboBox();
            label1 = new Label();
            dgvResultList = new DataGridView();
            grpResultInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numDefectQty).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numGoodQty).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numInputQty).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvResultList).BeginInit();
            SuspendLayout();
            // 
            // grpResultInput
            // 
            grpResultInput.Controls.Add(btnClearInput);
            grpResultInput.Controls.Add(btnSaveResult);
            grpResultInput.Controls.Add(cmbDefectType);
            grpResultInput.Controls.Add(label8);
            grpResultInput.Controls.Add(numDefectQty);
            grpResultInput.Controls.Add(label7);
            grpResultInput.Controls.Add(numGoodQty);
            grpResultInput.Controls.Add(label6);
            grpResultInput.Controls.Add(numInputQty);
            grpResultInput.Controls.Add(label5);
            grpResultInput.Controls.Add(txtLotNo);
            grpResultInput.Controls.Add(label4);
            grpResultInput.Controls.Add(cmbEquipment);
            grpResultInput.Controls.Add(label3);
            grpResultInput.Controls.Add(cmbProcess);
            grpResultInput.Controls.Add(label2);
            grpResultInput.Controls.Add(cmbWorkOrder);
            grpResultInput.Controls.Add(label1);
            grpResultInput.Dock = DockStyle.Top;
            grpResultInput.Location = new Point(0, 0);
            grpResultInput.Name = "grpResultInput";
            grpResultInput.Size = new Size(1034, 280);
            grpResultInput.TabIndex = 0;
            grpResultInput.TabStop = false;
            grpResultInput.Text = "사출실적 입력";
            // 
            // btnClearInput
            // 
            btnClearInput.Location = new Point(897, 228);
            btnClearInput.Name = "btnClearInput";
            btnClearInput.Size = new Size(75, 23);
            btnClearInput.TabIndex = 18;
            btnClearInput.Text = "초기화";
            btnClearInput.UseVisualStyleBackColor = true;
            btnClearInput.Click += btnClearInput_Click;
            // 
            // btnSaveResult
            // 
            btnSaveResult.Location = new Point(897, 199);
            btnSaveResult.Name = "btnSaveResult";
            btnSaveResult.Size = new Size(75, 23);
            btnSaveResult.TabIndex = 17;
            btnSaveResult.Text = "등록";
            btnSaveResult.UseVisualStyleBackColor = true;
            btnSaveResult.Click += btnSaveResult_Click;
            // 
            // cmbDefectType
            // 
            cmbDefectType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDefectType.FormattingEnabled = true;
            cmbDefectType.Location = new Point(661, 110);
            cmbDefectType.Name = "cmbDefectType";
            cmbDefectType.Size = new Size(121, 23);
            cmbDefectType.TabIndex = 16;
            cmbDefectType.SelectedIndexChanged += cmbDefectType_SelectedIndexChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(600, 113);
            label8.Name = "label8";
            label8.Size = new Size(55, 15);
            label8.TabIndex = 15;
            label8.Text = "불량유형";
            label8.Click += label8_Click;
            // 
            // numDefectQty
            // 
            numDefectQty.Location = new Point(661, 42);
            numDefectQty.Maximum = new decimal(new int[] { 99999, 0, 0, 0 });
            numDefectQty.Name = "numDefectQty";
            numDefectQty.Size = new Size(120, 23);
            numDefectQty.TabIndex = 14;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(600, 44);
            label7.Name = "label7";
            label7.Size = new Size(55, 15);
            label7.TabIndex = 13;
            label7.Text = "불량수량";
            // 
            // numGoodQty
            // 
            numGoodQty.Location = new Point(368, 185);
            numGoodQty.Maximum = new decimal(new int[] { 99999, 0, 0, 0 });
            numGoodQty.Name = "numGoodQty";
            numGoodQty.Size = new Size(120, 23);
            numGoodQty.TabIndex = 12;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(307, 185);
            label6.Name = "label6";
            label6.Size = new Size(55, 15);
            label6.TabIndex = 11;
            label6.Text = "양품수량";
            // 
            // numInputQty
            // 
            numInputQty.Location = new Point(368, 111);
            numInputQty.Maximum = new decimal(new int[] { 99999, 0, 0, 0 });
            numInputQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numInputQty.Name = "numInputQty";
            numInputQty.Size = new Size(120, 23);
            numInputQty.TabIndex = 10;
            numInputQty.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(307, 113);
            label5.Name = "label5";
            label5.Size = new Size(55, 15);
            label5.TabIndex = 9;
            label5.Text = "투입수량";
            // 
            // txtLotNo
            // 
            txtLotNo.Location = new Point(368, 41);
            txtLotNo.Name = "txtLotNo";
            txtLotNo.Size = new Size(100, 23);
            txtLotNo.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(310, 44);
            label4.Name = "label4";
            label4.Size = new Size(52, 15);
            label4.TabIndex = 7;
            label4.Text = "LOT번호";
            label4.Click += label4_Click;
            // 
            // cmbEquipment
            // 
            cmbEquipment.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEquipment.FormattingEnabled = true;
            cmbEquipment.Location = new Point(92, 182);
            cmbEquipment.Name = "cmbEquipment";
            cmbEquipment.Size = new Size(121, 23);
            cmbEquipment.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(31, 185);
            label3.Name = "label3";
            label3.Size = new Size(31, 15);
            label3.TabIndex = 5;
            label3.Text = "설비";
            // 
            // cmbProcess
            // 
            cmbProcess.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProcess.FormattingEnabled = true;
            cmbProcess.Location = new Point(92, 110);
            cmbProcess.Name = "cmbProcess";
            cmbProcess.Size = new Size(121, 23);
            cmbProcess.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(31, 113);
            label2.Name = "label2";
            label2.Size = new Size(31, 15);
            label2.TabIndex = 2;
            label2.Text = "공정";
            label2.Click += label2_Click;
            // 
            // cmbWorkOrder
            // 
            cmbWorkOrder.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbWorkOrder.FormattingEnabled = true;
            cmbWorkOrder.Location = new Point(92, 41);
            cmbWorkOrder.Name = "cmbWorkOrder";
            cmbWorkOrder.Size = new Size(121, 23);
            cmbWorkOrder.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(31, 40);
            label1.Name = "label1";
            label1.Size = new Size(55, 15);
            label1.TabIndex = 0;
            label1.Text = "작업지시";
            // 
            // dgvResultList
            // 
            dgvResultList.AllowUserToAddRows = false;
            dgvResultList.AllowUserToDeleteRows = false;
            dgvResultList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvResultList.Dock = DockStyle.Fill;
            dgvResultList.Location = new Point(0, 280);
            dgvResultList.MultiSelect = false;
            dgvResultList.Name = "dgvResultList";
            dgvResultList.ReadOnly = true;
            dgvResultList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvResultList.Size = new Size(1034, 281);
            dgvResultList.TabIndex = 1;
            // 
            // FormInjectionResult
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1034, 561);
            Controls.Add(dgvResultList);
            Controls.Add(grpResultInput);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormInjectionResult";
            StartPosition = FormStartPosition.CenterParent;
            Text = "사출실적 등록";
            Load += FormInjectionResult_Load;
            grpResultInput.ResumeLayout(false);
            grpResultInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numDefectQty).EndInit();
            ((System.ComponentModel.ISupportInitialize)numGoodQty).EndInit();
            ((System.ComponentModel.ISupportInitialize)numInputQty).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvResultList).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpResultInput;
        private Label label2;
        private ComboBox cmbWorkOrder;
        private Label label1;
        private Label label6;
        private NumericUpDown numInputQty;
        private Label label5;
        private TextBox txtLotNo;
        private Label label4;
        private ComboBox cmbEquipment;
        private Label label3;
        private ComboBox cmbProcess;
        private Button btnClearInput;
        private Button btnSaveResult;
        private ComboBox cmbDefectType;
        private Label label8;
        private NumericUpDown numDefectQty;
        private Label label7;
        private NumericUpDown numGoodQty;
        private DataGridView dgvResultList;
    }
}