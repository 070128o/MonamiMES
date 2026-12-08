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
    public partial class FormDefectTypeMaster : Form
    {
        private readonly DefectTypeMasterService _defectTypeMasterService;
        private int _editingDefectTypeId;      // 0이면 신규 등록 모드, 0보다 크면 수정 모드
        private bool _isBindingGrid;  // 목록 로드 중 자동 선택으로 수정 모드가 켜지는 것을 막는 플래그
        private DefectTypeMasterDto? _originalRow;   // 수정 모드에서 불러온 원본 값 (변경 여부 비교용)

        public FormDefectTypeMaster()
        {
            InitializeComponent();
            dgvDefectTypeList.SelectionChanged += dgvDefectTypeList_SelectionChanged;
            _defectTypeMasterService = new DefectTypeMasterService();
        }

        /// <summary>
        /// 폼이 로드될 때 발생공정구분 콤보박스를 채우고, 불량유형 목록을 조회하여 그리드에 표시합니다.
        /// </summary>
        private void FormDefectTypeMaster_Load(object sender, EventArgs e)
        {
            InitProcessTypeComboBox();
            LoadDefectTypeGrid();
        }

        /// <summary>
        /// 발생공정구분(cmbProcessType) 콤보박스에 INJECTION/ASSEMBLY 항목을 한글로 채웁니다. (저장값은 코드)
        /// </summary>
        private void InitProcessTypeComboBox()
        {
            cmbProcessType.DisplayMember = "Name";
            cmbProcessType.ValueMember = "Code";
            cmbProcessType.DataSource = ProcessTypeCode.GetOptions();
            cmbProcessType.SelectedIndex = 0;
        }

        /// <summary>
        /// 불량유형 목록을 다시 조회하여 그리드를 새로고침합니다.
        /// </summary>
        private void LoadDefectTypeGrid()
        {
            _isBindingGrid = true;
            try
            {
                LoadDefectTypeGridCore();
                dgvDefectTypeList.ClearSelection();
            }
            finally
            {
                _isBindingGrid = false;
            }
        }

        private void LoadDefectTypeGridCore()
        {
            try
            {
                var list = _defectTypeMasterService.GetDefectTypeMasterList();
                dgvDefectTypeList.DataSource = list;
                dgvDefectTypeList.Columns["DefectTypeId"].HeaderText = "번호";
                dgvDefectTypeList.Columns["DefectCode"].HeaderText = "불량코드";
                dgvDefectTypeList.Columns["DefectName"].HeaderText = "불량유형명";
                dgvDefectTypeList.Columns["ProcessType"].Visible = false;
                dgvDefectTypeList.Columns["ProcessTypeName"].HeaderText = "발생공정구분";
                dgvDefectTypeList.Columns["ProcessTypeName"].DisplayIndex = 3;
                dgvDefectTypeList.Columns["UseYn"].HeaderText = "사용여부";
                dgvDefectTypeList.Columns["CreatedDate"].HeaderText = "등록일시";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "불량유형 목록 조회 중 오류가 발생했습니다.\n" + ex.Message,
                    "조회 오류",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 입력값을 검증 후 저장하고, 성공하면 입력란을 초기화하고 그리드를 새로고침합니다.
        /// </summary>
        private void btnSaveDefectType_Click(object sender, EventArgs e)
        {
            bool isEdit = _editingDefectTypeId > 0;

            var newDefectType = new DefectTypeMasterDto
            {
                DefectTypeId = _editingDefectTypeId,
                DefectCode = txtDefectCode.Text.Trim(),
                DefectName = txtDefectName.Text.Trim(),
                ProcessType = cmbProcessType.SelectedValue as string ?? string.Empty,
                UseYn = chkUseYn.Checked ? "Y" : "N"
            };

            // 수정 모드에서 아무 값도 바꾸지 않았다면 저장하지 않고 안내
            if (isEdit && _originalRow != null &&
                newDefectType.DefectName == _originalRow.DefectName &&
                newDefectType.ProcessType == _originalRow.ProcessType &&
                newDefectType.UseYn == _originalRow.UseYn)
            {
                MessageBox.Show(
                    "수정된 데이터가 없습니다.",
                    "변경 없음",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            // 사용 안 함으로 바꾸면 목록에서 사라지므로 한 번 더 확인
            if (isEdit && newDefectType.UseYn == "N" &&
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
                    _defectTypeMasterService.UpdateDefectTypeMaster(newDefectType);
                }
                else
                {
                    _defectTypeMasterService.RegisterDefectTypeMaster(newDefectType);
                }

                MessageBox.Show(
                    isEdit ? "불량유형이 정상적으로 수정되었습니다." : "불량유형이 정상적으로 등록되었습니다.",
                    "저장 완료",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ClearInputFields();
                LoadDefectTypeGrid();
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
                    (isEdit ? "불량유형 수정" : "불량유형 등록") + " 중 오류가 발생했습니다.\n" + ex.Message,
                    "저장 오류",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 목록에서 행을 선택(클릭/방향키)하면 입력란에 값을 채우고 수정 모드로 전환합니다.
        /// 목록 로드 직후의 자동 선택은 무시합니다.
        /// </summary>
        private void dgvDefectTypeList_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isBindingGrid || dgvDefectTypeList.SelectedRows.Count == 0)
            {
                return;
            }

            if (dgvDefectTypeList.SelectedRows[0].DataBoundItem is not DefectTypeMasterDto row)
            {
                return;
            }

            _editingDefectTypeId = row.DefectTypeId;
            _originalRow = row;
            txtDefectCode.Text = row.DefectCode;
            txtDefectCode.ReadOnly = true;    // 불량코드는 수정 불가
            txtDefectName.Text = row.DefectName;
            cmbProcessType.SelectedValue = row.ProcessType;
            chkUseYn.Checked = row.UseYn == "Y";
            btnSaveDefectType.Text = "수정 저장";
        }

        /// <summary>
        /// 입력란을 모두 비웁니다.
        /// </summary>
        private void btnClearInput_Click(object sender, EventArgs e)
        {
            ClearInputFields();
            dgvDefectTypeList.ClearSelection();
        }

        /// <summary>
        /// 입력 컨트롤들을 기본값으로 초기화하는 공통 메서드입니다.
        /// </summary>
        private void ClearInputFields()
        {
            _editingDefectTypeId = 0;
            _originalRow = null;
            txtDefectCode.ReadOnly = false;
            btnSaveDefectType.Text = "저장";

            txtDefectCode.Clear();
            txtDefectName.Clear();
            cmbProcessType.SelectedIndex = 0;
            chkUseYn.Checked = true;
            txtDefectCode.Focus();
        }

        // 아래 2개는 디자이너에서 실수로 생성된 빈 이벤트 핸들러입니다.
        // Designer.cs와 연결되어 있으므로 삭제하지 말고 이대로 비워두세요.

        private void txtDefectName_TextChanged(object sender, EventArgs e)
        {
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }
    }
}
