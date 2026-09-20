using System;
using System.Windows.Forms;
using MonamiMes.WinForms.Models;
using MonamiMes.WinForms.Services;

namespace MonamiMes.WinForms.UI
{
    public partial class FormItemMaster : Form
    {
        private readonly ItemMasterService _itemMasterService;

        public FormItemMaster()
        {
            InitializeComponent();
            _itemMasterService = new ItemMasterService();

            // FormItemMaster_Load가 디자이너에서 자동 연결되지 않았으므로,
            // 생성자에서 Load 이벤트를 직접 연결합니다.
            this.Load += FormItemMaster_Load;
        }

        /// <summary>
        /// 폼이 로드될 때 품목구분 콤보박스를 채우고, 품목 목록을 조회하여 그리드에 표시합니다.
        /// </summary>
        private void FormItemMaster_Load(object sender, EventArgs e)
        {
            InitItemTypeComboBox();
            LoadItemGrid();
        }

        /// <summary>
        /// 품목구분(cmbItemType) 콤보박스에 RAW/SEMI/FINISHED 항목을 채웁니다.
        /// </summary>
        private void InitItemTypeComboBox()
        {
            cmbItemType.Items.Clear();
            cmbItemType.Items.Add("RAW");
            cmbItemType.Items.Add("SEMI");
            cmbItemType.Items.Add("FINISHED");
            cmbItemType.SelectedIndex = 0;
        }

        /// <summary>
        /// 품목 목록을 다시 조회하여 그리드를 새로고침합니다.
        /// </summary>
        private void LoadItemGrid()
        {
            try
            {
                var list = _itemMasterService.GetItemMasterList();
                dgvItemList.DataSource = list;
                dgvItemList.Columns["ItemId"].HeaderText = "번호";
                dgvItemList.Columns["ItemCode"].HeaderText = "품목코드";
                dgvItemList.Columns["ItemName"].HeaderText = "품목명";
                dgvItemList.Columns["ItemType"].HeaderText = "품목구분";
                dgvItemList.Columns["Unit"].HeaderText = "수량단위";
                dgvItemList.Columns["SafetyStock"].HeaderText = "안전재고";
                dgvItemList.Columns["UseYn"].HeaderText = "사용여부";
                dgvItemList.Columns["CreatedDate"].HeaderText = "등록일시";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "품목 목록 조회 중 오류가 발생했습니다.\n" + ex.Message,
                    "조회 오류",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 입력값을 검증 후 저장하고, 성공하면 입력란을 초기화하고 그리드를 새로고침합니다.
        /// </summary>
        private void btnSaveItem_Click(object sender, EventArgs e)
        {
            var newItem = new ItemMasterDto
            {
                ItemCode = txtItemCode.Text.Trim(),
                ItemName = txtItemName.Text.Trim(),
                ItemType = cmbItemType.SelectedItem?.ToString() ?? string.Empty,
                Unit = txtUnit.Text.Trim(),
                SafetyStock = (int)numSafetyStock.Value,
                UseYn = chkUseYn.Checked ? "Y" : "N"
            };

            try
            {
                _itemMasterService.RegisterItemMaster(newItem);

                MessageBox.Show(
                    "품목이 정상적으로 등록되었습니다.",
                    "등록 완료",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ClearInputFields();
                LoadItemGrid();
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
                    "품목 등록 중 오류가 발생했습니다.\n" + ex.Message,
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
            txtItemCode.Clear();
            txtItemName.Clear();
            cmbItemType.SelectedIndex = 0;
            txtUnit.Text = "EA";
            numSafetyStock.Value = 0;
            chkUseYn.Checked = true;
            txtItemCode.Focus();
        }

        // 아래 3개는 디자이너에서 실수로 생성된 빈 이벤트 핸들러입니다.
        // Designer.cs와 연결되어 있으므로 삭제하지 말고 이대로 비워두세요.

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void label4_Click(object sender, EventArgs e)
        {
        }

        private void FormItemMaster_Load_1(object sender, EventArgs e)
        {

        }
    }
}