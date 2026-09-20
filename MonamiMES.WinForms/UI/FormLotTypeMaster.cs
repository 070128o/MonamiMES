using System;
using System.Windows.Forms;
using MonamiMes.WinForms.Models;
using MonamiMes.WinForms.Services;

namespace MonamiMes.WinForms.UI
{
    public partial class FormLotTypeMaster : Form
    {
        private readonly LotTypeMasterService _lotTypeMasterService;

        public FormLotTypeMaster()
        {
            InitializeComponent();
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
            var newLotType = new LotTypeMasterDto
            {
                LotTypeCode = txtLotTypeCode.Text.Trim(),
                LotTypeName = txtLotTypeName.Text.Trim(),
                UseYn = chkUseYn.Checked ? "Y" : "N"
            };

            try
            {
                _lotTypeMasterService.RegisterLotTypeMaster(newLotType);

                MessageBox.Show(
                    "LOT유형이 정상적으로 등록되었습니다.",
                    "등록 완료", MessageBoxButtons.OK, MessageBoxIcon.Information);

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
                    "LOT유형 등록 중 오류가 발생했습니다.\n" + ex.Message,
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
            txtLotTypeCode.Clear();
            txtLotTypeName.Clear();
            chkUseYn.Checked = true;
            txtLotTypeCode.Focus();
        }
    }
}