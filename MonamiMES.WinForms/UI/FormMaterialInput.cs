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
    public partial class FormMaterialInput : Form
    {
        private readonly MaterialInputService _materialInputService;

        public FormMaterialInput()
        {
            InitializeComponent();
            _materialInputService = new MaterialInputService();
        }

        private void FormMaterialInput_Load(object sender, EventArgs e)
        {
            InitWorkOrderComboBox();
            InitItemComboBox();
            LoadInputGrid();
        }

        private void InitWorkOrderComboBox()
        {
            try
            {
                var list = _materialInputService.GetWorkOrderListForCombo();
                cmbWorkOrder.DataSource = list;
                cmbWorkOrder.DisplayMember = "WorkOrderNo";
                cmbWorkOrder.ValueMember = "WorkOrderId";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "작업지시 목록 조회 중 오류가 발생했습니다.\n" + ex.Message,
                    "조회 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitItemComboBox()
        {
            try
            {
                var list = _materialInputService.GetMaterialListForCombo();
                cmbItem.DataSource = list;
                cmbItem.DisplayMember = "ItemName";
                cmbItem.ValueMember = "ItemId";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "자재 목록 조회 중 오류가 발생했습니다.\n" + ex.Message,
                    "조회 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadInputGrid()
        {
            try
            {
                var list = _materialInputService.GetMaterialInputList();
                dgvInputList.DataSource = list;
                dgvInputList.Columns["InputId"].HeaderText = "번호";
                dgvInputList.Columns["WorkOrderId"].Visible = false;
                dgvInputList.Columns["ItemId"].Visible = false;
                dgvInputList.Columns["InputQty"].HeaderText = "투입수량";
                dgvInputList.Columns["InputDate"].HeaderText = "투입일시";
                dgvInputList.Columns["WorkOrderNo"].HeaderText = "지시번호";
                dgvInputList.Columns["ItemCode"].HeaderText = "품목코드";
                dgvInputList.Columns["ItemName"].HeaderText = "품목명";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "원자재투입 목록 조회 중 오류가 발생했습니다.\n" + ex.Message,
                    "조회 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSaveInput_Click(object sender, EventArgs e)
        {
            var newInput = new MaterialInputDto
            {
                WorkOrderId = cmbWorkOrder.SelectedValue is int workOrderId ? workOrderId : 0,
                ItemId = cmbItem.SelectedValue is int itemId ? itemId : 0,
                InputQty = (int)numInputQty.Value
            };

            try
            {
                _materialInputService.RegisterMaterialInput(newInput);

                MessageBox.Show(
                    "원자재투입이 정상적으로 등록되었습니다.",
                    "등록 완료", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearInputFields();
                LoadInputGrid();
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
                    "원자재투입 등록 중 오류가 발생했습니다.\n" + ex.Message,
                    "등록 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearInput_Click(object sender, EventArgs e)
        {
            ClearInputFields();
        }

        private void ClearInputFields()
        {
            if (cmbWorkOrder.Items.Count > 0) cmbWorkOrder.SelectedIndex = 0;
            if (cmbItem.Items.Count > 0) cmbItem.SelectedIndex = 0;

            numInputQty.Value = 1;
        }

        //사용x
        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}