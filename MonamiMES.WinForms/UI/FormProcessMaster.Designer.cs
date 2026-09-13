namespace MonamiMes.WinForms.UI
{
    partial class FormProcessMaster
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
            grpProcessInput = new GroupBox();
            btnClearInput = new Button();
            btnSaveProcess = new Button();
            chkUseYn = new CheckBox();
            cmbProcessType = new ComboBox();
            label3 = new Label();
            txtProcessName = new TextBox();
            label2 = new Label();
            txtProcessCode = new TextBox();
            label1 = new Label();
            dgvProcessList = new DataGridView();
            grpProcessInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProcessList).BeginInit();
            SuspendLayout();
            // 
            // grpProcessInput
            // 
            grpProcessInput.Controls.Add(btnClearInput);
            grpProcessInput.Controls.Add(btnSaveProcess);
            grpProcessInput.Controls.Add(chkUseYn);
            grpProcessInput.Controls.Add(cmbProcessType);
            grpProcessInput.Controls.Add(label3);
            grpProcessInput.Controls.Add(txtProcessName);
            grpProcessInput.Controls.Add(label2);
            grpProcessInput.Controls.Add(txtProcessCode);
            grpProcessInput.Controls.Add(label1);
            grpProcessInput.Dock = DockStyle.Top;
            grpProcessInput.Location = new Point(0, 0);
            grpProcessInput.Name = "grpProcessInput";
            grpProcessInput.Size = new Size(884, 100);
            grpProcessInput.TabIndex = 0;
            grpProcessInput.TabStop = false;
            grpProcessInput.Text = "공정 입력";
            // 
            // btnClearInput
            // 
            btnClearInput.Location = new Point(742, 61);
            btnClearInput.Name = "btnClearInput";
            btnClearInput.Size = new Size(75, 23);
            btnClearInput.TabIndex = 8;
            btnClearInput.Text = "초기화";
            btnClearInput.UseVisualStyleBackColor = true;
            btnClearInput.Click += btnClearInput_Click;
            // 
            // btnSaveProcess
            // 
            btnSaveProcess.Location = new Point(742, 32);
            btnSaveProcess.Name = "btnSaveProcess";
            btnSaveProcess.Size = new Size(75, 23);
            btnSaveProcess.TabIndex = 7;
            btnSaveProcess.Text = "저장";
            btnSaveProcess.UseVisualStyleBackColor = true;
            btnSaveProcess.Click += btnSaveProcess_Click;
            // 
            // chkUseYn
            // 
            chkUseYn.AutoSize = true;
            chkUseYn.Checked = true;
            chkUseYn.CheckState = CheckState.Checked;
            chkUseYn.Location = new Point(264, 59);
            chkUseYn.Name = "chkUseYn";
            chkUseYn.Size = new Size(62, 19);
            chkUseYn.TabIndex = 6;
            chkUseYn.Text = "사용함";
            chkUseYn.UseVisualStyleBackColor = true;
            // 
            // cmbProcessType
            // 
            cmbProcessType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProcessType.FormattingEnabled = true;
            cmbProcessType.Location = new Point(328, 24);
            cmbProcessType.Name = "cmbProcessType";
            cmbProcessType.Size = new Size(121, 23);
            cmbProcessType.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(264, 27);
            label3.Name = "label3";
            label3.Size = new Size(55, 15);
            label3.TabIndex = 4;
            label3.Text = "공정구분";
            // 
            // txtProcessName
            // 
            txtProcessName.Location = new Point(98, 55);
            txtProcessName.Name = "txtProcessName";
            txtProcessName.Size = new Size(100, 23);
            txtProcessName.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(32, 58);
            label2.Name = "label2";
            label2.Size = new Size(43, 15);
            label2.TabIndex = 2;
            label2.Text = "공정명";
            // 
            // txtProcessCode
            // 
            txtProcessCode.Location = new Point(98, 24);
            txtProcessCode.Name = "txtProcessCode";
            txtProcessCode.Size = new Size(100, 23);
            txtProcessCode.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(32, 32);
            label1.Name = "label1";
            label1.Size = new Size(55, 15);
            label1.TabIndex = 0;
            label1.Text = "공정코드";
            // 
            // dgvProcessList
            // 
            dgvProcessList.AllowUserToAddRows = false;
            dgvProcessList.AllowUserToDeleteRows = false;
            dgvProcessList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProcessList.Dock = DockStyle.Fill;
            dgvProcessList.Location = new Point(0, 100);
            dgvProcessList.MultiSelect = false;
            dgvProcessList.Name = "dgvProcessList";
            dgvProcessList.ReadOnly = true;
            dgvProcessList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProcessList.Size = new Size(884, 361);
            dgvProcessList.TabIndex = 1;
            // 
            // FormProcessMaster
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 461);
            Controls.Add(dgvProcessList);
            Controls.Add(grpProcessInput);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormProcessMaster";
            StartPosition = FormStartPosition.CenterParent;
            Text = "공정정보 관리";
            Load += FormProcessMaster_Load;
            grpProcessInput.ResumeLayout(false);
            grpProcessInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProcessList).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpProcessInput;
        private TextBox txtProcessName;
        private Label label2;
        private TextBox txtProcessCode;
        private Label label1;
        private Button btnClearInput;
        private Button btnSaveProcess;
        private CheckBox chkUseYn;
        private ComboBox cmbProcessType;
        private Label label3;
        private DataGridView dgvProcessList;
    }
}