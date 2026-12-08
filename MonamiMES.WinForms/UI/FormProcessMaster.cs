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
    public partial class FormProcessMaster : Form
    {
        private readonly ProcessMasterService _processMasterService;
        private int _editingProcessId;      // 0이면 신규 등록 모드, 0보다 크면 수정 모드
        private bool _isBindingGrid;  // 목록 로드 중 자동 선택으로 수정 모드가 켜지는 것을 막는 플래그
        private ProcessMasterDto? _originalRow;   // 수정 모드에서 불러온 원본 값 (변경 여부 비교용)

        public FormProcessMaster()
        {
            InitializeComponent();
            dgvProcessList.SelectionChanged += dgvProcessList_SelectionChanged;
            _processMasterService = new ProcessMasterService();
        }

        /// <summary>
        /// 폼이 로드될 때 공정구분 콤보박스를 채우고, 공정 목록을 조회하여 그리드에 표시합니다.
        /// </summary>
        private void FormProcessMaster_Load(object sender, EventArgs e)
        {
            InitProcessTypeComboBox();
            LoadProcessGrid();
        }

        /// <summary>
        /// 공정구분(cmbProcessType) 콤보박스에 INJECTION/ASSEMBLY 항목을 한글로 채웁니다. (저장값은 코드)
        /// </summary>
        private void InitProcessTypeComboBox()
        {
            cmbProcessType.DisplayMember = "Name";
            cmbProcessType.ValueMember = "Code";
            cmbProcessType.DataSource = ProcessTypeCode.GetOptions();
            cmbProcessType.SelectedIndex = 0;
        }

        /// <summary>
        /// 공정 목록을 다시 조회하여 그리드를 새로고침합니다.
        /// </summary>
        private void LoadProcessGrid()
        {
            _isBindingGrid = true;
            try
            {
                LoadProcessGridCore();
                dgvProcessList.ClearSelection();
            }
            finally
            {
                _isBindingGrid = false;
            }
        }

        private void LoadProcessGridCore()
        {
            try
            {
                var list = _processMasterService.GetProcessMasterList();
                dgvProcessList.DataSource = list;
                dgvProcessList.Columns["ProcessId"].HeaderText = "번호";
                dgvProcessList.Columns["ProcessCode"].HeaderText = "공정코드";
                dgvProcessList.Columns["ProcessName"].HeaderText = "공정명";
                dgvProcessList.Columns["ProcessType"].Visible = false;
                dgvProcessList.Columns["ProcessTypeName"].HeaderText = "공정구분";
                dgvProcessList.Columns["ProcessTypeName"].DisplayIndex = 3;
                dgvProcessList.Columns["UseYn"].HeaderText = "사용여부";
                dgvProcessList.Columns["CreatedDate"].HeaderText = "등록일시";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "공정 목록 조회 중 오류가 발생했습니다.\n" + ex.Message,
                    "조회 오류",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 입력값을 검증 후 저장하고, 성공하면 입력란을 초기화하고 그리드를 새로고침합니다.
        /// </summary>
        private void btnSaveProcess_Click(object sender, EventArgs e)
        {
            bool isEdit = _editingProcessId > 0;

            var newProcess = new ProcessMasterDto
            {
                ProcessId = _editingProcessId,
                ProcessCode = txtProcessCode.Text.Trim(),
                ProcessName = txtProcessName.Text.Trim(),
                ProcessType = cmbProcessType.SelectedValue as string ?? string.Empty,
                UseYn = chkUseYn.Checked ? "Y" : "N"
            };

            // 수정 모드에서 아무 값도 바꾸지 않았다면 저장하지 않고 안내
            if (isEdit && _originalRow != null &&
                newProcess.ProcessName == _originalRow.ProcessName &&
                newProcess.ProcessType == _originalRow.ProcessType &&
                newProcess.UseYn == _originalRow.UseYn)
            {
                MessageBox.Show(
                    "수정된 데이터가 없습니다.",
                    "변경 없음",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            // 사용 안 함으로 바꾸면 목록에서 사라지므로 한 번 더 확인
            if (isEdit && newProcess.UseYn == "N" &&
                MessageBox.Show(
                    "사용 안 함으로 저장하면 목록에서 사라지며 이 화면에서 되돌릴 수 없습니다.\n계속할까요?",
                    "확인", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                if (isEdit)
                {
                    _processMasterService.UpdateProcessMaster(newProcess);
                }
                else
                {
                    _processMasterService.RegisterProcessMaster(newProcess);
                }

                MessageBox.Show(
                    isEdit ? "공정이 정상적으로 수정되었습니다." : "공정이 정상적으로 등록되었습니다.",
                    "저장 완료",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ClearInputFields();
                LoadProcessGrid();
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
                    (isEdit ? "공정 수정" : "공정 등록") + " 중 오류가 발생했습니다.\n" + ex.Message,
                    "저장 오류",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 목록에서 행을 선택(클릭/방향키)하면 입력란에 값을 채우고 수정 모드로 전환합니다.
        /// 목록 로드 직후의 자동 선택은 무시합니다.
        /// </summary>
        private void dgvProcessList_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isBindingGrid || dgvProcessList.SelectedRows.Count == 0)
            {
                return;
            }

            if (dgvProcessList.SelectedRows[0].DataBoundItem is not ProcessMasterDto row)
            {
                return;
            }

            _editingProcessId = row.ProcessId;
            _originalRow = row;
            txtProcessCode.Text = row.ProcessCode;
            txtProcessCode.ReadOnly = true;   // 공정코드는 수정 불가
            txtProcessName.Text = row.ProcessName;
            cmbProcessType.SelectedValue = row.ProcessType;
            chkUseYn.Checked = row.UseYn == "Y";
            btnSaveProcess.Text = "수정 저장";
        }

        /// <summary>
        /// 입력란을 모두 비웁니다.
        /// </summary>
        private void btnClearInput_Click(object sender, EventArgs e)
        {
            ClearInputFields();
            dgvProcessList.ClearSelection();
        }

        /// <summary>
        /// 입력 컨트롤들을 기본값으로 초기화하는 공통 메서드입니다.
        /// </summary>
        private void ClearInputFields()
        {
            _editingProcessId = 0;
            _originalRow = null;
            txtProcessCode.ReadOnly = false;
            btnSaveProcess.Text = "저장";

            txtProcessCode.Clear();
            txtProcessName.Clear();
            cmbProcessType.SelectedIndex = 0;
            chkUseYn.Checked = true;
            txtProcessCode.Focus();
        }
    }
}
