namespace MonamiMes.WinForms.UI
{
    partial class FormAssemblyResult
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
            numGoodQty = new NumericUpDown();
            label4 = new Label();
            numInspectQty = new NumericUpDown();
            cmbEquipment = new ComboBox();
            label10 = new Label();
            label9 = new Label();
            numInputQty = new NumericUpDown();
            cmbDefectType = new ComboBox();
            cmbProcess = new ComboBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            numDefectQty = new NumericUpDown();
            txtLotNo = new TextBox();
            cmbWorkOrder = new ComboBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            dgvResultList = new DataGridView();
            grpResultInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numGoodQty).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numInspectQty).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numInputQty).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDefectQty).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvResultList).BeginInit();
            SuspendLayout();
            // 
            // grpResultInput
            // 
            grpResultInput.Controls.Add(btnClearInput);
            grpResultInput.Controls.Add(btnSaveResult);
            grpResultInput.Controls.Add(numGoodQty);
            grpResultInput.Controls.Add(label4);
            grpResultInput.Controls.Add(numInspectQty);
            grpResultInput.Controls.Add(cmbEquipment);
            grpResultInput.Controls.Add(label10);
            grpResultInput.Controls.Add(label9);
            grpResultInput.Controls.Add(numInputQty);
            grpResultInput.Controls.Add(cmbDefectType);
            grpResultInput.Controls.Add(cmbProcess);
            grpResultInput.Controls.Add(label7);
            grpResultInput.Controls.Add(label6);
            grpResultInput.Controls.Add(label5);
            grpResultInput.Controls.Add(numDefectQty);
            grpResultInput.Controls.Add(txtLotNo);
            grpResultInput.Controls.Add(cmbWorkOrder);
            grpResultInput.Controls.Add(label3);
            grpResultInput.Controls.Add(label2);
            grpResultInput.Controls.Add(label1);
            grpResultInput.Dock = DockStyle.Top;
            grpResultInput.Location = new Point(0, 0);
            grpResultInput.Name = "grpResultInput";
            grpResultInput.Size = new Size(1034, 320);
            grpResultInput.TabIndex = 0;
            grpResultInput.TabStop = false;
            grpResultInput.Text = "조립/검사실적 입력";
            // 
            // btnClearInput
            // 
            btnClearInput.Location = new Point(923, 250);
            btnClearInput.Name = "btnClearInput";
            btnClearInput.Size = new Size(75, 23);
            btnClearInput.TabIndex = 21;
            btnClearInput.Text = "초기화";
            btnClearInput.UseVisualStyleBackColor = true;
            btnClearInput.Click += btnClearInput_Click;
            // 
            // btnSaveResult
            // 
            btnSaveResult.Location = new Point(923, 221);
            btnSaveResult.Name = "btnSaveResult";
            btnSaveResult.Size = new Size(75, 23);
            btnSaveResult.TabIndex = 20;
            btnSaveResult.Text = "저장";
            btnSaveResult.UseVisualStyleBackColor = true;
            btnSaveResult.Click += btnSaveResult_Click;
            // 
            // numGoodQty
            // 
            numGoodQty.Location = new Point(846, 69);
            numGoodQty.Maximum = new decimal(new int[] { 99999, 0, 0, 0 });
            numGoodQty.Name = "numGoodQty";
            numGoodQty.Size = new Size(120, 23);
            numGoodQty.TabIndex = 19;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(785, 71);
            label4.Name = "label4";
            label4.Size = new Size(55, 15);
            label4.TabIndex = 18;
            label4.Text = "양품수량";
            // 
            // numInspectQty
            // 
            numInspectQty.Location = new Point(605, 118);
            numInspectQty.Maximum = new decimal(new int[] { 99999, 0, 0, 0 });
            numInspectQty.Name = "numInspectQty";
            numInspectQty.Size = new Size(120, 23);
            numInspectQty.TabIndex = 17;
            // 
            // cmbEquipment
            // 
            cmbEquipment.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEquipment.FormattingEnabled = true;
            cmbEquipment.Location = new Point(605, 68);
            cmbEquipment.Name = "cmbEquipment";
            cmbEquipment.Size = new Size(121, 23);
            cmbEquipment.TabIndex = 16;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(544, 126);
            label10.Name = "label10";
            label10.Size = new Size(55, 15);
            label10.TabIndex = 15;
            label10.Text = "검사수량";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(544, 71);
            label9.Name = "label9";
            label9.Size = new Size(31, 15);
            label9.TabIndex = 14;
            label9.Text = "설비";
            // 
            // numInputQty
            // 
            numInputQty.Location = new Point(356, 124);
            numInputQty.Maximum = new decimal(new int[] { 99999, 0, 0, 0 });
            numInputQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numInputQty.Name = "numInputQty";
            numInputQty.Size = new Size(120, 23);
            numInputQty.TabIndex = 12;
            numInputQty.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // cmbDefectType
            // 
            cmbDefectType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDefectType.FormattingEnabled = true;
            cmbDefectType.Location = new Point(356, 189);
            cmbDefectType.Name = "cmbDefectType";
            cmbDefectType.Size = new Size(121, 23);
            cmbDefectType.TabIndex = 11;
            // 
            // cmbProcess
            // 
            cmbProcess.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProcess.FormattingEnabled = true;
            cmbProcess.Location = new Point(356, 68);
            cmbProcess.Name = "cmbProcess";
            cmbProcess.Size = new Size(121, 23);
            cmbProcess.TabIndex = 10;
            cmbProcess.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(295, 192);
            label7.Name = "label7";
            label7.Size = new Size(55, 15);
            label7.TabIndex = 9;
            label7.Text = "불량유형";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(295, 126);
            label6.Name = "label6";
            label6.Size = new Size(55, 15);
            label6.TabIndex = 8;
            label6.Text = "투입수량";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(295, 71);
            label5.Name = "label5";
            label5.Size = new Size(31, 15);
            label5.TabIndex = 7;
            label5.Text = "공정";
            // 
            // numDefectQty
            // 
            numDefectQty.Location = new Point(111, 190);
            numDefectQty.Maximum = new decimal(new int[] { 99999, 0, 0, 0 });
            numDefectQty.Name = "numDefectQty";
            numDefectQty.Size = new Size(120, 23);
            numDefectQty.TabIndex = 5;
            // 
            // txtLotNo
            // 
            txtLotNo.Location = new Point(111, 123);
            txtLotNo.Name = "txtLotNo";
            txtLotNo.Size = new Size(100, 23);
            txtLotNo.TabIndex = 4;
            txtLotNo.TextChanged += textBox1_TextChanged;
            // 
            // cmbWorkOrder
            // 
            cmbWorkOrder.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbWorkOrder.FormattingEnabled = true;
            cmbWorkOrder.Location = new Point(111, 68);
            cmbWorkOrder.Name = "cmbWorkOrder";
            cmbWorkOrder.Size = new Size(121, 23);
            cmbWorkOrder.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(50, 192);
            label3.Name = "label3";
            label3.Size = new Size(55, 15);
            label3.TabIndex = 2;
            label3.Text = "불량수량";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(50, 126);
            label2.Name = "label2";
            label2.Size = new Size(52, 15);
            label2.TabIndex = 1;
            label2.Text = "LOT번호";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(50, 71);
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
            dgvResultList.Location = new Point(0, 320);
            dgvResultList.MultiSelect = false;
            dgvResultList.Name = "dgvResultList";
            dgvResultList.ReadOnly = true;
            dgvResultList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvResultList.Size = new Size(1034, 291);
            dgvResultList.TabIndex = 3;
            // 
            // FormAssemblyResult
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1034, 611);
            Controls.Add(dgvResultList);
            Controls.Add(grpResultInput);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormAssemblyResult";
            StartPosition = FormStartPosition.CenterParent;
            Text = "조립/검사실적 등록";
            Load += FormAssemblyResult_Load;
            grpResultInput.ResumeLayout(false);
            grpResultInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numGoodQty).EndInit();
            ((System.ComponentModel.ISupportInitialize)numInspectQty).EndInit();
            ((System.ComponentModel.ISupportInitialize)numInputQty).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDefectQty).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvResultList).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpResultInput;
        private ComboBox cmbWorkOrder;
        private Label label3;
        private Label label2;
        private Label label1;
        private NumericUpDown numDefectQty;
        private TextBox txtLotNo;
        private ComboBox cmbDefectType;
        private ComboBox cmbProcess;
        private Label label7;
        private Label label6;
        private Label label5;
        private NumericUpDown numInputQty;
        private NumericUpDown numGoodQty;
        private Label label4;
        private NumericUpDown numInspectQty;
        private ComboBox cmbEquipment;
        private Label label10;
        private Label label9;
        private Button btnClearInput;
        private Button btnSaveResult;
        private DataGridView dgvResultList;
    }
}