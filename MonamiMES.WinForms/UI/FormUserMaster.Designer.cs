namespace MonamiMes.WinForms.UI
{
    partial class FormUserMaster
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
            grpUserInput = new GroupBox();
            btnClearInput = new Button();
            btnSaveUser = new Button();
            chkUseYn = new CheckBox();
            txtDepartment = new TextBox();
            label4 = new Label();
            txtPassword = new TextBox();
            label3 = new Label();
            txtUserName = new TextBox();
            label2 = new Label();
            txtLoginId = new TextBox();
            label1 = new Label();
            dgvUserList = new DataGridView();
            grpUserInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUserList).BeginInit();
            SuspendLayout();
            // 
            // grpUserInput
            // 
            grpUserInput.Controls.Add(btnClearInput);
            grpUserInput.Controls.Add(btnSaveUser);
            grpUserInput.Controls.Add(chkUseYn);
            grpUserInput.Controls.Add(txtDepartment);
            grpUserInput.Controls.Add(label4);
            grpUserInput.Controls.Add(txtPassword);
            grpUserInput.Controls.Add(label3);
            grpUserInput.Controls.Add(txtUserName);
            grpUserInput.Controls.Add(label2);
            grpUserInput.Controls.Add(txtLoginId);
            grpUserInput.Controls.Add(label1);
            grpUserInput.Dock = DockStyle.Top;
            grpUserInput.Location = new Point(0, 0);
            grpUserInput.Name = "grpUserInput";
            grpUserInput.Size = new Size(884, 100);
            grpUserInput.TabIndex = 0;
            grpUserInput.TabStop = false;
            grpUserInput.Text = "사용자 입력";
            // 
            // btnClearInput
            // 
            btnClearInput.Location = new Point(751, 67);
            btnClearInput.Name = "btnClearInput";
            btnClearInput.Size = new Size(75, 23);
            btnClearInput.TabIndex = 9;
            btnClearInput.Text = "초기화";
            btnClearInput.UseVisualStyleBackColor = true;
            btnClearInput.Click += btnClearInput_Click;
            // 
            // btnSaveUser
            // 
            btnSaveUser.Location = new Point(751, 38);
            btnSaveUser.Name = "btnSaveUser";
            btnSaveUser.Size = new Size(75, 23);
            btnSaveUser.TabIndex = 8;
            btnSaveUser.Text = "저장";
            btnSaveUser.UseVisualStyleBackColor = true;
            btnSaveUser.Click += btnSaveUser_Click;
            // 
            // chkUseYn
            // 
            chkUseYn.AutoSize = true;
            chkUseYn.Checked = true;
            chkUseYn.CheckState = CheckState.Checked;
            chkUseYn.Location = new Point(470, 28);
            chkUseYn.Name = "chkUseYn";
            chkUseYn.Size = new Size(62, 19);
            chkUseYn.TabIndex = 7;
            chkUseYn.Text = "사용함";
            chkUseYn.UseVisualStyleBackColor = true;
            // 
            // txtDepartment
            // 
            txtDepartment.Location = new Point(318, 60);
            txtDepartment.Name = "txtDepartment";
            txtDepartment.Size = new Size(100, 23);
            txtDepartment.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(257, 64);
            label4.Name = "label4";
            label4.Size = new Size(55, 15);
            label4.TabIndex = 5;
            label4.Text = "소속부서";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(318, 26);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(100, 23);
            txtPassword.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(255, 29);
            label3.Name = "label3";
            label3.Size = new Size(57, 15);
            label3.TabIndex = 1;
            label3.Text = "Password";
            // 
            // txtUserName
            // 
            txtUserName.Location = new Point(100, 60);
            txtUserName.Name = "txtUserName";
            txtUserName.Size = new Size(100, 23);
            txtUserName.TabIndex = 3;
            txtUserName.TextChanged += txtUserName_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(35, 60);
            label2.Name = "label2";
            label2.Size = new Size(55, 15);
            label2.TabIndex = 2;
            label2.Text = "사용자명";
            label2.Click += label2_Click;
            // 
            // txtLoginId
            // 
            txtLoginId.Location = new Point(100, 26);
            txtLoginId.Name = "txtLoginId";
            txtLoginId.Size = new Size(100, 23);
            txtLoginId.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(35, 29);
            label1.Name = "label1";
            label1.Size = new Size(53, 15);
            label1.TabIndex = 0;
            label1.Text = "Login ID";
            // 
            // dgvUserList
            // 
            dgvUserList.AllowUserToAddRows = false;
            dgvUserList.AllowUserToDeleteRows = false;
            dgvUserList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUserList.Dock = DockStyle.Fill;
            dgvUserList.Location = new Point(0, 100);
            dgvUserList.MultiSelect = false;
            dgvUserList.Name = "dgvUserList";
            dgvUserList.ReadOnly = true;
            dgvUserList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUserList.Size = new Size(884, 361);
            dgvUserList.TabIndex = 1;
            // 
            // FormUserMaster
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 461);
            Controls.Add(dgvUserList);
            Controls.Add(grpUserInput);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormUserMaster";
            StartPosition = FormStartPosition.CenterParent;
            Text = "사용자 관리";
            Load += FormUserMaster_Load;
            grpUserInput.ResumeLayout(false);
            grpUserInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUserList).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpUserInput;
        private TextBox txtUserName;
        private Label label2;
        private TextBox txtLoginId;
        private Label label1;
        private TextBox txtPassword;
        private Label label3;
        private Button btnClearInput;
        private Button btnSaveUser;
        private CheckBox chkUseYn;
        private TextBox txtDepartment;
        private Label label4;
        private DataGridView dgvUserList;
    }
}