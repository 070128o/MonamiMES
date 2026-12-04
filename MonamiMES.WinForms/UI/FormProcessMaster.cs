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

        public FormProcessMaster()
        {
            InitializeComponent();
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
            var newProcess = new ProcessMasterDto
            {
                ProcessCode = txtProcessCode.Text.Trim(),
                ProcessName = txtProcessName.Text.Trim(),
                ProcessType = cmbProcessType.SelectedValue as string ?? string.Empty,
                UseYn = chkUseYn.Checked ? "Y" : "N"
            };

            try
            {
                _processMasterService.RegisterProcessMaster(newProcess);

                MessageBox.Show(
                    "공정이 정상적으로 등록되었습니다.",
                    "등록 완료",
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
                    "공정 등록 중 오류가 발생했습니다.\n" + ex.Message,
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
            txtProcessCode.Clear();
            txtProcessName.Clear();
            cmbProcessType.SelectedIndex = 0;
            chkUseYn.Checked = true;
            txtProcessCode.Focus();
        }
    }
}
