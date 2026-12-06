namespace MonamiMes.WinForms.UI
{
    partial class FormItemBOM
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
            grpBomInput = new GroupBox();
            btnClearInput = new Button();
            btnSaveBom = new Button();
            chkUseYn = new CheckBox();
            txtRequiredQty = new TextBox();
            cmbChildItem = new ComboBox();
            cmbParentItem = new ComboBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            dgvBomList = new DataGridView();
            grpBomInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBomList).BeginInit();
            SuspendLayout();
            // 
            // grpBomInput
            // 
            grpBomInput.Controls.Add(btnClearInput);
            grpBomInput.Controls.Add(btnSaveBom);
            grpBomInput.Controls.Add(chkUseYn);
            grpBomInput.Controls.Add(txtRequiredQty);
            grpBomInput.Controls.Add(cmbChildItem);
            grpBomInput.Controls.Add(cmbParentItem);
            grpBomInput.Controls.Add(label3);
            grpBomInput.Controls.Add(label2);
            grpBomInput.Controls.Add(label1);
            grpBomInput.Dock = DockStyle.Top;
            grpBomInput.Location = new Point(0, 0);
            grpBomInput.Name = "grpBomInput";
            grpBomInput.Size = new Size(984, 150);
            grpBomInput.TabIndex = 0;
            grpBomInput.TabStop = false;
            grpBomInput.Text = "BOM 입력";
            // 
            // btnClearInput
            // 
            btnClearInput.Location = new Point(853, 110);
            btnClearInput.Name = "btnClearInput";
            btnClearInput.Size = new Size(75, 23);
            btnClearInput.TabIndex = 7;
            btnClearInput.Text = "초기화";
            btnClearInput.UseVisualStyleBackColor = true;
            btnClearInput.Click += btnClearInput_Click;
            // 
            // btnSaveBom
            // 
            btnSaveBom.Location = new Point(853, 81);
            btnSaveBom.Name = "btnSaveBom";
            btnSaveBom.Size = new Size(75, 23);
            btnSaveBom.TabIndex = 6;
            btnSaveBom.Text = "등록";
            btnSaveBom.UseVisualStyleBackColor = true;
            btnSaveBom.Click += btnSaveBom_Click;
            // 
            // chkUseYn
            // 
            chkUseYn.AutoSize = true;
            chkUseYn.Checked = true;
            chkUseYn.CheckState = CheckState.Checked;
            chkUseYn.Location = new Point(404, 81);
            chkUseYn.Name = "chkUseYn";
            chkUseYn.Size = new Size(62, 19);
            chkUseYn.TabIndex = 8;
            chkUseYn.Text = "사용함";
            chkUseYn.UseVisualStyleBackColor = true;
            // 
            // txtRequiredQty
            // 
            txtRequiredQty.Location = new Point(404, 36);
            txtRequiredQty.Name = "txtRequiredQty";
            txtRequiredQty.Size = new Size(100, 23);
            txtRequiredQty.TabIndex = 5;
            // 
            // cmbChildItem
            // 
            cmbChildItem.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbChildItem.FormattingEnabled = true;
            cmbChildItem.Location = new Point(152, 79);
            cmbChildItem.Name = "cmbChildItem";
            cmbChildItem.Size = new Size(121, 23);
            cmbChildItem.TabIndex = 4;
            // 
            // cmbParentItem
            // 
            cmbParentItem.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbParentItem.FormattingEnabled = true;
            cmbParentItem.Location = new Point(152, 36);
            cmbParentItem.Name = "cmbParentItem";
            cmbParentItem.Size = new Size(121, 23);
            cmbParentItem.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(355, 39);
            label3.Name = "label3";
            label3.Size = new Size(43, 15);
            label3.TabIndex = 2;
            label3.Text = "소요량";
            label3.Click += label3_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(47, 82);
            label2.Name = "label2";
            label2.Size = new Size(87, 15);
            label2.TabIndex = 1;
            label2.Text = "구성품목(부품)";
            label2.Click += label2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(47, 39);
            label1.Name = "label1";
            label1.Size = new Size(99, 15);
            label1.TabIndex = 0;
            label1.Text = "상위품목(완제품)";
            // 
            // dgvBomList
            // 
            dgvBomList.AllowUserToAddRows = false;
            dgvBomList.AllowUserToDeleteRows = false;
            dgvBomList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBomList.Dock = DockStyle.Fill;
            dgvBomList.Location = new Point(0, 150);
            dgvBomList.MultiSelect = false;
            dgvBomList.Name = "dgvBomList";
            dgvBomList.ReadOnly = true;
            dgvBomList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBomList.Size = new Size(984, 361);
            dgvBomList.TabIndex = 1;
            // 
            // FormItemBOM
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 511);
            Controls.Add(dgvBomList);
            Controls.Add(grpBomInput);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormItemBOM";
            StartPosition = FormStartPosition.CenterParent;
            Text = "BOM(자재명세서) 관리";
            Load += FormItemBOM_Load;
            grpBomInput.ResumeLayout(false);
            grpBomInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBomList).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpBomInput;
        private Label label3;
        private Label label2;
        private Label label1;
        private ComboBox cmbChildItem;
        private ComboBox cmbParentItem;
        private Button btnClearInput;
        private Button btnSaveBom;
        private CheckBox chkUseYn;
        private TextBox txtRequiredQty;
        private DataGridView dgvBomList;
    }
}
