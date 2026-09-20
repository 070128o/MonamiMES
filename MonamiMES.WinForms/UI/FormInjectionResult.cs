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
    public partial class FormInjectionResult : Form
    {
        private readonly InjectionResultService _injectionResultService;

        public FormInjectionResult()
        {
            InitializeComponent();
            _injectionResultService = new InjectionResultService();
        }

        /// <summary>
        /// 폼이 로드될 때 4개의 콤보박스(작업지시/공정/설비/불량유형)를 채우고,
        /// 사출실적 목록을 조회하여 그리드에 표시합니다.
        /// </summary>
        private void FormInjectionResult_Load(object sender, EventArgs e)
        {
            InitWorkOrderComboBox();
            InitProcessComboBox();
            InitEquipmentComboBox();
            InitDefectTypeComboBox();
            LoadResultGrid();
        }

        /// <summary>
        /// 작업지시(cmbWorkOrder) 콤보박스를 대기/진행 상태의 작업지시 데이터로 채웁니다.
        /// </summary>
        private void InitWorkOrderComboBox()
        {
            try
            {
                var list = _injectionResultService.GetWorkOrderListForCombo();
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

        /// <summary>
        /// 공정(cmbProcess) 콤보박스를 사출공정 데이터로 채웁니다.
        /// </summary>
        private void InitProcessComboBox()
        {
            try
            {
                var list = _injectionResultService.GetProcessListForCombo();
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

        /// <summary>
        /// 설비(cmbEquipment) 콤보박스를 사용 중인 설비 데이터로 채웁니다.
        /// </summary>
        private void InitEquipmentComboBox()
        {
            try
            {
                var list = _injectionResultService.GetEquipmentListForCombo();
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

        /// <summary>
        /// 불량유형(cmbDefectType) 콤보박스를 사출공정 불량유형 데이터로 채웁니다.
        /// </summary>
        private void InitDefectTypeComboBox()
        {
            try
            {
                var list = _injectionResultService.GetDefectTypeListForCombo();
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
        /// 사출실적 목록을 다시 조회하여 그리드를 새로고침합니다.
        /// </summary>
        private void LoadResultGrid()
        {
            try
            {
                var list = _injectionResultService.GetInjectionResultList();
                dgvResultList.DataSource = list;
                dgvResultList.Columns["ResultId"].HeaderText = "번호";
                dgvResultList.Columns["WorkOrderId"].Visible = false;
                dgvResultList.Columns["ProcessId"].Visible = false;
                dgvResultList.Columns["EquipmentId"].Visible = false;
                dgvResultList.Columns["LotId"].Visible = false;
                dgvResultList.Columns["InputQty"].HeaderText = "투입수량";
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
                    "사출실적 목록 조회 중 오류가 발생했습니다.\n" + ex.Message,
                    "조회 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 입력값을 검증 후 LOT 생성과 사출실적 등록을 함께 처리하고,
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

            var newResult = new InjectionResultDto
            {
                WorkOrderId = cmbWorkOrder.SelectedValue is int workOrderId ? workOrderId : 0,
                ProcessId = cmbProcess.SelectedValue is int processId ? processId : 0,
                EquipmentId = cmbEquipment.SelectedValue is int equipmentId ? equipmentId : 0,
                InputQty = (int)numInputQty.Value,
                GoodQty = (int)numGoodQty.Value,
                DefectQty = (int)numDefectQty.Value,
                DefectTypeId = (int)numDefectQty.Value > 0 && cmbDefectType.SelectedValue is int defectTypeId
                    ? defectTypeId
                    : (int?)null
            };

            try
            {
                _injectionResultService.RegisterInjectionResult(newLot, newResult);

                MessageBox.Show(
                    "사출실적이 정상적으로 등록되었습니다.",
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
                    "사출실적 등록 중 오류가 발생했습니다.\n" + ex.Message,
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
            numGoodQty.Value = 0;
            numDefectQty.Value = 0;
            txtLotNo.Focus();
        }

        // 아래 4개는 디자이너에서 실수로 생성된 빈 이벤트 핸들러
        // Designer.cs와 연결되어 있으므로 삭제하지 말고 이대로 비워두세요.

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void label4_Click(object sender, EventArgs e)
        {
        }

        private void label8_Click(object sender, EventArgs e)
        {
        }

        private void cmbDefectType_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
    }
}