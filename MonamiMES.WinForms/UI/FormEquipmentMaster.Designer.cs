namespace MonamiMes.WinForms.UI
{
    partial class FormEquipmentMaster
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
            grpEquipmentInput = new GroupBox();
            btnClearInput = new Button();
            btnSaveEquipment = new Button();
            chkUseYn = new CheckBox();
            cmbProcess = new ComboBox();
            label3 = new Label();
            label2 = new Label();
            txtEquipmentName = new TextBox();
            txtEquipmentCode = new TextBox();
            label1 = new Label();
            dgvEquipmentList = new DataGridView();
            grpEquipmentInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEquipmentList).BeginInit();
            SuspendLayout();
            // 
            // grpEquipmentInput
            // 
            grpEquipmentInput.Controls.Add(btnClearInput);
            grpEquipmentInput.Controls.Add(btnSaveEquipment);
            grpEquipmentInput.Controls.Add(chkUseYn);
            grpEquipmentInput.Controls.Add(cmbProcess);
            grpEquipmentInput.Controls.Add(label3);
            grpEquipmentInput.Controls.Add(label2);
            grpEquipmentInput.Controls.Add(txtEquipmentName);
            grpEquipmentInput.Controls.Add(txtEquipmentCode);
            grpEquipmentInput.Controls.Add(label1);
            grpEquipmentInput.Dock = DockStyle.Top;
            grpEquipmentInput.Location = new Point(0, 0);
            grpEquipmentInput.Name = "grpEquipmentInput";
            grpEquipmentInput.Size = new Size(884, 100);
            grpEquipmentInput.TabIndex = 0;
            grpEquipmentInput.TabStop = false;
            grpEquipmentInput.Text = "설비 입력";
            // 
            // btnClearInput
            // 
            btnClearInput.Location = new Point(729, 65);
            btnClearInput.Name = "btnClearInput";
            btnClearInput.Size = new Size(75, 23);
            btnClearInput.TabIndex = 8;
            btnClearInput.Text = "초기화";
            btnClearInput.UseVisualStyleBackColor = true;
            btnClearInput.Click += btnClearInput_Click;
            // 
            // btnSaveEquipment
            // 
            btnSaveEquipment.Location = new Point(729, 35);
            btnSaveEquipment.Name = "btnSaveEquipment";
            btnSaveEquipment.Size = new Size(75, 23);
            btnSaveEquipment.TabIndex = 7;
            btnSaveEquipment.Text = "저장";
            btnSaveEquipment.UseVisualStyleBackColor = true;
            btnSaveEquipment.Click += btnSaveEquipment_Click;
            // 
            // chkUseYn
            // 
            chkUseYn.AutoSize = true;
            chkUseYn.Checked = true;
            chkUseYn.CheckState = CheckState.Checked;
            chkUseYn.Location = new Point(267, 68);
            chkUseYn.Name = "chkUseYn";
            chkUseYn.Size = new Size(62, 19);
            chkUseYn.TabIndex = 6;
            chkUseYn.Text = "사용함";
            chkUseYn.UseVisualStyleBackColor = true;
            // 
            // cmbProcess
            // 
            cmbProcess.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProcess.FormattingEnabled = true;
            cmbProcess.Location = new Point(328, 26);
            cmbProcess.Name = "cmbProcess";
            cmbProcess.Size = new Size(121, 23);
            cmbProcess.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(267, 29);
            label3.Name = "label3";
            label3.Size = new Size(55, 15);
            label3.TabIndex = 4;
            label3.Text = "소속공정";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(27, 64);
            label2.Name = "label2";
            label2.Size = new Size(43, 15);
            label2.TabIndex = 3;
            label2.Text = "설비명";
            // 
            // txtEquipmentName
            // 
            txtEquipmentName.Location = new Point(87, 64);
            txtEquipmentName.Name = "txtEquipmentName";
            txtEquipmentName.Size = new Size(100, 23);
            txtEquipmentName.TabIndex = 2;
            txtEquipmentName.TextChanged += txtEquipmentName_TextChanged;
            // 
            // txtEquipmentCode
            // 
            txtEquipmentCode.Location = new Point(87, 21);
            txtEquipmentCode.Name = "txtEquipmentCode";
            txtEquipmentCode.Size = new Size(100, 23);
            txtEquipmentCode.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(27, 29);
            label1.Name = "label1";
            label1.Size = new Size(55, 15);
            label1.TabIndex = 0;
            label1.Text = "설비코드";
            label1.Click += label1_Click;
            // 
            // dgvEquipmentList
            // 
            dgvEquipmentList.AllowUserToAddRows = false;
            dgvEquipmentList.AllowUserToDeleteRows = false;
            dgvEquipmentList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEquipmentList.Dock = DockStyle.Fill;
            dgvEquipmentList.Location = new Point(0, 100);
            dgvEquipmentList.MultiSelect = false;
            dgvEquipmentList.Name = "dgvEquipmentList";
            dgvEquipmentList.ReadOnly = true;
            dgvEquipmentList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEquipmentList.Size = new Size(884, 361);
            dgvEquipmentList.TabIndex = 1;
            // 
            // FormEquipmentMaster
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 461);
            Controls.Add(dgvEquipmentList);
            Controls.Add(grpEquipmentInput);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormEquipmentMaster";
            StartPosition = FormStartPosition.CenterParent;
            Text = "설비정보 관리";
            Load += FormEquipmentMaster_Load;
            grpEquipmentInput.ResumeLayout(false);
            grpEquipmentInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEquipmentList).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpEquipmentInput;
        private TextBox txtEquipmentName;
        private TextBox txtEquipmentCode;
        private Label label1;
        private Label label2;
        private CheckBox chkUseYn;
        private ComboBox cmbProcess;
        private Label label3;
        private Button btnClearInput;
        private Button btnSaveEquipment;
        private DataGridView dgvEquipmentList;
    }
}