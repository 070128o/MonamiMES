namespace MonamiMes.WinForms.UI
{
    partial class FormItemRouting
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblItem = new Label();
            cmbItem = new ComboBox();
            lblProcess = new Label();
            cmbProcess = new ComboBox();
            btnAdd = new Button();
            btnRemove = new Button();
            btnUp = new Button();
            btnDown = new Button();
            btnSave = new Button();
            pnlTop = new Panel();
            dgvRouting = new DataGridView();
            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRouting).BeginInit();
            SuspendLayout();
            // lblItem
            lblItem.Location = new Point(12, 18);
            lblItem.Name = "lblItem";
            lblItem.Size = new Size(60, 25);
            lblItem.Text = "완제품";
            // cmbItem
            cmbItem.Location = new Point(80, 15);
            cmbItem.Name = "cmbItem";
            cmbItem.Size = new Size(260, 25);
            cmbItem.DropDownStyle = ComboBoxStyle.DropDownList;
            // lblProcess
            lblProcess.Location = new Point(12, 53);
            lblProcess.Name = "lblProcess";
            lblProcess.Size = new Size(60, 25);
            lblProcess.Text = "공정";
            // cmbProcess
            cmbProcess.Location = new Point(80, 50);
            cmbProcess.Name = "cmbProcess";
            cmbProcess.Size = new Size(260, 25);
            cmbProcess.DropDownStyle = ComboBoxStyle.DropDownList;
            // btnAdd
            btnAdd.Location = new Point(350, 50);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 25);
            btnAdd.Text = "추가";
            btnAdd.Click += btnAdd_Click;
            // btnRemove
            btnRemove.Location = new Point(430, 50);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(75, 25);
            btnRemove.Text = "제외";
            btnRemove.Click += btnRemove_Click;
            // btnUp
            btnUp.Location = new Point(510, 50);
            btnUp.Name = "btnUp";
            btnUp.Size = new Size(75, 25);
            btnUp.Text = "위로";
            btnUp.Click += btnUp_Click;
            // btnDown
            btnDown.Location = new Point(590, 50);
            btnDown.Name = "btnDown";
            btnDown.Size = new Size(75, 25);
            btnDown.Text = "아래로";
            btnDown.Click += btnDown_Click;
            // btnSave
            btnSave.Location = new Point(670, 50);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 25);
            btnSave.Text = "저장";
            btnSave.Click += btnSave_Click;
            // pnlTop
            pnlTop.Controls.Add(lblItem);
            pnlTop.Controls.Add(cmbItem);
            pnlTop.Controls.Add(lblProcess);
            pnlTop.Controls.Add(cmbProcess);
            pnlTop.Controls.Add(btnAdd);
            pnlTop.Controls.Add(btnRemove);
            pnlTop.Controls.Add(btnUp);
            pnlTop.Controls.Add(btnDown);
            pnlTop.Controls.Add(btnSave);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(784, 90);
            // dgvRouting
            dgvRouting.AllowUserToAddRows = false;
            dgvRouting.AllowUserToDeleteRows = false;
            dgvRouting.Dock = DockStyle.Fill;
            dgvRouting.MultiSelect = false;
            dgvRouting.Name = "dgvRouting";
            dgvRouting.ReadOnly = true;
            dgvRouting.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            // FormItemRouting
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 441);
            Controls.Add(dgvRouting);
            Controls.Add(pnlTop);
            Name = "FormItemRouting";
            Text = "품목별 공정순서";
            Load += FormItemRouting_Load;
            pnlTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRouting).EndInit();
            ResumeLayout(false);
        }

        private Label lblItem;
        private ComboBox cmbItem;
        private Label lblProcess;
        private ComboBox cmbProcess;
        private Button btnAdd;
        private Button btnRemove;
        private Button btnUp;
        private Button btnDown;
        private Button btnSave;
        private Panel pnlTop;
        private DataGridView dgvRouting;
    }
}
