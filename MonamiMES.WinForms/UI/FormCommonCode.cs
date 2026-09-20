using System;
using System.Windows.Forms;
using MonamiMes.WinForms.Models;
using MonamiMes.WinForms.Services;

namespace MonamiMes.WinForms.UI
{
    public partial class FormCommonCode : Form
    {
        private readonly CommonCodeService _commonCodeService;

        public FormCommonCode()
        {
            InitializeComponent();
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
            var newCommonCode = new CommonCodeDto
            {
                GroupCode = txtGroupCode.Text.Trim(),
                DetailCode = txtDetailCode.Text.Trim(),
                CodeName = txtCodeName.Text.Trim(),
                SortOrder = (int)numSortOrder.Value,
                UseYn = chkUseYn.Checked ? "Y" : "N"
            };

            try
            {
                _commonCodeService.RegisterCommonCode(newCommonCode);

                MessageBox.Show(
                    "공통코드가 정상적으로 등록되었습니다.",
                    "등록 완료",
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
                    "공통코드 등록 중 오류가 발생했습니다.\n" + ex.Message,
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