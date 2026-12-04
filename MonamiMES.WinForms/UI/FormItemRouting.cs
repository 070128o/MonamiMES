using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using MonamiMes.WinForms.Models;
using MonamiMes.WinForms.Services;

namespace MonamiMes.WinForms.UI
{
    public partial class FormItemRouting : Form
    {
        private readonly ItemRoutingService _itemRoutingService = new ItemRoutingService();

        // 화면에서 편집 중인 공정 목록 (저장 버튼을 눌러야 DB에 반영)
        private List<ItemRoutingDto> _steps = new List<ItemRoutingDto>();

        public FormItemRouting()
        {
            InitializeComponent();
        }

        private void FormItemRouting_Load(object? sender, EventArgs e)
        {
            try
            {
                cmbProcess.DisplayMember = "ProcessName";
                cmbProcess.ValueMember = "ProcessId";
                cmbProcess.DataSource = _itemRoutingService.GetProcessListForCombo();

                cmbItem.DisplayMember = "ItemName";
                cmbItem.ValueMember = "ItemId";
                cmbItem.DataSource = _itemRoutingService.GetFinishedItemListForCombo();

                cmbItem.SelectedIndexChanged += cmbItem_SelectedIndexChanged;
                LoadRouting();
            }
            catch (Exception ex)
            {
                MessageBox.Show("화면 초기화 중 오류가 발생했습니다.\n" + ex.Message,
                    "조회 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbItem_SelectedIndexChanged(object? sender, EventArgs e)
        {
            LoadRouting();
        }

        private void LoadRouting()
        {
            try
            {
                _steps = cmbItem.SelectedValue is int itemId
                    ? _itemRoutingService.GetRoutingList(itemId)
                    : new List<ItemRoutingDto>();
                BindGrid(0);
            }
            catch (Exception ex)
            {
                MessageBox.Show("공정순서 조회 중 오류가 발생했습니다.\n" + ex.Message,
                    "조회 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BindGrid(int selectIndex)
        {
            for (int i = 0; i < _steps.Count; i++)
            {
                _steps[i].ProcessSeq = i + 1;
            }

            dgvRouting.DataSource = null;
            dgvRouting.DataSource = _steps.ToList();

            foreach (DataGridViewColumn column in dgvRouting.Columns)
            {
                column.Visible = false;
            }

            ShowColumn("ProcessSeq", "공정순서", 0);
            ShowColumn("ProcessCode", "공정코드", 1);
            ShowColumn("ProcessName", "공정명", 2);
            ShowColumn("ProcessTypeName", "공정구분", 3);

            if (selectIndex >= 0 && selectIndex < dgvRouting.Rows.Count)
            {
                dgvRouting.CurrentCell = dgvRouting.Rows[selectIndex].Cells["ProcessSeq"];
            }
        }

        private void ShowColumn(string name, string header, int displayIndex)
        {
            var column = dgvRouting.Columns[name];
            if (column == null) return;

            column.Visible = true;
            column.HeaderText = header;
            column.DisplayIndex = displayIndex;
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (cmbProcess.SelectedItem is not ProcessMasterDto process) return;

            if (_steps.Any(step => step.ProcessId == process.ProcessId))
            {
                MessageBox.Show("이미 추가된 공정입니다.",
                    "입력값 확인", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _steps.Add(new ItemRoutingDto
            {
                ProcessId = process.ProcessId,
                ProcessCode = process.ProcessCode,
                ProcessName = process.ProcessName,
                ProcessType = process.ProcessType
            });
            BindGrid(_steps.Count - 1);
        }

        private void btnRemove_Click(object? sender, EventArgs e)
        {
            int index = dgvRouting.CurrentRow?.Index ?? -1;
            if (index < 0 || index >= _steps.Count) return;

            _steps.RemoveAt(index);
            BindGrid(Math.Min(index, _steps.Count - 1));
        }

        private void btnUp_Click(object? sender, EventArgs e) => MoveStep(-1);

        private void btnDown_Click(object? sender, EventArgs e) => MoveStep(1);

        private void MoveStep(int offset)
        {
            int index = dgvRouting.CurrentRow?.Index ?? -1;
            int target = index + offset;
            if (index < 0 || index >= _steps.Count || target < 0 || target >= _steps.Count) return;

            (_steps[index], _steps[target]) = (_steps[target], _steps[index]);
            BindGrid(target);
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            try
            {
                int itemId = cmbItem.SelectedValue is int id ? id : 0;
                _itemRoutingService.SaveRouting(itemId, _steps);

                MessageBox.Show("공정순서가 저장되었습니다.",
                    "저장 완료", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRouting();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message,
                    "입력값 확인", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("공정순서 저장 중 오류가 발생했습니다.\n" + ex.Message,
                    "저장 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
