namespace MonamiMes.WinForms.UI
{
    partial class FormWorkOrder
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
            pnlStatusButtons = new Panel();
            btnRefresh = new Button();
            btnCancel = new Button();
            dgvWorkOrderList = new DataGridView();
            pnlStatusButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvWorkOrderList).BeginInit();
            SuspendLayout();
            // pnlStatusButtons
            pnlStatusButtons.Controls.Add(btnRefresh);
            pnlStatusButtons.Controls.Add(btnCancel);
            pnlStatusButtons.Dock = DockStyle.Top;
            pnlStatusButtons.Name = "pnlStatusButtons";
            pnlStatusButtons.Size = new Size(984, 40);
            // btnRefresh
            btnRefresh.Location = new Point(12, 8);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(90, 25);
            btnRefresh.Text = "새로고침";
            btnRefresh.Click += btnRefresh_Click;
            // btnCancel
            btnCancel.Location = new Point(108, 8);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(90, 25);
            btnCancel.Text = "취소 처리";
            btnCancel.Click += btnCancel_Click;
            // dgvWorkOrderList
            dgvWorkOrderList.AllowUserToAddRows = false;
            dgvWorkOrderList.AllowUserToDeleteRows = false;
            dgvWorkOrderList.Dock = DockStyle.Fill;
            dgvWorkOrderList.MultiSelect = false;
            dgvWorkOrderList.Name = "dgvWorkOrderList";
            dgvWorkOrderList.ReadOnly = true;
            dgvWorkOrderList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            // FormWorkOrder
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 511);
            Controls.Add(dgvWorkOrderList);
            Controls.Add(pnlStatusButtons);
            Name = "FormWorkOrder";
            Text = "작업지시 관리";
            Load += FormWorkOrder_Load;
            pnlStatusButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvWorkOrderList).EndInit();
            ResumeLayout(false);
        }

        private Panel pnlStatusButtons;
        private Button btnRefresh;
        private Button btnCancel;
        private DataGridView dgvWorkOrderList;
    }
}
