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
    public partial class FormSalesShipping : Form
    {
        private readonly SalesShippingService _salesShippingService;

        public FormSalesShipping()
        {
            InitializeComponent();
            _salesShippingService = new SalesShippingService();
        }

        private void FormSalesShipping_Load(object sender, EventArgs e)
        {
            InitSoComboBox();
            LoadShippingGrid();
        }

        private void InitSoComboBox()
        {
            try
            {
                var list = _salesShippingService.GetWaitingSoListForCombo();
                cmbSo.DisplayMember = "DisplayName";
                cmbSo.ValueMember = "SoId";
                cmbSo.DropDownWidth = 420;
                cmbSo.DataSource = list;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "수주 목록 조회 중 오류가 발생했습니다.\n" + ex.Message,
                    "조회 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadShippingGrid()
        {
            try
            {
                var list = _salesShippingService.GetShippingList();
                dgvShippingList.DataSource = list;
                dgvShippingList.Columns["ShippingId"].HeaderText = "번호";
                dgvShippingList.Columns["SoId"].Visible = false;
                dgvShippingList.Columns["ShippedQty"].HeaderText = "출하수량";
                dgvShippingList.Columns["ShippedDate"].HeaderText = "출하일시";
                dgvShippingList.Columns["SoNo"].HeaderText = "수주번호";
                dgvShippingList.Columns["ItemCode"].HeaderText = "품목코드";
                dgvShippingList.Columns["ItemName"].HeaderText = "품목명";
                dgvShippingList.Columns["OrderQty"].HeaderText = "수주수량";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "영업출하 목록 조회 중 오류가 발생했습니다.\n" + ex.Message,
                    "조회 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSaveShipping_Click(object sender, EventArgs e)
        {
            if (cmbSo.SelectedItem is not SalesOrderMasterDto selectedSo)
            {
                MessageBox.Show(
                    "출하할 수주를 선택해주세요.",
                    "입력값 확인", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var newShipping = new SalesShippingDto
            {
                SoId = selectedSo.SoId,
                ShippedQty = (int)numShippedQty.Value
            };

            try
            {
                int remain = _salesShippingService.RegisterShipping(newShipping);

                MessageBox.Show(
                    $"영업출하가 정상적으로 등록되었습니다.\n수주 잔량: {remain}",
                    "등록 완료", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearInputFields();
                InitSoComboBox();
                LoadShippingGrid();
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
                    "영업출하 등록 중 오류가 발생했습니다.\n" + ex.Message,
                    "등록 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearInput_Click(object sender, EventArgs e)
        {
            ClearInputFields();
        }

        private void ClearInputFields()
        {
            if (cmbSo.Items.Count > 0)
            {
                cmbSo.SelectedIndex = 0;
            }

            numShippedQty.Value = 1;
        }

        //잘못생성
        private void label2_Click(object sender, EventArgs e)
        {

        }

    }
}
