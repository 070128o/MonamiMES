namespace MonamiMes.WinForms.UI
{
    partial class FormDefectTypeMaster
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
            grpDefectTypeInput = new GroupBox();
            btnClearInput = new Button();
            btnSaveDefectType = new Button();
            chkUseYn = new CheckBox();
            cmbProcessType = new ComboBox();
            label3 = new Label();
            txtDefectName = new TextBox();
            label2 = new Label();
            txtDefectCode = new TextBox();
            label1 = new Label();
            dgvDefectTypeList = new DataGridView();
            grpDefectTypeInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDefectTypeList).BeginInit();
            SuspendLayout();
            // 
            // grpDefectTypeInput
            // 
            grpDefectTypeInput.Controls.Add(btnClearInput);
            grpDefectTypeInput.Controls.Add(btnSaveDefectType);
            grpDefectTypeInput.Controls.Add(chkUseYn);
            grpDefectTypeInput.Controls.Add(cmbProcessType);
            grpDefectTypeInput.Controls.Add(label3);
            grpDefectTypeInput.Controls.Add(txtDefectName);
            grpDefectTypeInput.Controls.Add(label2);
            grpDefectTypeInput.Controls.Add(txtDefectCode);
            grpDefectTypeInput.Controls.Add(label1);
            grpDefectTypeInput.Dock = DockStyle.Top;
            grpDefectTypeInput.Location = new Point(0, 0);
            grpDefectTypeInput.Name = "grpDefectTypeInput";
            grpDefectTypeInput.Size = new Size(884, 100);
            grpDefectTypeInput.TabIndex = 0;
            grpDefectTypeInput.TabStop = false;
            grpDefectTypeInput.Text = "불량유형 입력";
            // 
            // btnClearInput
            // 
            btnClearInput.Location = new Point(739, 65);
            btnClearInput.Name = "btnClearInput";
            btnClearInput.Size = new Size(75, 23);
            btnClearInput.TabIndex = 8;
            btnClearInput.Text = "초기화";
            btnClearInput.UseVisualStyleBackColor = true;
            btnClearInput.Click += btnClearInput_Click;
            // 
            // btnSaveDefectType
            // 
            btnSaveDefectType.Location = new Point(739, 36);
            btnSaveDefectType.Name = "btnSaveDefectType";
            btnSaveDefectType.Size = new Size(75, 23);
            btnSaveDefectType.TabIndex = 7;
            btnSaveDefectType.Text = "저장";
            btnSaveDefectType.UseVisualStyleBackColor = true;
            btnSaveDefectType.Click += btnSaveDefectType_Click;
            // 
            // chkUseYn
            // 
            chkUseYn.AutoSize = true;
            chkUseYn.Checked = true;
            chkUseYn.CheckState = CheckState.Checked;
            chkUseYn.Location = new Point(255, 56);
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
            cmbProcessType.Location = new Point(333, 22);
            cmbProcessType.Name = "cmbProcessType";
            cmbProcessType.Size = new Size(121, 23);
            cmbProcessType.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(248, 26);
            label3.Name = "label3";
            label3.Size = new Size(79, 15);
            label3.TabIndex = 4;
            label3.Text = "발생공정구분";
            label3.Click += label3_Click;
            // 
            // txtDefectName
            // 
            txtDefectName.Location = new Point(115, 51);
            txtDefectName.Name = "txtDefectName";
            txtDefectName.Size = new Size(100, 23);
            txtDefectName.TabIndex = 3;
            txtDefectName.TextChanged += txtDefectName_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(40, 54);
            label2.Name = "label2";
            label2.Size = new Size(67, 15);
            label2.TabIndex = 2;
            label2.Text = "불량유형명";
            // 
            // txtDefectCode
            // 
            txtDefectCode.Location = new Point(115, 18);
            txtDefectCode.Name = "txtDefectCode";
            txtDefectCode.Size = new Size(100, 23);
            txtDefectCode.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(40, 26);
            label1.Name = "label1";
            label1.Size = new Size(55, 15);
            label1.TabIndex = 0;
            label1.Text = "불량코드";
            // 
            // dgvDefectTypeList
            // 
            dgvDefectTypeList.AllowUserToAddRows = false;
            dgvDefectTypeList.AllowUserToDeleteRows = false;
            dgvDefectTypeList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDefectTypeList.Dock = DockStyle.Fill;
            dgvDefectTypeList.Location = new Point(0, 100);
            dgvDefectTypeList.MultiSelect = false;
            dgvDefectTypeList.Name = "dgvDefectTypeList";
            dgvDefectTypeList.ReadOnly = true;
            dgvDefectTypeList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDefectTypeList.Size = new Size(884, 361);
            dgvDefectTypeList.TabIndex = 1;
            // 
            // FormDefectTypeMaster
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 461);
            Controls.Add(dgvDefectTypeList);
            Controls.Add(grpDefectTypeInput);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormDefectTypeMaster";
            StartPosition = FormStartPosition.CenterParent;
            Text = "불량유형 관리";
            Load += FormDefectTypeMaster_Load;
            grpDefectTypeInput.ResumeLayout(false);
            grpDefectTypeInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDefectTypeList).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpDefectTypeInput;
        private TextBox txtDefectName;
        private Label label2;
        private TextBox txtDefectCode;
        private Label label1;
        private ComboBox cmbProcessType;
        private Label label3;
        private CheckBox chkUseYn;
        private Button btnClearInput;
        private Button btnSaveDefectType;
        private DataGridView dgvDefectTypeList;
    }
}