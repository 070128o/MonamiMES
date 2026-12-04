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
    /// <summary>
    /// PDA 단말기에서 발주 바코드를 스캔하여 입고 처리하는 것을 시뮬레이션하는 화면입니다.
    /// 실제 로직은 기존 PurchaseReceivingService를 그대로 재사용합니다.
    /// </summary>
    public partial class FormPdaReceiving : Form
    {
        private readonly PurchaseReceivingService _purchaseReceivingService;

        public FormPdaReceiving()
        {
            InitializeComponent();
            _purchaseReceivingService = new PurchaseReceivingService();
        }

        private void FormPdaReceiving_Load(object sender, EventArgs e)
        {
            InitPoComboBox();
            LoadGrid();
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

        private void LoadGrid()
        {
            try
            {
                var list = _purchaseReceivingService.GetReceivingList();
                dgvPdaReceivingList.DataSource = list;
                dgvPdaReceivingList.Columns["ReceivingId"].HeaderText = "번호";
                dgvPdaReceivingList.Columns["PoId"].Visible = false;
                dgvPdaReceivingList.Columns["ReceivedQty"].HeaderText = "입고수량";
                dgvPdaReceivingList.Columns["ReceivedDate"].HeaderText = "입고일시";
                dgvPdaReceivingList.Columns["PoNo"].HeaderText = "발주번호";
                dgvPdaReceivingList.Columns["ItemCode"].HeaderText = "품목코드";
                dgvPdaReceivingList.Columns["ItemName"].HeaderText = "품목명";
                dgvPdaReceivingList.Columns["OrderQty"].HeaderText = "발주수량";
                dgvPdaReceivingList.Columns["LotNo"].HeaderText = "원자재 LOT번호";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "입고 목록 조회 중 오류가 발생했습니다.\n" + ex.Message,
                    "조회 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnProcessReceiving_Click(object sender, EventArgs e)
        {
            if (cmbPo.SelectedItem is not PurchaseOrderMasterDto selectedPo)
            {
                MessageBox.Show(
                    "처리할 발주를 스캔(선택)해주세요.",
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
                    $"PDA 입고 처리가 완료되었습니다.\n원자재 LOT번호: {lotNo}",
                    "처리 완료", MessageBoxButtons.OK, MessageBoxIcon.Information);

                numReceivedQty.Value = 1;
                InitPoComboBox();
                LoadGrid();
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
                    "PDA 입고 처리 중 오류가 발생했습니다.\n" + ex.Message,
                    "처리 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}


