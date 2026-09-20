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
    public partial class FormWorkOrder : Form
    {
        private readonly WorkOrderMasterService _workOrderMasterService;

        public FormWorkOrder()
        {
            InitializeComponent();
            _workOrderMasterService = new WorkOrderMasterService();
        }

        /// <summary>
        /// 폼이 로드될 때 생산품목 콤보박스를 채우고, 작업지시 목록을 조회하여 그리드에 표시합니다.
        /// </summary>
        private void FormWorkOrder_Load(object sender, EventArgs e)
        {
            InitItemComboBox();
            LoadWorkOrderGrid();
            dtpDueDate.MinDate = DateTime.Today;
        }

        /// <summary>
        /// 생산품목(cmbItem) 콤보박스를 ItemMaster 테이블의 실제 데이터로 채웁니다.
        /// </summary>
        private void InitItemComboBox()
        {
            try
            {
                var itemList = _workOrderMasterService.GetItemListForCombo();

                cmbItem.DataSource = itemList;
                cmbItem.DisplayMember = "ItemName";
                cmbItem.ValueMember = "ItemId";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "품목 목록 조회 중 오류가 발생했습니다.\n" + ex.Message,
                    "조회 오류",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 작업지시 목록을 다시 조회하여 그리드를 새로고침합니다.
        /// </summary>
        private void LoadWorkOrderGrid()
        {
            try
            {
                var list = _workOrderMasterService.GetWorkOrderList();
                dgvWorkOrderList.DataSource = list;
                dgvWorkOrderList.Columns["WorkOrderId"].HeaderText = "번호";
                dgvWorkOrderList.Columns["WorkOrderNo"].HeaderText = "지시번호";
                dgvWorkOrderList.Columns["ItemId"].Visible = false;
                dgvWorkOrderList.Columns["OrderQty"].HeaderText = "지시수량";
                dgvWorkOrderList.Columns["OrderStatus"].HeaderText = "작지상태";
                dgvWorkOrderList.Columns["DueDate"].HeaderText = "납기일자";
                dgvWorkOrderList.Columns["CreatedDate"].HeaderText = "등록일시";
                dgvWorkOrderList.Columns["ItemCode"].HeaderText = "품목코드";
                dgvWorkOrderList.Columns["ItemName"].HeaderText = "품목명";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "작업지시 목록 조회 중 오류가 발생했습니다.\n" + ex.Message,
                    "조회 오류",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 입력값을 검증 후 신규 작업지시를 등록하고, 성공하면 입력란을 초기화하고 그리드를 새로고침합니다.
        /// </summary>
        private void btnSaveWorkOrder_Click(object sender, EventArgs e)
        {
            var newWorkOrder = new WorkOrderMasterDto
            {
                WorkOrderNo = txtWorkOrderNo.Text.Trim(),
                ItemId = cmbItem.SelectedValue is int selectedId ? selectedId : 0,
                OrderQty = (int)numOrderQty.Value,
                DueDate = dtpDueDate.Value.Date
            };

            try
            {
                _workOrderMasterService.RegisterWorkOrder(newWorkOrder);

                MessageBox.Show(
                    "작업지시가 정상적으로 등록되었습니다.",
                    "등록 완료",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ClearInputFields();
                LoadWorkOrderGrid();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "입력값 확인",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "작업지시 등록 중 오류가 발생했습니다.\n" + ex.Message,
                    "등록 오류",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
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
            txtWorkOrderNo.Clear();

            if (cmbItem.Items.Count > 0)
            {
                cmbItem.SelectedIndex = 0;
            }

            numOrderQty.Value = 1;
            dtpDueDate.Value = DateTime.Today;
            txtWorkOrderNo.Focus();
        }

        /// <summary>
        /// '진행 시작' 버튼 클릭 시, 그리드에서 선택한 작업지시의 상태를 PROGRESS(진행)로 변경합니다.
        /// </summary>
        private void btnStartProgress_Click(object sender, EventArgs e)
        {
            ChangeSelectedOrderStatus("PROGRESS");
        }

        /// <summary>
        /// '완료 처리' 버튼 클릭 시, 그리드에서 선택한 작업지시의 상태를 DONE(완료)으로 변경합니다.
        /// </summary>
        private void btnComplete_Click(object sender, EventArgs e)
        {
            ChangeSelectedOrderStatus("DONE");
        }

        /// <summary>
        /// '취소 처리' 버튼 클릭 시, 그리드에서 선택한 작업지시의 상태를 CANCEL(취소)로 변경합니다.
        /// </summary>
        private void btnCancel_Click(object sender, EventArgs e)
        {
            ChangeSelectedOrderStatus("CANCEL");
        }

        /// <summary>
        /// 그리드에서 현재 선택된 행의 작업지시 상태를 지정된 값으로 변경하는 공통 메서드입니다.
        /// </summary>
        /// <param name="newStatus">변경하고자 하는 새로운 상태값</param>
        private void ChangeSelectedOrderStatus(string newStatus)
        {
            // 1. 그리드에서 선택된 행이 있는지 확인
            if (dgvWorkOrderList.CurrentRow == null || dgvWorkOrderList.CurrentRow.DataBoundItem == null)
            {
                MessageBox.Show(
                    "상태를 변경할 작업지시를 목록에서 먼저 선택해주세요.",
                    "선택 필요",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // 2. 선택된 행의 데이터를 WorkOrderMasterDto로 꺼내기
            var selectedWorkOrder = (WorkOrderMasterDto)dgvWorkOrderList.CurrentRow.DataBoundItem;

            try
            {
                _workOrderMasterService.ChangeOrderStatus(selectedWorkOrder, newStatus);

                MessageBox.Show(
                    "작업지시 상태가 정상적으로 변경되었습니다.",
                    "변경 완료",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadWorkOrderGrid();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "상태 변경 확인",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "작업지시 상태 변경 중 오류가 발생했습니다.\n" + ex.Message,
                    "변경 오류",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void dgvWorkOrderList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}