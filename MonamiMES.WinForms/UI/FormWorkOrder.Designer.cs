namespace MonamiMes.WinForms.UI
{
    partial class FormWorkOrder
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
            grpWorkOrderInput = new GroupBox();
            btnClearInput = new Button();
            btnSaveWorkOrder = new Button();
            dtpDueDate = new DateTimePicker();
            label4 = new Label();
            numOrderQty = new NumericUpDown();
            label3 = new Label();
            cmbItem = new ComboBox();
            label2 = new Label();
            txtWorkOrderNo = new TextBox();
            label1 = new Label();
            contextMenuStrip1 = new ContextMenuStrip(components);
            pnlStatusButtons = new Panel();
            btnCancel = new Button();
            btnComplete = new Button();
            btnStartProgress = new Button();
            dgvWorkOrderList = new DataGridView();
            grpWorkOrderInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numOrderQty).BeginInit();
            pnlStatusButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvWorkOrderList).BeginInit();
            SuspendLayout();
            // 
            // grpWorkOrderInput
            // 
            grpWorkOrderInput.Controls.Add(btnClearInput);
            grpWorkOrderInput.Controls.Add(btnSaveWorkOrder);
            grpWorkOrderInput.Controls.Add(dtpDueDate);
            grpWorkOrderInput.Controls.Add(label4);
            grpWorkOrderInput.Controls.Add(numOrderQty);
            grpWorkOrderInput.Controls.Add(label3);
            grpWorkOrderInput.Controls.Add(cmbItem);
            grpWorkOrderInput.Controls.Add(label2);
            grpWorkOrderInput.Controls.Add(txtWorkOrderNo);
            grpWorkOrderInput.Controls.Add(label1);
            grpWorkOrderInput.Dock = DockStyle.Top;
            grpWorkOrderInput.Location = new Point(0, 0);
            grpWorkOrderInput.Name = "grpWorkOrderInput";
            grpWorkOrderInput.Size = new Size(984, 100);
            grpWorkOrderInput.TabIndex = 0;
            grpWorkOrderInput.TabStop = false;
            grpWorkOrderInput.Text = "작업지시 등록";
            // 
            // btnClearInput
            // 
            btnClearInput.Location = new Point(851, 65);
            btnClearInput.Name = "btnClearInput";
            btnClearInput.Size = new Size(75, 23);
            btnClearInput.TabIndex = 10;
            btnClearInput.Text = "초기화";
            btnClearInput.UseVisualStyleBackColor = true;
            btnClearInput.Click += btnClearInput_Click;
            // 
            // btnSaveWorkOrder
            // 
            btnSaveWorkOrder.Location = new Point(851, 38);
            btnSaveWorkOrder.Name = "btnSaveWorkOrder";
            btnSaveWorkOrder.Size = new Size(75, 23);
            btnSaveWorkOrder.TabIndex = 9;
            btnSaveWorkOrder.Text = "등록";
            btnSaveWorkOrder.UseVisualStyleBackColor = true;
            btnSaveWorkOrder.Click += btnSaveWorkOrder_Click;
            // 
            // dtpDueDate
            // 
            dtpDueDate.Format = DateTimePickerFormat.Short;
            dtpDueDate.Location = new Point(328, 58);
            dtpDueDate.Name = "dtpDueDate";
            dtpDueDate.Size = new Size(200, 23);
            dtpDueDate.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(258, 64);
            label4.Name = "label4";
            label4.Size = new Size(55, 15);
            label4.TabIndex = 7;
            label4.Text = "납기일자";
            // 
            // numOrderQty
            // 
            numOrderQty.Location = new Point(328, 26);
            numOrderQty.Maximum = new decimal(new int[] { 99999, 0, 0, 0 });
            numOrderQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numOrderQty.Name = "numOrderQty";
            numOrderQty.Size = new Size(120, 23);
            numOrderQty.TabIndex = 6;
            numOrderQty.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(258, 27);
            label3.Name = "label3";
            label3.Size = new Size(55, 15);
            label3.TabIndex = 5;
            label3.Text = "지시수량";
            // 
            // cmbItem
            // 
            cmbItem.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbItem.FormattingEnabled = true;
            cmbItem.Location = new Point(94, 59);
            cmbItem.Name = "cmbItem";
            cmbItem.Size = new Size(121, 23);
            cmbItem.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(34, 62);
            label2.Name = "label2";
            label2.Size = new Size(55, 15);
            label2.TabIndex = 3;
            label2.Text = "생산품목";
            // 
            // txtWorkOrderNo
            // 
            txtWorkOrderNo.Location = new Point(94, 25);
            txtWorkOrderNo.Name = "txtWorkOrderNo";
            txtWorkOrderNo.Size = new Size(100, 23);
            txtWorkOrderNo.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(33, 28);
            label1.Name = "label1";
            label1.Size = new Size(55, 15);
            label1.TabIndex = 0;
            label1.Text = "지시번호";
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // pnlStatusButtons
            // 
            pnlStatusButtons.Controls.Add(btnCancel);
            pnlStatusButtons.Controls.Add(btnComplete);
            pnlStatusButtons.Controls.Add(btnStartProgress);
            pnlStatusButtons.Dock = DockStyle.Top;
            pnlStatusButtons.Location = new Point(0, 100);
            pnlStatusButtons.Name = "pnlStatusButtons";
            pnlStatusButtons.Size = new Size(984, 40);
            pnlStatusButtons.TabIndex = 2;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(897, 6);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 23);
            btnCancel.TabIndex = 2;
            btnCancel.Text = "취소 처리";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnComplete
            // 
            btnComplete.Location = new Point(816, 6);
            btnComplete.Name = "btnComplete";
            btnComplete.Size = new Size(75, 23);
            btnComplete.TabIndex = 1;
            btnComplete.Text = "완료 처리";
            btnComplete.UseVisualStyleBackColor = true;
            btnComplete.Click += btnComplete_Click;
            // 
            // btnStartProgress
            // 
            btnStartProgress.Location = new Point(735, 6);
            btnStartProgress.Name = "btnStartProgress";
            btnStartProgress.Size = new Size(75, 23);
            btnStartProgress.TabIndex = 0;
            btnStartProgress.Text = "진행 시작";
            btnStartProgress.UseVisualStyleBackColor = true;
            btnStartProgress.Click += btnStartProgress_Click;
            // 
            // dgvWorkOrderList
            // 
            dgvWorkOrderList.AllowUserToAddRows = false;
            dgvWorkOrderList.AllowUserToDeleteRows = false;
            dgvWorkOrderList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvWorkOrderList.Dock = DockStyle.Fill;
            dgvWorkOrderList.Location = new Point(0, 140);
            dgvWorkOrderList.MultiSelect = false;
            dgvWorkOrderList.Name = "dgvWorkOrderList";
            dgvWorkOrderList.ReadOnly = true;
            dgvWorkOrderList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvWorkOrderList.Size = new Size(984, 371);
            dgvWorkOrderList.TabIndex = 3;
            dgvWorkOrderList.CellContentClick += dgvWorkOrderList_CellContentClick;
            // 
            // FormWorkOrder
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 511);
            Controls.Add(dgvWorkOrderList);
            Controls.Add(pnlStatusButtons);
            Controls.Add(grpWorkOrderInput);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormWorkOrder";
            StartPosition = FormStartPosition.CenterParent;
            Text = "작업지시 관리";
            Load += FormWorkOrder_Load;
            grpWorkOrderInput.ResumeLayout(false);
            grpWorkOrderInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numOrderQty).EndInit();
            pnlStatusButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvWorkOrderList).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpWorkOrderInput;
        private ComboBox cmbItem;
        private Label label2;
        private TextBox txtWorkOrderNo;
        private Label label1;
        private ContextMenuStrip contextMenuStrip1;
        private NumericUpDown numOrderQty;
        private Label label3;
        private Button btnClearInput;
        private Button btnSaveWorkOrder;
        private DateTimePicker dtpDueDate;
        private Label label4;
        private Panel pnlStatusButtons;
        private Button btnCancel;
        private Button btnComplete;
        private Button btnStartProgress;
        private DataGridView dgvWorkOrderList;
    }
}