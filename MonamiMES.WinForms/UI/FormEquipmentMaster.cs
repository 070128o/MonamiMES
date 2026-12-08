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
    public partial class FormEquipmentMaster : Form
    {
        private readonly EquipmentMasterService _equipmentMasterService;
        private int _editingEquipmentId;      // 0이면 신규 등록 모드, 0보다 크면 수정 모드
        private int _editingProcessId;   // 수정 대상 설비의 현재 소속공정 (콤보에 없는 비활성 공정일 때 유지용)
        private bool _isBindingGrid;  // 목록 로드 중 자동 선택으로 수정 모드가 켜지는 것을 막는 플래그
        private EquipmentMasterDto? _originalRow;   // 수정 모드에서 불러온 원본 값 (변경 여부 비교용)

        public FormEquipmentMaster()
        {
            InitializeComponent();
            dgvEquipmentList.SelectionChanged += dgvEquipmentList_SelectionChanged;
            _equipmentMasterService = new EquipmentMasterService();
        }

        /// <summary>
        /// 폼이 로드될 때 소속공정 콤보박스를 DB 데이터로 채우고, 설비 목록을 조회하여 그리드에 표시합니다.
        /// </summary>
        private void FormEquipmentMaster_Load(object sender, EventArgs e)
        {
            InitProcessComboBox();
            LoadEquipmentGrid();
        }

        /// <summary>
        /// 소속공정(cmbProcess) 콤보박스를 ProcessMaster 테이블의 실제 데이터로 채웁니다.
        /// DisplayMember는 화면에 보여줄 텍스트, ValueMember는 실제로 선택되는 값(PK)입니다.
        /// ex) 화면에는 "사출1공정"이 보이지만, 실제 선택값은 ProcessId(숫자)입니다.
        /// </summary>
        private void InitProcessComboBox()
        {
            try
            {
                var processList = _equipmentMasterService.GetProcessListForCombo();

                cmbProcess.DataSource = processList;
                cmbProcess.DisplayMember = "ProcessName";
                cmbProcess.ValueMember = "ProcessId";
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
        /// 설비 목록을 다시 조회하여 그리드를 새로고침합니다.
        /// </summary>
        private void LoadEquipmentGrid()
        {
            _isBindingGrid = true;
            try
            {
                LoadEquipmentGridCore();
                dgvEquipmentList.ClearSelection();
            }
            finally
            {
                _isBindingGrid = false;
            }
        }

        private void LoadEquipmentGridCore()
        {
            try
            {
                var list = _equipmentMasterService.GetEquipmentMasterList();
                dgvEquipmentList.DataSource = list;
                dgvEquipmentList.Columns["EquipmentId"].HeaderText = "번호";
                dgvEquipmentList.Columns["EquipmentCode"].HeaderText = "설비코드";
                dgvEquipmentList.Columns["EquipmentName"].HeaderText = "설비명";
                dgvEquipmentList.Columns["ProcessId"].Visible = false;
                dgvEquipmentList.Columns["UseYn"].HeaderText = "사용여부";
                dgvEquipmentList.Columns["CreatedDate"].HeaderText = "등록일시";
                dgvEquipmentList.Columns["ProcessName"].HeaderText = "소속공정";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "설비 목록 조회 중 오류가 발생했습니다.\n" + ex.Message,
                    "조회 오류",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 입력값을 검증 후 저장하고, 성공하면 입력란을 초기화하고 그리드를 새로고침합니다.
        /// </summary>
        private void btnSaveEquipment_Click(object sender, EventArgs e)
        {
            bool isEdit = _editingEquipmentId > 0;

            var newEquipment = new EquipmentMasterDto
            {
                EquipmentId = _editingEquipmentId,
                EquipmentCode = txtEquipmentCode.Text.Trim(),
                EquipmentName = txtEquipmentName.Text.Trim(),
                ProcessId = cmbProcess.SelectedValue is int selectedId ? selectedId : _editingProcessId,
                UseYn = chkUseYn.Checked ? "Y" : "N"
            };

            // 수정 모드에서 아무 값도 바꾸지 않았다면 저장하지 않고 안내
            if (isEdit && _originalRow != null &&
                newEquipment.EquipmentName == _originalRow.EquipmentName &&
                newEquipment.ProcessId == _originalRow.ProcessId &&
                newEquipment.UseYn == _originalRow.UseYn)
            {
                MessageBox.Show(
                    "수정된 데이터가 없습니다.",
                    "변경 없음",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            // 사용 안 함으로 바꾸면 목록에서 사라지므로 한 번 더 확인
            if (isEdit && newEquipment.UseYn == "N" &&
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
                    _equipmentMasterService.UpdateEquipmentMaster(newEquipment);
                }
                else
                {
                    _equipmentMasterService.RegisterEquipmentMaster(newEquipment);
                }

                MessageBox.Show(
                    isEdit ? "설비가 정상적으로 수정되었습니다." : "설비가 정상적으로 등록되었습니다.",
                    "저장 완료",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ClearInputFields();
                LoadEquipmentGrid();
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
                    (isEdit ? "설비 수정" : "설비 등록") + " 중 오류가 발생했습니다.\n" + ex.Message,
                    "저장 오류",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 목록에서 행을 선택(클릭/방향키)하면 입력란에 값을 채우고 수정 모드로 전환합니다.
        /// 목록 로드 직후의 자동 선택은 무시합니다.
        /// </summary>
        private void dgvEquipmentList_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isBindingGrid || dgvEquipmentList.SelectedRows.Count == 0)
            {
                return;
            }

            if (dgvEquipmentList.SelectedRows[0].DataBoundItem is not EquipmentMasterDto row)
            {
                return;
            }

            _editingEquipmentId = row.EquipmentId;
            _originalRow = row;
            _editingProcessId = row.ProcessId;
            txtEquipmentCode.Text = row.EquipmentCode;
            txtEquipmentCode.ReadOnly = true;   // 설비코드는 수정 불가
            txtEquipmentName.Text = row.EquipmentName;
            cmbProcess.SelectedValue = row.ProcessId;
            chkUseYn.Checked = row.UseYn == "Y";
            btnSaveEquipment.Text = "수정 저장";
        }

        /// <summary>
        /// 입력란을 모두 비웁니다.
        /// </summary>
        private void btnClearInput_Click(object sender, EventArgs e)
        {
            ClearInputFields();
            dgvEquipmentList.ClearSelection();
        }

        /// <summary>
        /// 입력 컨트롤들을 기본값으로 초기화하는 공통 메서드입니다.
        /// </summary>
        private void ClearInputFields()
        {
            _editingEquipmentId = 0;
            _originalRow = null;
            txtEquipmentCode.ReadOnly = false;
            _editingProcessId = 0;
            btnSaveEquipment.Text = "저장";

            txtEquipmentCode.Clear();
            txtEquipmentName.Clear();

            if (cmbProcess.Items.Count > 0)
            {
                cmbProcess.SelectedIndex = 0;
            }

            chkUseYn.Checked = true;
            txtEquipmentCode.Focus();
        }

        // 아래 2개는 디자이너에서 실수로 생성된 빈 이벤트 핸들러입니다.
        // Designer.cs와 연결되어 있으므로 삭제하지 말고 이대로 비워두세요.

        private void txtEquipmentName_TextChanged(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }
    }
}