using MonamiMes.WinForms.Models;
using MonamiMes.WinForms.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MonamiMes.WinForms.UI
{
    public partial class FormPurchaseReceiving : Form
    {
        private readonly PurchaseReceivingService _purchaseReceivingService;
        public FormPurchaseReceiving()
        {
            InitializeComponent();
            _purchaseReceivingService = new PurchaseReceivingService();
        }

        private void FormPurchaseReceiving_Load(object sender, EventArgs e)
        {
            InitPoComboBox();
            LoadReceivingGrid();
        }

        private void InitPoComboBox()
        {
            try
            {
                var list = _purchaseReceivingService.GetWaitingPoListForCombo();
                cmbPo.DataSource = list;
                cmbPo.DisplayMember = "PoNo";
                cmbPo.ValueMember = "PoId";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "발주 목록 조회 중 오류가 발생했습니다.\n" + ex.Message,
                    "조회 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadReceivingGrid()
        {
            try
            {
                var list = _purchaseReceivingService.GetReceivingList();
                dgvReceivingList.DataSource = list;
                dgvReceivingList.Columns["ReceivingId"].HeaderText = "번호";
                dgvReceivingList.Columns["PoId"].Visible = false;
                dgvReceivingList.Columns["ReceivedQty"].HeaderText = "입고수량";
                dgvReceivingList.Columns["ReceivedDate"].HeaderText = "입고일시";
                dgvReceivingList.Columns["PoNo"].HeaderText = "발주번호";
                dgvReceivingList.Columns["ItemCode"].HeaderText = "품목코드";
                dgvReceivingList.Columns["ItemName"].HeaderText = "품목명";
                dgvReceivingList.Columns["OrderQty"].HeaderText = "발주수량";
                dgvReceivingList.Columns["LotNo"].HeaderText = "원자재 LOT번호";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "구매입고 목록 조회 중 오류가 발생했습니다.\n" + ex.Message,
                    "조회 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSaveReceiving_Click(object sender, EventArgs e)
        {
            // 선택된 발주 객체 전체를 가져와서, 발주수량과 비교 검증에 사용합니다.
            if (cmbPo.SelectedItem is not PurchaseOrderMasterDto selectedPo)
            {
                MessageBox.Show(
                    "입고할 발주를 선택해주세요.",
                    "입력값 확인", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var newReceiving = new PurchaseReceivingDto
            {
                PoId = selectedPo.PoId,
                ReceivedQty = (int)numReceivedQty.Value
            };

            try
            {
                string lotNo = _purchaseReceivingService.RegisterReceiving(selectedPo, newReceiving);

                MessageBox.Show(
                    $"구매입고가 정상적으로 등록되었습니다.\n원자재 LOT번호: {lotNo}",
                    "등록 완료", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearInputFields();
                InitPoComboBox();
                LoadReceivingGrid();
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
                    "구매입고 등록 중 오류가 발생했습니다.\n" + ex.Message,
                    "등록 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearInput_Click(object sender, EventArgs e)
        {
            ClearInputFields();
        }

        private void ClearInputFields()
        {
            if (cmbPo.Items.Count > 0)
            {
                cmbPo.SelectedIndex = 0;
            }

            numReceivedQty.Value = 1;
        }
    }
}



