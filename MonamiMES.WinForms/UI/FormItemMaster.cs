using System;
using System.Windows.Forms;
using MonamiMes.WinForms.Models;
using MonamiMes.WinForms.Services;

namespace MonamiMes.WinForms.UI
{
    public partial class FormItemMaster : Form
    {
        private readonly ItemMasterService _itemMasterService;

        // 수정 중인 품목 ID. 0이면 신규 등록 모드
        private int _editingItemId;

        // 목록 로드 중 자동 선택으로 수정 모드가 켜지는 것을 막는 플래그
        private bool _isBindingGrid;
        private ItemMasterDto? _originalRow;   // 수정 모드에서 불러온 원본 값 (변경 여부 비교용)

        public FormItemMaster()
        {
            InitializeComponent();
            _itemMasterService = new ItemMasterService();

            // 디자이너에서 연결되지 않은 이벤트는 생성자에서 직접 연결합니다.
            this.Load += FormItemMaster_Load;
            dgvItemList.SelectionChanged += dgvItemList_SelectionChanged;
        }

        /// <summary>
        /// 폼이 로드될 때 품목구분 콤보박스를 채우고, 품목 목록을 조회하여 그리드에 표시합니다.
        /// </summary>
        private void FormItemMaster_Load(object? sender, EventArgs e)
        {
            InitItemTypeComboBox();
            LoadItemGrid();
        }

        /// <summary>
        /// 품목구분 콤보박스: 화면에는 한글명, 값은 DB 코드를 사용합니다.
        /// </summary>
        private void InitItemTypeComboBox()
        {
            cmbItemType.DisplayMember = nameof(ItemTypeOption.Name);
            cmbItemType.ValueMember = nameof(ItemTypeOption.Code);
            cmbItemType.DataSource = ItemTypeCode.GetOptions();
        }

        /// <summary>
        /// 품목 목록을 다시 조회하여 그리드를 새로고침합니다.
        /// </summary>
        private void LoadItemGrid()
        {
            _isBindingGrid = true;
            try
            {
                LoadItemGridCore();
            }
            finally
            {
                _isBindingGrid = false;
            }
        }

        private void LoadItemGridCore()
        {
            try
            {
                var list = _itemMasterService.GetItemMasterList();
                dgvItemList.DataSource = list;
                dgvItemList.Columns["ItemId"]!.HeaderText = "번호";
                dgvItemList.Columns["ItemCode"]!.HeaderText = "품목코드";
                dgvItemList.Columns["ItemName"]!.HeaderText = "품목명";
                dgvItemList.Columns["ItemType"]!.Visible = false;
                dgvItemList.Columns["ItemTypeName"]!.HeaderText = "품목구분";
                dgvItemList.Columns["Unit"]!.HeaderText = "수량단위";
                dgvItemList.Columns["SafetyStock"]!.HeaderText = "안전재고";
                dgvItemList.Columns["UseYn"]!.HeaderText = "사용여부";
                dgvItemList.Columns["CreatedDate"]!.HeaderText = "등록일시";
                dgvItemList.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "품목 목록 조회 중 오류가 발생했습니다.\n" + ex.Message,
                    "조회 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 그리드 행을 선택(클릭/방향키)하면 입력 컨트롤에 값을 채우고 수정 모드로 전환합니다.
        /// 목록 로드 직후의 자동 선택은 무시합니다.
        /// </summary>
        private void dgvItemList_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isBindingGrid || dgvItemList.SelectedRows.Count == 0)
            {
                return;
            }

            if (dgvItemList.SelectedRows[0].DataBoundItem is not ItemMasterDto item)
            {
                return;
            }

            _editingItemId = item.ItemId;
            _originalRow = item;
            txtItemCode.Text = item.ItemCode;
            txtItemCode.ReadOnly = true;
            txtItemName.Text = item.ItemName;
            cmbItemType.SelectedValue = item.ItemType;
            txtUnit.Text = item.Unit;
            numSafetyStock.Value = Math.Min(item.SafetyStock, numSafetyStock.Maximum);
            chkUseYn.Checked = item.UseYn == "Y";
            btnSaveItem.Text = "수정 저장";
        }

        /// <summary>
        /// 신규 모드면 등록(INSERT), 수정 모드면 변경(UPDATE)합니다.
        /// </summary>
        private void btnSaveItem_Click(object sender, EventArgs e)
        {
            bool isEdit = _editingItemId > 0;

            var item = new ItemMasterDto
            {
                ItemId = _editingItemId,
                ItemCode = txtItemCode.Text.Trim(),
                ItemName = txtItemName.Text.Trim(),
                ItemType = cmbItemType.SelectedValue as string ?? string.Empty,
                Unit = txtUnit.Text.Trim(),
                SafetyStock = (int)numSafetyStock.Value,
                UseYn = chkUseYn.Checked ? "Y" : "N"
            };

            // 수정 모드에서 아무 값도 바꾸지 않았다면 저장하지 않고 안내
            if (isEdit && _originalRow != null &&
                item.ItemName == _originalRow.ItemName &&
                item.ItemType == _originalRow.ItemType &&
                item.Unit == _originalRow.Unit &&
                item.SafetyStock == _originalRow.SafetyStock &&
                item.UseYn == _originalRow.UseYn)
            {
                MessageBox.Show(
                    "수정된 데이터가 없습니다.",
                    "변경 없음",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            // 사용 안 함으로 바꾸면 목록에서 사라지므로 한 번 더 확인
            if (isEdit && item.UseYn == "N" &&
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
                    _itemMasterService.UpdateItemMaster(item);
                }
                else
                {
                    _itemMasterService.RegisterItemMaster(item);
                }

                MessageBox.Show(
                    isEdit ? "품목이 정상적으로 수정되었습니다." : "품목이 정상적으로 등록되었습니다.",
                    "저장 완료", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearInputFields();
                LoadItemGrid();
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
                    "품목 저장 중 오류가 발생했습니다.\n" + ex.Message,
                    "저장 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 입력란을 비우고 신규 등록 모드로 돌아갑니다.
        /// </summary>
        private void btnClearInput_Click(object sender, EventArgs e)
        {
            ClearInputFields();
            dgvItemList.ClearSelection();
        }

        /// <summary>
        /// 입력 컨트롤들을 기본값으로 초기화하는 공통 메서드입니다.
        /// </summary>
        private void ClearInputFields()
        {
            _editingItemId = 0;
            _originalRow = null;
            txtItemCode.ReadOnly = false;
            btnSaveItem.Text = "저장";

            txtItemCode.Clear();
            txtItemName.Clear();
            cmbItemType.SelectedIndex = 0;
            txtUnit.Text = "EA";
            numSafetyStock.Value = 0;
            chkUseYn.Checked = true;
            txtItemCode.Focus();
        }

        // 아래는 Designer.cs에 연결되어 있는 빈 이벤트 핸들러이므로 삭제하지 않습니다.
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
