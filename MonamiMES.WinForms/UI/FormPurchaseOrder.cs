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
    public partial class FormPurchaseOrder : Form
    {
        private readonly PurchaseOrderMasterService _purchaseOrderMasterService;

        public FormPurchaseOrder()
        {
            InitializeComponent();
            _purchaseOrderMasterService = new PurchaseOrderMasterService();
        }

        private void FormPurchaseOrder_Load(object sender, EventArgs e)
        {
            InitItemComboBox();
            LoadPoGrid();
            dtpExpectedDate.MinDate = DateTime.Today;
        }

        private void InitItemComboBox()
        {
            try
            {
                var list = _purchaseOrderMasterService.GetRawItemListForCombo();
                cmbItem.DataSource = list;
                cmbItem.DisplayMember = "ItemName";
                cmbItem.ValueMember = "ItemId";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "원자재 목록 조회 중 오류가 발생했습니다.\n" + ex.Message,
                    "조회 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadPoGrid()
        {
            try
            {
                var list = _purchaseOrderMasterService.GetPurchaseOrderList();
                dgvPoList.DataSource = list;
                dgvPoList.Columns["PoId"].HeaderText = "번호";
                dgvPoList.Columns["PoNo"].HeaderText = "발주번호";
                dgvPoList.Columns["ItemId"].Visible = false;
                dgvPoList.Columns["OrderQty"].HeaderText = "발주수량";
                dgvPoList.Columns["PoStatus"].HeaderText = "발주상태";
                dgvPoList.Columns["ExpectedDate"].HeaderText = "입고예정일";
                dgvPoList.Columns["CreatedDate"].HeaderText = "등록일시";
                dgvPoList.Columns["ItemCode"].HeaderText = "품목코드";
                dgvPoList.Columns["ItemName"].HeaderText = "품목명";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "구매발주 목록 조회 중 오류가 발생했습니다.\n" + ex.Message,
                    "조회 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSavePo_Click(object sender, EventArgs e)
        {
            var newPo = new PurchaseOrderMasterDto
            {
                PoNo = txtPoNo.Text.Trim(),
                ItemId = cmbItem.SelectedValue is int itemId ? itemId : 0,
                OrderQty = (int)numOrderQty.Value,
                ExpectedDate = dtpExpectedDate.Value.Date
            };

            try
            {
                _purchaseOrderMasterService.RegisterPurchaseOrder(newPo);

                MessageBox.Show(
                    "구매발주가 정상적으로 등록되었습니다.",
                    "등록 완료", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearInputFields();
                LoadPoGrid();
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
                    "구매발주 등록 중 오류가 발생했습니다.\n" + ex.Message,
                    "등록 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearInput_Click(object sender, EventArgs e)
        {
            ClearInputFields();
        }

        private void ClearInputFields()
        {
            txtPoNo.Clear();

            if (cmbItem.Items.Count > 0)
            {
                cmbItem.SelectedIndex = 0;
            }

            numOrderQty.Value = 1;
            dtpExpectedDate.Value = DateTime.Today;
            txtPoNo.Focus();
        }
    }
}