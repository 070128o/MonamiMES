using System;
using System.Windows.Forms;
using MonamiMes.WinForms.Models;
using MonamiMes.WinForms.Services;

namespace MonamiMes.WinForms.UI
{
    public partial class FormWorkOrder : Form
    {
        private readonly WorkOrderMasterService _workOrderMasterService = new WorkOrderMasterService();

        public FormWorkOrder()
        {
            InitializeComponent();
        }

        private void FormWorkOrder_Load(object? sender, EventArgs e)
        {
            LoadWorkOrderGrid();
        }

        private void LoadWorkOrderGrid()
        {
            try
            {
                var list = _workOrderMasterService.GetWorkOrderList();

                // 바인딩을 끊었다가 다시 연결해 이전 행 상태가 남지 않도록 함
                dgvWorkOrderList.DataSource = null;
                dgvWorkOrderList.DataSource = list;

                foreach (DataGridViewColumn column in dgvWorkOrderList.Columns)
                {
                    column.Visible = false;
                }

                string[,] headers =
                {
                    { "WorkOrderNo", "지시번호" }, { "SoNo", "수주번호" }, { "ProcessSeq", "공정순서" },
                    { "ProcessName", "공정명" }, { "ItemName", "품목명" }, { "OrderQty", "지시수량" },
                    { "LotQty", "양품수량" }, { "OrderStatus", "작지상태" }, { "DueDate", "납기일자" },
                    { "CreatedDate", "등록일시" }
                };

                for (int i = 0; i < headers.GetLength(0); i++)
                {
                    var column = dgvWorkOrderList.Columns[headers[i, 0]]!;
                    column.Visible = true;
                    column.HeaderText = headers[i, 1];
                    column.DisplayIndex = i;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("작업지시 목록 조회 중 오류가 발생했습니다.\n" + ex.Message,
                    "조회 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 목록을 다시 조회하고 작업하던 행을 다시 선택
        private void ReloadAndSelect(int workOrderId)
        {
            LoadWorkOrderGrid();

            foreach (DataGridViewRow row in dgvWorkOrderList.Rows)
            {
                if (row.DataBoundItem is WorkOrderMasterDto item && item.WorkOrderId == workOrderId)
                {
                    dgvWorkOrderList.CurrentCell = row.Cells["WorkOrderNo"];
                    break;
                }
            }

            dgvWorkOrderList.Refresh();
        }

        private void btnRefresh_Click(object? sender, EventArgs e)
        {
            LoadWorkOrderGrid();
        }

        private void btnCancel_Click(object? sender, EventArgs e)
        {
            if (dgvWorkOrderList.CurrentRow?.DataBoundItem is not WorkOrderMasterDto selected)
            {
                MessageBox.Show("취소할 작업지시를 선택해주세요.",
                    "선택 필요", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string message = selected.SoId.HasValue
                ? $"수주 {selected.SoNo}와 연결된 모든 작업지시가 함께 취소됩니다. 계속할까요?"
                : "선택한 작업지시를 취소할까요?";

            if (MessageBox.Show(message, "취소 확인", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _workOrderMasterService.CancelWorkOrder(selected);

                // 완료 알림을 띄우기 전에 목록부터 갱신
                ReloadAndSelect(selected.WorkOrderId);
                MessageBox.Show("취소 처리되었습니다.",
                    "취소 완료", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ArgumentException ex)
            {
                // 다른 화면에서 상태가 바뀐 경우를 위해 거부되어도 목록을 갱신
                ReloadAndSelect(selected.WorkOrderId);
                MessageBox.Show(ex.Message, "취소 확인", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("작업지시 취소 중 오류가 발생했습니다.\n" + ex.Message,
                    "변경 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
