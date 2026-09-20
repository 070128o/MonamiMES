using MonamiMes.WinForms.Models;
using MonamiMes.WinForms.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System;
using System.Windows.Forms;

namespace MonamiMes.WinForms.UI
{
    public partial class FormAssemblyResult : Form
    {
        private readonly AssemblyResultService _assemblyResultService;

        public FormAssemblyResult()
        {
            InitializeComponent();
            _assemblyResultService = new AssemblyResultService();
        }

        private void FormAssemblyResult_Load(object sender, EventArgs e)
        {
            InitWorkOrderComboBox();
            InitProcessComboBox();
            InitEquipmentComboBox();
            InitDefectTypeComboBox();
            LoadResultGrid();
        }

        private void InitWorkOrderComboBox()
        {
            try
            {
                var list = _assemblyResultService.GetWorkOrderListForCombo();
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

        private void InitProcessComboBox()
        {
            try
            {
                var list = _assemblyResultService.GetProcessListForCombo();
                cmbProcess.DataSource = list;
                cmbProcess.DisplayMember = "ProcessName";
                cmbProcess.ValueMember = "ProcessId";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "공정 목록 조회 중 오류가 발생했습니다.\n" + ex.Message,
                    "조회 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitEquipmentComboBox()
        {
            try
            {
                var list = _assemblyResultService.GetEquipmentListForCombo();
                cmbEquipment.DataSource = list;
                cmbEquipment.DisplayMember = "EquipmentName";
                cmbEquipment.ValueMember = "EquipmentId";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "설비 목록 조회 중 오류가 발생했습니다.\n" + ex.Message,
                    "조회 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitDefectTypeComboBox()
        {
            try
            {
                var list = _assemblyResultService.GetDefectTypeListForCombo();
                cmbDefectType.DataSource = list;
                cmbDefectType.DisplayMember = "DefectName";
                cmbDefectType.ValueMember = "DefectTypeId";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "불량유형 목록 조회 중 오류가 발생했습니다.\n" + ex.Message,
                    "조회 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 조립/검사 실적 목록을 다시 조회하여 그리드를 새로고침합니다.
        /// </summary>
        private void LoadResultGrid()
        {
            try
            {
                var list = _assemblyResultService.GetAssemblyResultList();
                dgvResultList.DataSource = list;
                dgvResultList.Columns["ResultId"].HeaderText = "번호";
                dgvResultList.Columns["WorkOrderId"].Visible = false;
                dgvResultList.Columns["ProcessId"].Visible = false;
                dgvResultList.Columns["EquipmentId"].Visible = false;
                dgvResultList.Columns["LotId"].Visible = false;
                dgvResultList.Columns["InputQty"].HeaderText = "투입수량";
                dgvResultList.Columns["InspectQty"].HeaderText = "검사수량";
                dgvResultList.Columns["GoodQty"].HeaderText = "양품수량";
                dgvResultList.Columns["DefectQty"].HeaderText = "불량수량";
                dgvResultList.Columns["DefectTypeId"].Visible = false;
                dgvResultList.Columns["ResultDate"].HeaderText = "실적일시";
                dgvResultList.Columns["WorkOrderNo"].HeaderText = "지시번호";
                dgvResultList.Columns["ProcessName"].HeaderText = "공정명";
                dgvResultList.Columns["EquipmentName"].HeaderText = "설비명";
                dgvResultList.Columns["LotNo"].HeaderText = "LOT번호";
                dgvResultList.Columns["DefectName"].HeaderText = "불량유형";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "조립/검사 실적 목록 조회 중 오류가 발생했습니다.\n" + ex.Message,
                    "조회 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 입력값을 검증 후 LOT 생성과 조립/검사 실적 등록을 함께 처리하고,
        /// 성공하면 입력란을 초기화하고 그리드를 새로고침합니다.
        /// </summary>

        private void btnSaveResult_Click(object sender, EventArgs e)
        {
            var newLot = new LotMasterDto
            {
                LotNo = txtLotNo.Text.Trim(),
                ItemId = cmbWorkOrder.SelectedItem is WorkOrderMasterDto selectedWorkOrder
                   ? selectedWorkOrder.ItemId
                   : 0
            };

            var newResult = new AssemblyResultDto
            {
                WorkOrderId = cmbWorkOrder.SelectedValue is int workOrderId ? workOrderId : 0,
                ProcessId = cmbProcess.SelectedValue is int processId ? processId : 0,
                EquipmentId = cmbEquipment.SelectedValue is int equipmentId ? equipmentId : 0,
                InputQty = (int)numInputQty.Value,
                InspectQty = (int)numInspectQty.Value,
                GoodQty = (int)numGoodQty.Value,
                DefectQty = (int)numDefectQty.Value,
                DefectTypeId = (int)numDefectQty.Value > 0 && cmbDefectType.SelectedValue is int defectTypeId
                    ? defectTypeId
                    : (int?)null
            };

            try
            {
                _assemblyResultService.RegisterAssemblyResult(newLot, newResult);

                MessageBox.Show(
                    "조립/검사 실적이 정상적으로 등록되었습니다.",
                    "등록 완료", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearInputFields();
                LoadResultGrid();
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
                    "조립/검사 실적 등록 중 오류가 발생했습니다.\n" + ex.Message,
                    "등록 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 입력란을 모두 비웁니다.
        /// </summary>
        private void btnClearInput_Click(object sender, EventArgs e)
        {
            ClearInputFields();
        }

        /// <summary>
        /// 입력 컨트롤들을 기본값으로 초기화하는 공통 메서드입니다.
        /// </summary>
        private void ClearInputFields()
        {
            if (cmbWorkOrder.Items.Count > 0) cmbWorkOrder.SelectedIndex = 0;
            if (cmbProcess.Items.Count > 0) cmbProcess.SelectedIndex = 0;
            if (cmbEquipment.Items.Count > 0) cmbEquipment.SelectedIndex = 0;
            if (cmbDefectType.Items.Count > 0) cmbDefectType.SelectedIndex = 0;

            txtLotNo.Clear();
            numInputQty.Value = 1;
            numInspectQty.Value = 0;
            numGoodQty.Value = 0;
            numDefectQty.Value = 0;
            txtLotNo.Focus();
        }


        //아래 3개는 WinForm배치중 실수로 만들어짐

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
