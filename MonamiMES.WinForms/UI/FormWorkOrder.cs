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
                dgvWorkOrderList.DataSource = _workOrderMasterService.GetWorkOrderList();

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
                LoadWorkOrderGrid();
            }
            catch (ArgumentException ex)
            {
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
