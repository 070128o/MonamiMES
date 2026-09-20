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

        public FormEquipmentMaster()
        {
            InitializeComponent();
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
            var newEquipment = new EquipmentMasterDto
            {
                EquipmentCode = txtEquipmentCode.Text.Trim(),
                EquipmentName = txtEquipmentName.Text.Trim(),
                ProcessId = cmbProcess.SelectedValue is int selectedId ? selectedId : 0,
                UseYn = chkUseYn.Checked ? "Y" : "N"
            };

            try
            {
                _equipmentMasterService.RegisterEquipmentMaster(newEquipment);

                MessageBox.Show(
                    "설비가 정상적으로 등록되었습니다.",
                    "등록 완료",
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
                    "설비 등록 중 오류가 발생했습니다.\n" + ex.Message,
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