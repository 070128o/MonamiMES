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
    /// PDA 단말기에서 수주 바코드를 스캔하여 출하 처리하는 것을 시뮬레이션하는 화면입니다.
    /// 실제 로직은 기존 SalesShippingService를 그대로 재사용합니다.
    /// </summary>
    public partial class FormPdaShipping : Form
    {
        private readonly SalesShippingService _salesShippingService;

        public FormPdaShipping()
        {
            InitializeComponent();
            _salesShippingService = new SalesShippingService();
        }

        private void FormPdaShipping_Load(object sender, EventArgs e)
        {
            InitSoComboBox();
            LoadGrid();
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

        private void LoadGrid()
        {
            try
            {
                var list = _salesShippingService.GetShippingList();
                dgvPdaShippingList.DataSource = list;
                dgvPdaShippingList.Columns["ShippingId"].HeaderText = "번호";
                dgvPdaShippingList.Columns["SoId"].Visible = false;
                dgvPdaShippingList.Columns["ShippedQty"].HeaderText = "출하수량";
                dgvPdaShippingList.Columns["ShippedDate"].HeaderText = "출하일시";
                dgvPdaShippingList.Columns["SoNo"].HeaderText = "수주번호";
                dgvPdaShippingList.Columns["ItemCode"].HeaderText = "품목코드";
                dgvPdaShippingList.Columns["ItemName"].HeaderText = "품목명";
                dgvPdaShippingList.Columns["OrderQty"].HeaderText = "수주수량";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "출하 목록 조회 중 오류가 발생했습니다.\n" + ex.Message,
                    "조회 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnProcessShipping_Click(object sender, EventArgs e)
        {
            if (cmbSo.SelectedItem is not SalesOrderMasterDto selectedSo)
            {
                MessageBox.Show(
                    "처리할 수주를 스캔(선택)해주세요.",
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
                    $"PDA 출하 처리가 완료되었습니다.\n수주 잔량: {remain}",
                    "처리 완료", MessageBoxButtons.OK, MessageBoxIcon.Information);

                numShippedQty.Value = 1;
                InitSoComboBox();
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
                    "PDA 출하 처리 중 오류가 발생했습니다.\n" + ex.Message,
                    "처리 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //사용x
        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

    }
}
