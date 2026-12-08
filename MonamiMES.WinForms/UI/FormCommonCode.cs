using System;
using System.Windows.Forms;
using MonamiMes.WinForms.Models;
using MonamiMes.WinForms.Services;

namespace MonamiMes.WinForms.UI
{
    public partial class FormCommonCode : Form
    {
        private readonly CommonCodeService _commonCodeService;
        private int _editingCommonCodeId;      // 0이면 신규 등록 모드, 0보다 크면 수정 모드
        private bool _isBindingGrid;  // 목록 로드 중 자동 선택으로 수정 모드가 켜지는 것을 막는 플래그
        private CommonCodeDto? _originalRow;   // 수정 모드에서 불러온 원본 값 (변경 여부 비교용)

        public FormCommonCode()
        {
            InitializeComponent();
            dgvCommonCodeList.SelectionChanged += dgvCommonCodeList_SelectionChanged;
            _commonCodeService = new CommonCodeService();
        }

        /// <summary>
        /// 폼이 로드될 때 공통코드 목록을 조회하여 그리드에 표시합니다.
        /// </summary>
        private void FormCommonCode_Load(object sender, EventArgs e)
        {
            LoadCommonCodeGrid();
        }

        /// <summary>
        /// 공통코드 목록을 다시 조회하여 그리드를 새로고침합니다.
        /// </summary>
        private void LoadCommonCodeGrid()
        {
            _isBindingGrid = true;
            try
            {
                LoadCommonCodeGridCore();
                dgvCommonCodeList.ClearSelection();
            }
            finally
            {
                _isBindingGrid = false;
            }
        }

        private void LoadCommonCodeGridCore()
        {
            try
            {
                var list = _commonCodeService.GetCommonCodeList();
                dgvCommonCodeList.DataSource = list;
                dgvCommonCodeList.Columns["CommonCodeId"].HeaderText = "번호";
                dgvCommonCodeList.Columns["GroupCode"].HeaderText = "그룹코드";
                dgvCommonCodeList.Columns["DetailCode"].HeaderText = "상세코드";
                dgvCommonCodeList.Columns["CodeName"].HeaderText = "코드명";
                dgvCommonCodeList.Columns["SortOrder"].HeaderText = "정렬순서";
                dgvCommonCodeList.Columns["UseYn"].HeaderText = "사용여부";
                dgvCommonCodeList.Columns["CreatedDate"].HeaderText = "등록일시";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "공통코드 목록 조회 중 오류가 발생했습니다.\n" + ex.Message,
                    "조회 오류",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 입력값을 검증 후 저장하고, 성공하면 입력란을 초기화하고 그리드를 새로고침합니다.
        /// </summary>
        private void btnSaveCommonCode_Click(object sender, EventArgs e)
        {
            bool isEdit = _editingCommonCodeId > 0;

            var newCommonCode = new CommonCodeDto
            {
                CommonCodeId = _editingCommonCodeId,
                GroupCode = txtGroupCode.Text.Trim(),
                DetailCode = txtDetailCode.Text.Trim(),
                CodeName = txtCodeName.Text.Trim(),
                SortOrder = (int)numSortOrder.Value,
                UseYn = chkUseYn.Checked ? "Y" : "N"
            };

            // 수정 모드에서 아무 값도 바꾸지 않았다면 저장하지 않고 안내
            if (isEdit && _originalRow != null &&
                newCommonCode.CodeName == _originalRow.CodeName &&
                newCommonCode.SortOrder == _originalRow.SortOrder &&
                newCommonCode.UseYn == _originalRow.UseYn)
            {
                MessageBox.Show(
                    "수정된 데이터가 없습니다.",
                    "변경 없음",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            // 사용 안 함으로 바꾸면 목록에서 사라지므로 한 번 더 확인
            if (isEdit && newCommonCode.UseYn == "N" &&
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
                    _commonCodeService.UpdateCommonCode(newCommonCode);
                }
                else
                {
                    _commonCodeService.RegisterCommonCode(newCommonCode);
                }

                MessageBox.Show(
                    isEdit ? "공통코드가 정상적으로 수정되었습니다." : "공통코드가 정상적으로 등록되었습니다.",
                    "저장 완료",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ClearInputFields();
                LoadCommonCodeGrid();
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
                    (isEdit ? "공통코드 수정" : "공통코드 등록") + " 중 오류가 발생했습니다.\n" + ex.Message,
                    "저장 오류",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 목록에서 행을 선택(클릭/방향키)하면 입력란에 값을 채우고 수정 모드로 전환합니다.
        /// 목록 로드 직후의 자동 선택은 무시합니다.
        /// </summary>
        private void dgvCommonCodeList_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isBindingGrid || dgvCommonCodeList.SelectedRows.Count == 0)
            {
                return;
            }

            if (dgvCommonCodeList.SelectedRows[0].DataBoundItem is not CommonCodeDto row)
            {
                return;
            }

            _editingCommonCodeId = row.CommonCodeId;
            _originalRow = row;
            txtGroupCode.Text = row.GroupCode;
            txtDetailCode.Text = row.DetailCode;
            txtGroupCode.ReadOnly = true;     // 그룹코드 + 상세코드 조합은 수정 불가
            txtDetailCode.ReadOnly = true;
            txtCodeName.Text = row.CodeName;
            numSortOrder.Value = Math.Clamp(row.SortOrder, (int)numSortOrder.Minimum, (int)numSortOrder.Maximum);
            chkUseYn.Checked = row.UseYn == "Y";
            btnSaveCommonCode.Text = "수정 저장";
        }

        /// <summary>
        /// 입력란을 모두 비웁니다.
        /// </summary>
        private void btnClearInput_Click(object sender, EventArgs e)
        {
            ClearInputFields();
            dgvCommonCodeList.ClearSelection();
        }

        /// <summary>
        /// 입력 컨트롤들을 기본값으로 초기화하는 공통 메서드입니다.
        /// </summary>
        private void ClearInputFields()
        {
            _editingCommonCodeId = 0;
            _originalRow = null;
            txtGroupCode.ReadOnly = false;
            txtDetailCode.ReadOnly = false;
            btnSaveCommonCode.Text = "저장";

            txtGroupCode.Clear();
            txtDetailCode.Clear();
            txtCodeName.Clear();
            numSortOrder.Value = 0;
            chkUseYn.Checked = true;
            txtGroupCode.Focus();
        }

        // 아래 3개는 디자이너에서 실수로 생성된 빈 이벤트 핸들러입니다.
        // Designer.cs와 연결되어 있으므로 삭제하지 말고 이대로 비워두세요.

        private void grpCommonCodeInput_Enter(object sender, EventArgs e)
        {
        }

        private void txtGroupCode_TextChanged(object sender, EventArgs e)
        {
        }

        private void dgvCommonCodeList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void TxtCodeName_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
