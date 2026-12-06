namespace MonamiMes.WinForms.UI
{
    partial class FormLotRegTypeMaster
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
            grpLotRegTypeInput = new GroupBox();
            btnClearInput = new Button();
            btnSaveLotRegType = new Button();
            chkUseYn = new CheckBox();
            txtLotRegTypeName = new TextBox();
            txtLotRegTypeCode = new TextBox();
            label2 = new Label();
            label1 = new Label();
            dgvLotRegTypeList = new DataGridView();
            grpLotRegTypeInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLotRegTypeList).BeginInit();
            SuspendLayout();
            // 
            // grpLotRegTypeInput
            // 
            grpLotRegTypeInput.Controls.Add(btnClearInput);
            grpLotRegTypeInput.Controls.Add(btnSaveLotRegType);
            grpLotRegTypeInput.Controls.Add(chkUseYn);
            grpLotRegTypeInput.Controls.Add(txtLotRegTypeName);
            grpLotRegTypeInput.Controls.Add(txtLotRegTypeCode);
            grpLotRegTypeInput.Controls.Add(label2);
            grpLotRegTypeInput.Controls.Add(label1);
            grpLotRegTypeInput.Dock = DockStyle.Top;
            grpLotRegTypeInput.Location = new Point(0, 0);
            grpLotRegTypeInput.Name = "grpLotRegTypeInput";
            grpLotRegTypeInput.Size = new Size(884, 100);
            grpLotRegTypeInput.TabIndex = 0;
            grpLotRegTypeInput.TabStop = false;
            grpLotRegTypeInput.Text = "LOT등록유형 입력";
            grpLotRegTypeInput.Enter += grpLotRegTypeInput_Enter;
            // 
            // btnClearInput
            // 
            btnClearInput.Location = new Point(762, 66);
            btnClearInput.Name = "btnClearInput";
            btnClearInput.Size = new Size(75, 23);
            btnClearInput.TabIndex = 6;
            btnClearInput.Text = "초기화";
            btnClearInput.UseVisualStyleBackColor = true;
            btnClearInput.Click += btnClearInput_Click;
            // 
            // btnSaveLotRegType
            // 
            btnSaveLotRegType.Location = new Point(762, 37);
            btnSaveLotRegType.Name = "btnSaveLotRegType";
            btnSaveLotRegType.Size = new Size(75, 23);
            btnSaveLotRegType.TabIndex = 5;
            btnSaveLotRegType.Text = "저장";
            btnSaveLotRegType.UseVisualStyleBackColor = true;
            btnSaveLotRegType.Click += btnSaveLotRegType_Click;
            // 
            // chkUseYn
            // 
            chkUseYn.AutoSize = true;
            chkUseYn.Checked = true;
            chkUseYn.CheckState = CheckState.Checked;
            chkUseYn.Location = new Point(293, 24);
            chkUseYn.Name = "chkUseYn";
            chkUseYn.Size = new Size(62, 19);
            chkUseYn.TabIndex = 4;
            chkUseYn.Text = "사용함";
            chkUseYn.UseVisualStyleBackColor = true;
            // 
            // txtLotRegTypeName
            // 
            txtLotRegTypeName.Location = new Point(125, 53);
            txtLotRegTypeName.Name = "txtLotRegTypeName";
            txtLotRegTypeName.Size = new Size(100, 23);
            txtLotRegTypeName.TabIndex = 3;
            // 
            // txtLotRegTypeCode
            // 
            txtLotRegTypeCode.Location = new Point(125, 22);
            txtLotRegTypeCode.Name = "txtLotRegTypeCode";
            txtLotRegTypeCode.Size = new Size(100, 23);
            txtLotRegTypeCode.TabIndex = 2;
            txtLotRegTypeCode.TextChanged += textBox1_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(40, 56);
            label2.Name = "label2";
            label2.Size = new Size(67, 15);
            label2.TabIndex = 1;
            label2.Text = "등록유형명";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(40, 28);
            label1.Name = "label1";
            label1.Size = new Size(79, 15);
            label1.TabIndex = 0;
            label1.Text = "등록유형코드";
            // 
            // dgvLotRegTypeList
            // 
            dgvLotRegTypeList.AllowUserToAddRows = false;
            dgvLotRegTypeList.AllowUserToDeleteRows = false;
            dgvLotRegTypeList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLotRegTypeList.Dock = DockStyle.Fill;
            dgvLotRegTypeList.Location = new Point(0, 100);
            dgvLotRegTypeList.MultiSelect = false;
            dgvLotRegTypeList.Name = "dgvLotRegTypeList";
            dgvLotRegTypeList.ReadOnly = true;
            dgvLotRegTypeList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLotRegTypeList.Size = new Size(884, 361);
            dgvLotRegTypeList.TabIndex = 1;
            // 
            // FormLotRegTypeMaster
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 461);
            Controls.Add(dgvLotRegTypeList);
            Controls.Add(grpLotRegTypeInput);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormLotRegTypeMaster";
            StartPosition = FormStartPosition.CenterParent;
            Text = "LOT등록유형 관리";
            Load += FormLotRegTypeMaster_Load;
            grpLotRegTypeInput.ResumeLayout(false);
            grpLotRegTypeInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLotRegTypeList).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpLotRegTypeInput;
        private Label label2;
        private Label label1;
        private TextBox txtLotRegTypeName;
        private TextBox txtLotRegTypeCode;
        private Button btnClearInput;
        private Button btnSaveLotRegType;
        private CheckBox chkUseYn;
        private DataGridView dgvLotRegTypeList;
    }
}
