namespace MonamiMes.WinForms.UI
{
    partial class FormLotSearch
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
            pnlSearch = new Panel();
            label1 = new Label();
            txtSearchKeyword = new TextBox();
            btnSearch = new Button();
            btnShowAll = new Button();
            dgvLotList = new DataGridView();
            pnlSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLotList).BeginInit();
            SuspendLayout();
            // 
            // pnlSearch
            // 
            pnlSearch.Controls.Add(btnShowAll);
            pnlSearch.Controls.Add(btnSearch);
            pnlSearch.Controls.Add(txtSearchKeyword);
            pnlSearch.Controls.Add(label1);
            pnlSearch.Dock = DockStyle.Top;
            pnlSearch.Location = new Point(0, 0);
            pnlSearch.Name = "pnlSearch";
            pnlSearch.Size = new Size(884, 50);
            pnlSearch.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(34, 27);
            label1.Name = "label1";
            label1.Size = new Size(52, 15);
            label1.TabIndex = 0;
            label1.Text = "LOT번호";
            // 
            // txtSearchKeyword
            // 
            txtSearchKeyword.Location = new Point(92, 24);
            txtSearchKeyword.Name = "txtSearchKeyword";
            txtSearchKeyword.Size = new Size(100, 23);
            txtSearchKeyword.TabIndex = 1;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(678, 24);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(75, 23);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "조회";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnShowAll
            // 
            btnShowAll.Location = new Point(759, 24);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new Size(75, 23);
            btnShowAll.TabIndex = 3;
            btnShowAll.Text = "전체조회";
            btnShowAll.UseVisualStyleBackColor = true;
            btnShowAll.Click += btnShowAll_Click;
            // 
            // dgvLotList
            // 
            dgvLotList.AllowUserToAddRows = false;
            dgvLotList.AllowUserToDeleteRows = false;
            dgvLotList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLotList.Dock = DockStyle.Fill;
            dgvLotList.Location = new Point(0, 50);
            dgvLotList.MultiSelect = false;
            dgvLotList.Name = "dgvLotList";
            dgvLotList.ReadOnly = true;
            dgvLotList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLotList.Size = new Size(884, 411);
            dgvLotList.TabIndex = 1;
            // 
            // FormLotSearch
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 461);
            Controls.Add(dgvLotList);
            Controls.Add(pnlSearch);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormLotSearch";
            StartPosition = FormStartPosition.CenterParent;
            Text = "LOT 조회";
            Load += FormLotSearch_Load;
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLotList).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSearch;
        private Label label1;
        private Button btnShowAll;
        private Button btnSearch;
        private TextBox txtSearchKeyword;
        private DataGridView dgvLotList;
    }
}