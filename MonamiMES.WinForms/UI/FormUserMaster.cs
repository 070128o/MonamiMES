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
    public partial class FormUserMaster : Form
    {
        private readonly UserMasterService _userMasterService;

        public FormUserMaster()
        {
            InitializeComponent();
            _userMasterService = new UserMasterService();
        }

        /// <summary>
        /// 폼이 로드될 때 사용자 목록을 조회하여 그리드에 표시합니다.
        /// </summary>
        private void FormUserMaster_Load(object sender, EventArgs e)
        {
            LoadUserGrid();
        }

        /// <summary>
        /// 사용자 목록을 다시 조회하여 그리드를 새로고침합니다.
        /// </summary>
        private void LoadUserGrid()
        {
            try
            {
                var list = _userMasterService.GetUserMasterList();
                dgvUserList.DataSource = list;
                dgvUserList.Columns["UserId"].HeaderText = "번호";
                dgvUserList.Columns["LoginId"].HeaderText = "로그인ID";
                dgvUserList.Columns["UserName"].HeaderText = "사용자명";
                dgvUserList.Columns["Department"].HeaderText = "소속부서";
                dgvUserList.Columns["UseYn"].HeaderText = "사용여부";
                dgvUserList.Columns["CreatedDate"].HeaderText = "등록일시";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "사용자 목록 조회 중 오류가 발생했습니다.\n" + ex.Message,
                    "조회 오류",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 입력값을 검증 후 저장하고, 성공하면 입력란을 초기화하고 그리드를 새로고침합니다.
        /// </summary>
        private void btnSaveUser_Click(object sender, EventArgs e)
        {
            var newUser = new UserMasterDto
            {
                LoginId = txtLoginId.Text.Trim(),
                UserName = txtUserName.Text.Trim(),
                Department = string.IsNullOrWhiteSpace(txtDepartment.Text) ? null : txtDepartment.Text.Trim(),
                UseYn = chkUseYn.Checked ? "Y" : "N"
            };

            string plainPassword = txtPassword.Text;

            try
            {
                _userMasterService.RegisterUserMaster(newUser, plainPassword);

                MessageBox.Show(
                    "사용자가 정상적으로 등록되었습니다.",
                    "등록 완료",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ClearInputFields();
                LoadUserGrid();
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
                    "사용자 등록 중 오류가 발생했습니다.\n" + ex.Message,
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
            txtLoginId.Clear();
            txtUserName.Clear();
            txtPassword.Clear();
            txtDepartment.Clear();
            chkUseYn.Checked = true;
            txtLoginId.Focus();
        }

        // 아래 2개는 디자이너에서 실수로 생성된 빈 이벤트 핸들러입니다.
        // Designer.cs와 연결되어 있으므로 삭제하지 말고 이대로 비워두세요.

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void txtUserName_TextChanged(object sender, EventArgs e)
        {
        }
    }
}