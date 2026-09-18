namespace MonamiMes.WinForms.UI
{
    partial class FormPdaShipping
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
            grpPdaShipping = new GroupBox();
            label1 = new Label();
            label2 = new Label();
            cmbSo = new ComboBox();
            numShippedQty = new NumericUpDown();
            btnProcessShipping = new Button();
            dgvPdaShippingList = new DataGridView();
            grpPdaShipping.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numShippedQty).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPdaShippingList).BeginInit();
            SuspendLayout();
            // 
            // grpPdaShipping
            // 
            grpPdaShipping.Controls.Add(btnProcessShipping);
            grpPdaShipping.Controls.Add(numShippedQty);
            grpPdaShipping.Controls.Add(cmbSo);
            grpPdaShipping.Controls.Add(label2);
            grpPdaShipping.Controls.Add(label1);
            grpPdaShipping.Dock = DockStyle.Top;
            grpPdaShipping.Location = new Point(0, 0);
            grpPdaShipping.Name = "grpPdaShipping";
            grpPdaShipping.Size = new Size(800, 100);
            grpPdaShipping.TabIndex = 0;
            grpPdaShipping.TabStop = false;
            grpPdaShipping.Text = "출하 스캔 처리";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(35, 30);
            label1.Name = "label1";
            label1.Size = new Size(63, 15);
            label1.TabIndex = 0;
            label1.Text = "수주(스캔)";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(35, 65);
            label2.Name = "label2";
            label2.Size = new Size(55, 15);
            label2.TabIndex = 1;
            label2.Text = "출하수량";
            // 
            // cmbSo
            // 
            cmbSo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSo.FormattingEnabled = true;
            cmbSo.Location = new Point(104, 27);
            cmbSo.Name = "cmbSo";
            cmbSo.Size = new Size(121, 23);
            cmbSo.TabIndex = 2;
            // 
            // numShippedQty
            // 
            numShippedQty.Location = new Point(105, 63);
            numShippedQty.Maximum = new decimal(new int[] { 99999, 0, 0, 0 });
            numShippedQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numShippedQty.Name = "numShippedQty";
            numShippedQty.Size = new Size(120, 23);
            numShippedQty.TabIndex = 3;
            numShippedQty.Value = new decimal(new int[] { 1, 0, 0, 0 });
            numShippedQty.ValueChanged += numericUpDown1_ValueChanged;
            // 
            // btnProcessShipping
            // 
            btnProcessShipping.Location = new Point(701, 64);
            btnProcessShipping.Name = "btnProcessShipping";
            btnProcessShipping.Size = new Size(75, 23);
            btnProcessShipping.TabIndex = 4;
            btnProcessShipping.Text = "출하처리";
            btnProcessShipping.UseVisualStyleBackColor = true;
            btnProcessShipping.Click += btnProcessShipping_Click;
            // 
            // dgvPdaShippingList
            // 
            dgvPdaShippingList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPdaShippingList.Dock = DockStyle.Fill;
            dgvPdaShippingList.Location = new Point(0, 100);
            dgvPdaShippingList.Name = "dgvPdaShippingList";
            dgvPdaShippingList.ReadOnly = true;
            dgvPdaShippingList.Size = new Size(800, 350);
            dgvPdaShippingList.TabIndex = 1;
            // 
            // FormPdaShipping
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvPdaShippingList);
            Controls.Add(grpPdaShipping);
            Name = "FormPdaShipping";
            Text = "PDA 출하 연동";
            Load += FormPdaShipping_Load;
            grpPdaShipping.ResumeLayout(false);
            grpPdaShipping.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numShippedQty).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPdaShippingList).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpPdaShipping;
        private NumericUpDown numShippedQty;
        private ComboBox cmbSo;
        private Label label2;
        private Label label1;
        private Button btnProcessShipping;
        private DataGridView dgvPdaShippingList;
    }
}