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

        public FormDefectTypeMaster()
        {
            InitializeComponent();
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
            var newDefectType = new DefectTypeMasterDto
            {
                DefectCode = txtDefectCode.Text.Trim(),
                DefectName = txtDefectName.Text.Trim(),
                ProcessType = cmbProcessType.SelectedValue as string ?? string.Empty,
                UseYn = chkUseYn.Checked ? "Y" : "N"
            };

            try
            {
                _defectTypeMasterService.RegisterDefectTypeMaster(newDefectType);

                MessageBox.Show(
                    "불량유형이 정상적으로 등록되었습니다.",
                    "등록 완료",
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
                    "불량유형 등록 중 오류가 발생했습니다.\n" + ex.Message,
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
