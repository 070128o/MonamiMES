using System;
using System.Windows.Forms;
using MonamiMes.WinForms.Models;
using MonamiMes.WinForms.Services;

namespace MonamiMes.WinForms.UI
{
    public partial class FormLotRegTypeMaster : Form
    {
        private readonly LotRegTypeMasterService _lotRegTypeMasterService;

        public FormLotRegTypeMaster()
        {
            InitializeComponent();
            _lotRegTypeMasterService = new LotRegTypeMasterService();
        }

        /// <summary>
        /// 폼이 로드될 때 LOT등록유형 목록을 조회하여 그리드에 표시합니다.
        /// </summary>
        private void FormLotRegTypeMaster_Load(object sender, EventArgs e)
        {
            LoadLotRegTypeGrid();
        }

        /// <summary>
        /// LOT등록유형 목록을 다시 조회하여 그리드를 새로고침합니다.
        /// </summary>
        private void LoadLotRegTypeGrid()
        {
            try
            {
                var list = _lotRegTypeMasterService.GetLotRegTypeMasterList();
                dgvLotRegTypeList.DataSource = list;
                dgvLotRegTypeList.Columns["LotRegTypeId"].HeaderText = "번호";
                dgvLotRegTypeList.Columns["LotRegTypeCode"].HeaderText = "등록유형코드";
                dgvLotRegTypeList.Columns["LotRegTypeName"].HeaderText = "등록유형명";
                dgvLotRegTypeList.Columns["UseYn"].HeaderText = "사용여부";
                dgvLotRegTypeList.Columns["CreatedDate"].HeaderText = "등록일시";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "LOT등록유형 목록 조회 중 오류가 발생했습니다.\n" + ex.Message,
                    "조회 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 입력값을 검증 후 저장하고, 성공하면 입력란을 초기화하고 그리드를 새로고침합니다.
        /// </summary>
        private void btnSaveLotRegType_Click(object sender, EventArgs e)
        {
            var newLotRegType = new LotRegTypeMasterDto
            {
                LotRegTypeCode = txtLotRegTypeCode.Text.Trim(),
                LotRegTypeName = txtLotRegTypeName.Text.Trim(),
                UseYn = chkUseYn.Checked ? "Y" : "N"
            };

            try
            {
                _lotRegTypeMasterService.RegisterLotRegTypeMaster(newLotRegType);

                MessageBox.Show(
                    "LOT등록유형이 정상적으로 등록되었습니다.",
                    "등록 완료", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearInputFields();
                LoadLotRegTypeGrid();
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
                    "LOT등록유형 등록 중 오류가 발생했습니다.\n" + ex.Message,
                    "등록 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            txtLotRegTypeCode.Clear();
            txtLotRegTypeName.Clear();
            chkUseYn.Checked = true;
            txtLotRegTypeCode.Focus();
        }

        // 아래 2개는 디자이너에서 실수로 생성된 빈 이벤트 핸들러입니다.
        // Designer.cs와 연결되어 있으므로 삭제하지 말고 이대로 비워두세요.

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void grpLotRegTypeInput_Enter(object sender, EventArgs e)
        {
        }
    }
}