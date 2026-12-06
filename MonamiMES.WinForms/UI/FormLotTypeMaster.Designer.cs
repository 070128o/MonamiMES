namespace MonamiMes.WinForms.UI
{
    partial class FormLotTypeMaster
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
            components = new System.ComponentModel.Container();
            grpLotTypeInput = new GroupBox();
            btnClearInput = new Button();
            btnSaveLotType = new Button();
            chkUseYn = new CheckBox();
            txtLotTypeName = new TextBox();
            txtLotTypeCode = new TextBox();
            label2 = new Label();
            label1 = new Label();
            contextMenuStrip1 = new ContextMenuStrip(components);
            sqlCommand1 = new Microsoft.Data.SqlClient.SqlCommand();
            dgvLotTypeList = new DataGridView();
            grpLotTypeInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLotTypeList).BeginInit();
            SuspendLayout();
            // 
            // grpLotTypeInput
            // 
            grpLotTypeInput.Controls.Add(btnClearInput);
            grpLotTypeInput.Controls.Add(btnSaveLotType);
            grpLotTypeInput.Controls.Add(chkUseYn);
            grpLotTypeInput.Controls.Add(txtLotTypeName);
            grpLotTypeInput.Controls.Add(txtLotTypeCode);
            grpLotTypeInput.Controls.Add(label2);
            grpLotTypeInput.Controls.Add(label1);
            grpLotTypeInput.Dock = DockStyle.Top;
            grpLotTypeInput.Location = new Point(0, 0);
            grpLotTypeInput.Name = "grpLotTypeInput";
            grpLotTypeInput.Size = new Size(884, 100);
            grpLotTypeInput.TabIndex = 0;
            grpLotTypeInput.TabStop = false;
            grpLotTypeInput.Text = "LOT유형 입력";
            // 
            // btnClearInput
            // 
            btnClearInput.Location = new Point(750, 69);
            btnClearInput.Name = "btnClearInput";
            btnClearInput.Size = new Size(75, 23);
            btnClearInput.TabIndex = 6;
            btnClearInput.Text = "초기화";
            btnClearInput.UseVisualStyleBackColor = true;
            btnClearInput.Click += btnClearInput_Click;
            // 
            // btnSaveLotType
            // 
            btnSaveLotType.Location = new Point(750, 40);
            btnSaveLotType.Name = "btnSaveLotType";
            btnSaveLotType.Size = new Size(75, 23);
            btnSaveLotType.TabIndex = 5;
            btnSaveLotType.Text = "저장";
            btnSaveLotType.UseVisualStyleBackColor = true;
            btnSaveLotType.Click += btnSaveLotType_Click;
            // 
            // chkUseYn
            // 
            chkUseYn.AutoSize = true;
            chkUseYn.Checked = true;
            chkUseYn.CheckState = CheckState.Checked;
            chkUseYn.Location = new Point(288, 30);
            chkUseYn.Name = "chkUseYn";
            chkUseYn.Size = new Size(62, 19);
            chkUseYn.TabIndex = 4;
            chkUseYn.Text = "사용함";
            chkUseYn.UseVisualStyleBackColor = true;
            // 
            // txtLotTypeName
            // 
            txtLotTypeName.Location = new Point(125, 60);
            txtLotTypeName.Name = "txtLotTypeName";
            txtLotTypeName.Size = new Size(100, 23);
            txtLotTypeName.TabIndex = 3;
            // 
            // txtLotTypeCode
            // 
            txtLotTypeCode.Location = new Point(125, 27);
            txtLotTypeCode.Name = "txtLotTypeCode";
            txtLotTypeCode.Size = new Size(100, 23);
            txtLotTypeCode.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(43, 63);
            label2.Name = "label2";
            label2.Size = new Size(64, 15);
            label2.TabIndex = 1;
            label2.Text = "LOT유형명";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(43, 30);
            label1.Name = "label1";
            label1.Size = new Size(76, 15);
            label1.TabIndex = 0;
            label1.Text = "LOT유형코드";
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // sqlCommand1
            // 
            sqlCommand1.CommandTimeout = 30;
            sqlCommand1.EnableOptimizedParameterBinding = false;
            // 
            // dgvLotTypeList
            // 
            dgvLotTypeList.AllowUserToAddRows = false;
            dgvLotTypeList.AllowUserToDeleteRows = false;
            dgvLotTypeList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLotTypeList.Dock = DockStyle.Fill;
            dgvLotTypeList.Location = new Point(0, 100);
            dgvLotTypeList.MultiSelect = false;
            dgvLotTypeList.Name = "dgvLotTypeList";
            dgvLotTypeList.ReadOnly = true;
            dgvLotTypeList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLotTypeList.Size = new Size(884, 361);
            dgvLotTypeList.TabIndex = 2;
            // 
            // FormLotTypeMaster
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 461);
            Controls.Add(dgvLotTypeList);
            Controls.Add(grpLotTypeInput);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormLotTypeMaster";
            StartPosition = FormStartPosition.CenterParent;
            Text = "LOT유형 관리";
            Load += FormLotTypeMaster_Load;
            grpLotTypeInput.ResumeLayout(false);
            grpLotTypeInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLotTypeList).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpLotTypeInput;
        private TextBox txtLotTypeName;
        private TextBox txtLotTypeCode;
        private Label label2;
        private Label label1;
        private ContextMenuStrip contextMenuStrip1;
        private Button btnClearInput;
        private Button btnSaveLotType;
        private CheckBox chkUseYn;
        private Microsoft.Data.SqlClient.SqlCommand sqlCommand1;
        private DataGridView dgvLotTypeList;
    }
}
