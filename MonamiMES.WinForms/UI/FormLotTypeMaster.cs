using System;
using System.Windows.Forms;
using MonamiMes.WinForms.Models;
using MonamiMes.WinForms.Services;

namespace MonamiMes.WinForms.UI
{
    public partial class FormLotTypeMaster : Form
    {
        private readonly LotTypeMasterService _lotTypeMasterService;
        private int _editingLotTypeId;      // 0이면 신규 등록 모드, 0보다 크면 수정 모드
        private bool _isBindingGrid;  // 목록 로드 중 자동 선택으로 수정 모드가 켜지는 것을 막는 플래그
        private LotTypeMasterDto? _originalRow;   // 수정 모드에서 불러온 원본 값 (변경 여부 비교용)

        public FormLotTypeMaster()
        {
            InitializeComponent();
            dgvLotTypeList.SelectionChanged += dgvLotTypeList_SelectionChanged;
            _lotTypeMasterService = new LotTypeMasterService();
        }

        /// <summary>
        /// 폼이 로드될 때 LOT유형 목록을 조회하여 그리드에 표시합니다.
        /// </summary>
        private void FormLotTypeMaster_Load(object sender, EventArgs e)
        {
            LoadLotTypeGrid();
        }

        /// <summary>
        /// LOT유형 목록을 다시 조회하여 그리드를 새로고침합니다.
        /// </summary>
        private void LoadLotTypeGrid()
        {
            _isBindingGrid = true;
            try
            {
                LoadLotTypeGridCore();
                dgvLotTypeList.ClearSelection();
            }
            finally
            {
                _isBindingGrid = false;
            }
        }

        private void LoadLotTypeGridCore()
        {
            try
            {
                var list = _lotTypeMasterService.GetLotTypeMasterList();
                dgvLotTypeList.DataSource = list;
                dgvLotTypeList.Columns["LotTypeId"].HeaderText = "번호";
                dgvLotTypeList.Columns["LotTypeCode"].HeaderText = "LOT유형코드";
                dgvLotTypeList.Columns["LotTypeName"].HeaderText = "LOT유형명";
                dgvLotTypeList.Columns["UseYn"].HeaderText = "사용여부";
                dgvLotTypeList.Columns["CreatedDate"].HeaderText = "등록일시";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "LOT유형 목록 조회 중 오류가 발생했습니다.\n" + ex.Message,
                    "조회 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 입력값을 검증 후 저장하고, 성공하면 입력란을 초기화하고 그리드를 새로고침합니다.
        /// </summary>
        private void btnSaveLotType_Click(object sender, EventArgs e)
        {
            bool isEdit = _editingLotTypeId > 0;

            var newLotType = new LotTypeMasterDto
            {
                LotTypeId = _editingLotTypeId,
                LotTypeCode = txtLotTypeCode.Text.Trim(),
                LotTypeName = txtLotTypeName.Text.Trim(),
                UseYn = chkUseYn.Checked ? "Y" : "N"
            };

            // 수정 모드에서 아무 값도 바꾸지 않았다면 저장하지 않고 안내
            if (isEdit && _originalRow != null &&
                newLotType.LotTypeName == _originalRow.LotTypeName &&
                newLotType.UseYn == _originalRow.UseYn)
            {
                MessageBox.Show(
                    "수정된 데이터가 없습니다.",
                    "변경 없음",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            // 사용 안 함으로 바꾸면 목록에서 사라지므로 한 번 더 확인
            if (isEdit && newLotType.UseYn == "N" &&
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
                    _lotTypeMasterService.UpdateLotTypeMaster(newLotType);
                }
                else
                {
                    _lotTypeMasterService.RegisterLotTypeMaster(newLotType);
                }

                MessageBox.Show(
                    isEdit ? "LOT유형이 정상적으로 수정되었습니다." : "LOT유형이 정상적으로 등록되었습니다.",
                    "저장 완료", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearInputFields();
                LoadLotTypeGrid();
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
                    (isEdit ? "LOT유형 수정" : "LOT유형 등록") + " 중 오류가 발생했습니다.\n" + ex.Message,
                    "저장 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 목록에서 행을 선택(클릭/방향키)하면 입력란에 값을 채우고 수정 모드로 전환합니다.
        /// 목록 로드 직후의 자동 선택은 무시합니다.
        /// </summary>
        private void dgvLotTypeList_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isBindingGrid || dgvLotTypeList.SelectedRows.Count == 0)
            {
                return;
            }

            if (dgvLotTypeList.SelectedRows[0].DataBoundItem is not LotTypeMasterDto row)
            {
                return;
            }

            _editingLotTypeId = row.LotTypeId;
            _originalRow = row;
            txtLotTypeCode.Text = row.LotTypeCode;
            txtLotTypeCode.ReadOnly = true;   // LOT유형 코드는 수정 불가
            txtLotTypeName.Text = row.LotTypeName;
            chkUseYn.Checked = row.UseYn == "Y";
            btnSaveLotType.Text = "수정 저장";
        }

        /// <summary>
        /// 입력란을 모두 비웁니다.
        /// </summary>
        private void btnClearInput_Click(object sender, EventArgs e)
        {
            ClearInputFields();
            dgvLotTypeList.ClearSelection();
        }

        /// <summary>
        /// 입력 컨트롤들을 기본값으로 초기화하는 공통 메서드입니다.
        /// </summary>
        private void ClearInputFields()
        {
            _editingLotTypeId = 0;
            _originalRow = null;
            txtLotTypeCode.ReadOnly = false;
            btnSaveLotType.Text = "저장";

            txtLotTypeCode.Clear();
            txtLotTypeName.Clear();
            chkUseYn.Checked = true;
            txtLotTypeCode.Focus();
        }
    }
}
