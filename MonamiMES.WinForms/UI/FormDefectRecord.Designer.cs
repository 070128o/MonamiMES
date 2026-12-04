namespace MonamiMes.WinForms.UI
{
    partial class FormDefectRecord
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
            pnlTop = new Panel();
            lblWorkOrder = new Label();
            cmbWorkOrder = new ComboBox();
            lblDefectType = new Label();
            cmbDefectType = new ComboBox();
            lblDefectQty = new Label();
            numDefectQty = new NumericUpDown();
            btnSave = new Button();
            dgvDefectList = new DataGridView();
            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numDefectQty).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDefectList).BeginInit();
            SuspendLayout();
            // pnlTop
            pnlTop.Controls.Add(lblWorkOrder);
            pnlTop.Controls.Add(cmbWorkOrder);
            pnlTop.Controls.Add(lblDefectType);
            pnlTop.Controls.Add(cmbDefectType);
            pnlTop.Controls.Add(lblDefectQty);
            pnlTop.Controls.Add(numDefectQty);
            pnlTop.Controls.Add(btnSave);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(884, 90);
            // lblWorkOrder
            lblWorkOrder.Location = new Point(12, 18);
            lblWorkOrder.Name = "lblWorkOrder";
            lblWorkOrder.Size = new Size(70, 23);
            lblWorkOrder.Text = "실적 대상";
            // cmbWorkOrder
            cmbWorkOrder.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbWorkOrder.Location = new Point(90, 15);
            cmbWorkOrder.Name = "cmbWorkOrder";
            cmbWorkOrder.Size = new Size(420, 23);
            // lblDefectType
            lblDefectType.Location = new Point(12, 53);
            lblDefectType.Name = "lblDefectType";
            lblDefectType.Size = new Size(70, 23);
            lblDefectType.Text = "불량유형";
            // cmbDefectType
            cmbDefectType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDefectType.Location = new Point(90, 50);
            cmbDefectType.Name = "cmbDefectType";
            cmbDefectType.Size = new Size(200, 23);
            // lblDefectQty
            lblDefectQty.Location = new Point(310, 53);
            lblDefectQty.Name = "lblDefectQty";
            lblDefectQty.Size = new Size(70, 23);
            lblDefectQty.Text = "불량수량";
            // numDefectQty
            numDefectQty.Location = new Point(390, 50);
            numDefectQty.Maximum = new decimal(new int[] { 99999, 0, 0, 0 });
            numDefectQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numDefectQty.Name = "numDefectQty";
            numDefectQty.Size = new Size(120, 23);
            numDefectQty.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // btnSave
            btnSave.Location = new Point(530, 49);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(90, 25);
            btnSave.Text = "등록";
            btnSave.Click += btnSave_Click;
            // dgvDefectList
            dgvDefectList.AllowUserToAddRows = false;
            dgvDefectList.AllowUserToDeleteRows = false;
            dgvDefectList.Dock = DockStyle.Fill;
            dgvDefectList.Name = "dgvDefectList";
            dgvDefectList.ReadOnly = true;
            dgvDefectList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            // FormDefectRecord
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 461);
            Controls.Add(dgvDefectList);
            Controls.Add(pnlTop);
            Name = "FormDefectRecord";
            Text = "불량 등록";
            Load += FormDefectRecord_Load;
            pnlTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)numDefectQty).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDefectList).EndInit();
            ResumeLayout(false);
        }

        private Panel pnlTop;
        private Label lblWorkOrder;
        private ComboBox cmbWorkOrder;
        private Label lblDefectType;
        private ComboBox cmbDefectType;
        private Label lblDefectQty;
        private NumericUpDown numDefectQty;
        private Button btnSave;
        private DataGridView dgvDefectList;
    }
}
