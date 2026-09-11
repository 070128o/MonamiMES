namespace MonamiMes.WinForms.UI
{
    partial class FormCommonCode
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
            grpCommonCodeInput = new GroupBox();
            btnClearInput = new Button();
            btnSaveCommonCode = new Button();
            chkUseYn = new CheckBox();
            numSortOrder = new NumericUpDown();
            txtCodeName = new TextBox();
            lblSortOrder = new Label();
            lblCodeName = new Label();
            txtDetailCode = new TextBox();
            txtGroupCode = new TextBox();
            lblDetailName = new Label();
            lblGroupCode = new Label();
            dgvCommonCodeList = new DataGridView();
            grpCommonCodeInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numSortOrder).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCommonCodeList).BeginInit();
            SuspendLayout();
            // 
            // grpCommonCodeInput
            // 
            grpCommonCodeInput.Controls.Add(btnClearInput);
            grpCommonCodeInput.Controls.Add(btnSaveCommonCode);
            grpCommonCodeInput.Controls.Add(chkUseYn);
            grpCommonCodeInput.Controls.Add(numSortOrder);
            grpCommonCodeInput.Controls.Add(txtCodeName);
            grpCommonCodeInput.Controls.Add(lblSortOrder);
            grpCommonCodeInput.Controls.Add(lblCodeName);
            grpCommonCodeInput.Controls.Add(txtDetailCode);
            grpCommonCodeInput.Controls.Add(txtGroupCode);
            grpCommonCodeInput.Controls.Add(lblDetailName);
            grpCommonCodeInput.Controls.Add(lblGroupCode);
            grpCommonCodeInput.Dock = DockStyle.Top;
            grpCommonCodeInput.Location = new Point(0, 0);
            grpCommonCodeInput.Name = "grpCommonCodeInput";
            grpCommonCodeInput.Size = new Size(884, 100);
            grpCommonCodeInput.TabIndex = 0;
            grpCommonCodeInput.TabStop = false;
            grpCommonCodeInput.Text = "공통코드 입력";
            grpCommonCodeInput.Enter += grpCommonCodeInput_Enter;
            // 
            // btnClearInput
            // 
            btnClearInput.Location = new Point(738, 71);
            btnClearInput.Name = "btnClearInput";
            btnClearInput.Size = new Size(75, 23);
            btnClearInput.TabIndex = 10;
            btnClearInput.Text = "초기화";
            btnClearInput.UseVisualStyleBackColor = true;
            btnClearInput.Click += btnClearInput_Click;
            // 
            // btnSaveCommonCode
            // 
            btnSaveCommonCode.Location = new Point(738, 47);
            btnSaveCommonCode.Name = "btnSaveCommonCode";
            btnSaveCommonCode.Size = new Size(75, 23);
            btnSaveCommonCode.TabIndex = 9;
            btnSaveCommonCode.Text = "저장";
            btnSaveCommonCode.UseVisualStyleBackColor = true;
            btnSaveCommonCode.Click += btnSaveCommonCode_Click;
            // 
            // chkUseYn
            // 
            chkUseYn.AutoSize = true;
            chkUseYn.Checked = true;
            chkUseYn.CheckState = CheckState.Checked;
            chkUseYn.Location = new Point(526, 22);
            chkUseYn.Name = "chkUseYn";
            chkUseYn.Size = new Size(62, 19);
            chkUseYn.TabIndex = 8;
            chkUseYn.Text = "사용함";
            chkUseYn.UseVisualStyleBackColor = true;
            // 
            // numSortOrder
            // 
            numSortOrder.Location = new Point(324, 54);
            numSortOrder.Maximum = new decimal(new int[] { 999, 0, 0, 0 });
            numSortOrder.Name = "numSortOrder";
            numSortOrder.Size = new Size(120, 23);
            numSortOrder.TabIndex = 7;
            // 
            // txtCodeName
            // 
            txtCodeName.Location = new Point(324, 18);
            txtCodeName.Name = "txtCodeName";
            txtCodeName.Size = new Size(100, 23);
            txtCodeName.TabIndex = 6;
            txtCodeName.TextChanged += TxtCodeName_TextChanged;
            // 
            // lblSortOrder
            // 
            lblSortOrder.AutoSize = true;
            lblSortOrder.Location = new Point(246, 59);
            lblSortOrder.Name = "lblSortOrder";
            lblSortOrder.Size = new Size(55, 15);
            lblSortOrder.TabIndex = 5;
            lblSortOrder.Text = "정렬순서";
            // 
            // lblCodeName
            // 
            lblCodeName.AutoSize = true;
            lblCodeName.Location = new Point(246, 23);
            lblCodeName.Name = "lblCodeName";
            lblCodeName.Size = new Size(43, 15);
            lblCodeName.TabIndex = 4;
            lblCodeName.Text = "코드명";
            // 
            // txtDetailCode
            // 
            txtDetailCode.Location = new Point(79, 59);
            txtDetailCode.Name = "txtDetailCode";
            txtDetailCode.Size = new Size(100, 23);
            txtDetailCode.TabIndex = 3;
            // 
            // txtGroupCode
            // 
            txtGroupCode.Location = new Point(79, 20);
            txtGroupCode.Name = "txtGroupCode";
            txtGroupCode.Size = new Size(100, 23);
            txtGroupCode.TabIndex = 2;
            txtGroupCode.TextChanged += txtGroupCode_TextChanged;
            // 
            // lblDetailName
            // 
            lblDetailName.AutoSize = true;
            lblDetailName.Location = new Point(18, 62);
            lblDetailName.Name = "lblDetailName";
            lblDetailName.Size = new Size(55, 15);
            lblDetailName.TabIndex = 1;
            lblDetailName.Text = "상세코드";
            // 
            // lblGroupCode
            // 
            lblGroupCode.AutoSize = true;
            lblGroupCode.Location = new Point(18, 23);
            lblGroupCode.Name = "lblGroupCode";
            lblGroupCode.Size = new Size(55, 15);
            lblGroupCode.TabIndex = 0;
            lblGroupCode.Text = "그룹코드";
            // 
            // dgvCommonCodeList
            // 
            dgvCommonCodeList.AllowUserToAddRows = false;
            dgvCommonCodeList.AllowUserToDeleteRows = false;
            dgvCommonCodeList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCommonCodeList.Dock = DockStyle.Fill;
            dgvCommonCodeList.Location = new Point(0, 100);
            dgvCommonCodeList.MultiSelect = false;
            dgvCommonCodeList.Name = "dgvCommonCodeList";
            dgvCommonCodeList.ReadOnly = true;
            dgvCommonCodeList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCommonCodeList.Size = new Size(884, 361);
            dgvCommonCodeList.TabIndex = 2;
            dgvCommonCodeList.CellContentClick += dgvCommonCodeList_CellContentClick;
            // 
            // FormCommonCode
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 461);
            Controls.Add(dgvCommonCodeList);
            Controls.Add(grpCommonCodeInput);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormCommonCode";
            StartPosition = FormStartPosition.CenterParent;
            Text = "공통코드 관리";
            Load += FormCommonCode_Load;
            grpCommonCodeInput.ResumeLayout(false);
            grpCommonCodeInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numSortOrder).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCommonCodeList).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpCommonCodeInput;
        private TextBox txtGroupCode;
        private Label lblDetailName;
        private Label lblGroupCode;
        private TextBox txtDetailCode;
        private TextBox txtCodeName;
        private Label lblSortOrder;
        private Label lblCodeName;
        private CheckBox chkUseYn;
        private NumericUpDown numSortOrder;
        private Button btnClearInput;
        private Button btnSaveCommonCode;
        private DataGridView dgvCommonCodeList;
    }
}