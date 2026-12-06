using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MonamiMes.WinForms.Models;
using MonamiMes.WinForms.Services;

namespace MonamiMes.WinForms.UI
{
    public partial class FormSalesOrder : Form
    {
        private readonly SalesOrderMasterService _salesOrderMasterService;

        public FormSalesOrder()
        {
            InitializeComponent();
            _salesOrderMasterService = new SalesOrderMasterService();

            // 수주번호 표시란은 방금 등록한 번호를 보여주는 용도이므로, 새 입력을 시작하면 비웁니다.
            cmbItem.SelectedIndexChanged += (s, args) => txtSoNo.Clear();
            numOrderQty.ValueChanged += (s, args) => txtSoNo.Clear();
            dtpDueDate.ValueChanged += (s, args) => txtSoNo.Clear();
        }

        private void FormSalesOrder_Load(object sender, EventArgs e)
        {
            InitItemComboBox();
            LoadSoGrid();
            dtpDueDate.MinDate = DateTime.Today;
        }

        private void InitItemComboBox()
        {
            try
            {
                var list = _salesOrderMasterService.GetFinishedItemListForCombo();
                cmbItem.DataSource = list;
                cmbItem.DisplayMember = "ItemName";
                cmbItem.ValueMember = "ItemId";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "완제품 목록 조회 중 오류가 발생했습니다.\n" + ex.Message,
                    "조회 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSoGrid()
        {
            try
            {
                var list = _salesOrderMasterService.GetSalesOrderList();
                dgvSoList.DataSource = list;
                dgvSoList.Columns["SoId"].HeaderText = "번호";
                dgvSoList.Columns["SoNo"].HeaderText = "수주번호";
                dgvSoList.Columns["ItemId"].Visible = false;
                dgvSoList.Columns["OrderQty"].HeaderText = "수주수량";
                dgvSoList.Columns["SoStatus"].HeaderText = "수주상태";
                dgvSoList.Columns["DueDate"].HeaderText = "납품예정일";
                dgvSoList.Columns["CreatedDate"].HeaderText = "등록일시";
                dgvSoList.Columns["ItemCode"].HeaderText = "품목코드";
                dgvSoList.Columns["ItemName"].HeaderText = "품목명";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "영업수주 목록 조회 중 오류가 발생했습니다.\n" + ex.Message,
                    "조회 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSaveSo_Click(object sender, EventArgs e)
        {
            var newSo = new SalesOrderMasterDto
            {
                                ItemId = cmbItem.SelectedValue is int itemId ? itemId : 0,
                OrderQty = (int)numOrderQty.Value,
                DueDate = dtpDueDate.Value.Date
            };

            try
            {
                var created = _salesOrderMasterService.RegisterSalesOrder(newSo);

                MessageBox.Show(
                    $"영업수주가 등록되었습니다.\n수주번호: {created.SoNo}\n생성된 작업지시: {created.WorkOrderCount}건",
                    "등록 완료", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearInputFields();

                // 방금 등록한 수주번호를 표시합니다. (입력값을 바꾸면 다음 등록을 위해 다시 비워집니다)
                txtSoNo.Text = created.SoNo;
                LoadSoGrid();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "입력값 확인", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "영업수주 등록 중 오류가 발생했습니다.\n" + ex.Message,
                    "등록 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

         private void ClearInputFields()
        {
            
            if (cmbItem.Items.Count > 0)
            {
                cmbItem.SelectedIndex = 0;
            }

            numOrderQty.Value = 1;
            dtpDueDate.Value = DateTime.Today;
            cmbItem.Focus();
        }
    }
}
