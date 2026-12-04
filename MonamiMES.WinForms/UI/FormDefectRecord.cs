using System;
using System.Windows.Forms;
using MonamiMes.WinForms.Models;
using MonamiMes.WinForms.Services;

namespace MonamiMes.WinForms.UI
{
    public partial class FormDefectRecord : Form
    {
        private readonly DefectRecordService _defectRecordService = new DefectRecordService();

        public FormDefectRecord()
        {
            InitializeComponent();
        }

        private void FormDefectRecord_Load(object? sender, EventArgs e)
        {
            cmbWorkOrder.SelectedIndexChanged += (s, args) => LoadDefectTypes();
            LoadWorkOrders();
            LoadGrid();
        }

        private void LoadWorkOrders()
        {
            try
            {
                cmbWorkOrder.DisplayMember = "DisplayName";
                cmbWorkOrder.ValueMember = "WorkOrderId";
                cmbWorkOrder.DataSource = _defectRecordService.GetWorkOrderListForCombo();
                LoadDefectTypes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("대상 목록 조회 중 오류가 발생했습니다.\n" + ex.Message,
                    "조회 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDefectTypes()
        {
            try
            {
                cmbDefectType.DataSource = null;
                if (cmbWorkOrder.SelectedItem is not WorkOrderMasterDto workOrder) return;

                cmbDefectType.DisplayMember = "DefectName";
                cmbDefectType.ValueMember = "DefectTypeId";
                cmbDefectType.DataSource = _defectRecordService.GetDefectTypeListForCombo(workOrder.ProcessType);
            }
            catch (Exception ex)
            {
                MessageBox.Show("불량유형 조회 중 오류가 발생했습니다.\n" + ex.Message,
                    "조회 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadGrid()
        {
            try
            {
                dgvDefectList.DataSource = _defectRecordService.GetDefectRecordList();
                dgvDefectList.Columns["DefectRecordId"]!.HeaderText = "번호";
                dgvDefectList.Columns["WorkOrderId"]!.Visible = false;
                dgvDefectList.Columns["DefectTypeId"]!.Visible = false;
                dgvDefectList.Columns["DefectQty"]!.HeaderText = "불량수량";
                dgvDefectList.Columns["CreatedDate"]!.HeaderText = "등록일시";
                dgvDefectList.Columns["WorkOrderNo"]!.HeaderText = "지시번호";
                dgvDefectList.Columns["DefectName"]!.HeaderText = "불량유형";
            }
            catch (Exception ex)
            {
                MessageBox.Show("불량 이력 조회 중 오류가 발생했습니다.\n" + ex.Message,
                    "조회 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            var record = new DefectRecordDto
            {
                WorkOrderId = cmbWorkOrder.SelectedValue is int workOrderId ? workOrderId : 0,
                DefectTypeId = cmbDefectType.SelectedValue is int defectTypeId ? defectTypeId : 0,
                DefectQty = (int)numDefectQty.Value
            };

            try
            {
                _defectRecordService.RegisterDefect(record);
                MessageBox.Show("불량이 등록되었습니다.",
                    "등록 완료", MessageBoxButtons.OK, MessageBoxIcon.Information);
                numDefectQty.Value = 1;
                LoadWorkOrders();
                LoadGrid();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "입력값 확인", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("불량 등록 중 오류가 발생했습니다.\n" + ex.Message,
                    "등록 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
