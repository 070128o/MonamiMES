using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using MonamiMes.WinForms.Models;
using MonamiMes.WinForms.Services;

namespace MonamiMes.WinForms.UI
{
    public partial class FormItemBOM : Form
    {
        private readonly ItemBOMService _itemBOMService;
        private int _editingBomId;      // 0이면 신규 등록 모드, 0보다 크면 수정 모드
        private bool _isBindingGrid;    // 목록 로드 중 자동 선택으로 수정 모드가 켜지는 것을 막는 플래그
        private ItemBOMDto? _originalRow;   // 수정 모드에서 불러온 원본 값 (변경 여부 비교용)

        public FormItemBOM()
        {
            InitializeComponent();
            dgvBomList.SelectionChanged += dgvBomList_SelectionChanged;
            _itemBOMService = new ItemBOMService();
        }

        /// <summary>
        /// 폼이 로드될 때 상위품목/구성품목 콤보박스를 채우고, BOM 목록을 조회하여 그리드에 표시합니다.
        /// </summary>
        private void FormItemBOM_Load(object sender, EventArgs e)
        {
            InitItemComboBoxes();
            LoadBomGrid();
        }

        /// <summary>
        /// 상위품목(cmbParentItem)과 구성품목(cmbChildItem) 콤보박스를 각각
        /// ItemMaster 테이블의 실제 데이터로 채웁니다.
        /// </summary>
        private void InitItemComboBoxes()
        {
            try
            {
                // 상위품목은 완제품만 표시
                var parentItemList = _itemBOMService.GetParentItemListForCombo();

                cmbParentItem.DataSource = parentItemList;
                cmbParentItem.DisplayMember = "ItemName";
                cmbParentItem.ValueMember = "ItemId";

                var childItemList = _itemBOMService.GetItemListForCombo();

                cmbChildItem.DataSource = childItemList;
                cmbChildItem.DisplayMember = "ItemName";
                cmbChildItem.ValueMember = "ItemId";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "품목 목록 조회 중 오류가 발생했습니다.\n" + ex.Message,
                    "조회 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// BOM 목록을 다시 조회하여 그리드를 새로고침합니다.
        /// </summary>
        private void LoadBomGrid()
        {
            _isBindingGrid = true;
            try
            {
                LoadBomGridCore();
                dgvBomList.ClearSelection();
            }
            finally
            {
                _isBindingGrid = false;
            }
        }

        private void LoadBomGridCore()
        {
            try
            {
                var list = _itemBOMService.GetItemBOMList();
                dgvBomList.DataSource = list;
                dgvBomList.Columns["BomId"].HeaderText = "번호";
                dgvBomList.Columns["ParentItemId"].Visible = false;
                dgvBomList.Columns["ChildItemId"].Visible = false;
                dgvBomList.Columns["RequiredQty"].HeaderText = "소요량";
                dgvBomList.Columns["UseYn"].HeaderText = "사용여부";
                dgvBomList.Columns["CreatedDate"].HeaderText = "등록일시";
                dgvBomList.Columns["ParentItemCode"].HeaderText = "상위품목코드";
                dgvBomList.Columns["ParentItemName"].HeaderText = "상위품목명";
                dgvBomList.Columns["ChildItemCode"].HeaderText = "구성품목코드";
                dgvBomList.Columns["ChildItemName"].HeaderText = "구성품목명";

                ArrangeBomColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "BOM 목록 조회 중 오류가 발생했습니다.\n" + ex.Message,
                    "조회 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 그리드 컬럼 순서와 너비를 지정합니다.
        /// 너비는 글자 길이에 맞춰 자동 조정(화면 배율 대응)하고, 최소 너비를 함께 지정
        /// </summary>
        private void ArrangeBomColumns()
        {
            (string Name, int MinWidth)[] columns =
            {
                ("BomId", 60), ("ParentItemCode", 110), ("ParentItemName", 140),
                ("ChildItemCode", 110), ("ChildItemName", 140), ("RequiredQty", 70),
                ("CreatedDate", 150), ("UseYn", 70)
            };

            for (int i = 0; i < columns.Length; i++)
            {
                var column = dgvBomList.Columns[columns[i].Name]!;
                column.DisplayIndex = i;
                column.MinimumWidth = columns[i].MinWidth;
                column.HeaderCell.Style.WrapMode = DataGridViewTriState.False;
                column.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            }
        }

        /// <summary>
        /// 입력값을 검증 후 저장하고, 성공하면 입력란을 초기화하고 그리드를 새로고침합니다.
        /// </summary>
        private void btnSaveBom_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtRequiredQty.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal requiredQty))
            {
                MessageBox.Show(
                    "소요량은 숫자로 입력해야 합니다. (ex) 1, 0.5, 2.25)",
                    "입력값 확인", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool isEdit = _editingBomId > 0;

            var newBom = new ItemBOMDto
            {
                BomId = _editingBomId,
                ParentItemId = cmbParentItem.SelectedValue is int parentId ? parentId : 0,
                ChildItemId = cmbChildItem.SelectedValue is int childId ? childId : 0,
                RequiredQty = requiredQty,
                UseYn = chkUseYn.Checked ? "Y" : "N"
            };

            // 수정 모드에서 아무 값도 바꾸지 않았다면 저장하지 않고 안내
            if (isEdit && _originalRow != null &&
                newBom.RequiredQty == _originalRow.RequiredQty &&
                newBom.UseYn == _originalRow.UseYn)
            {
                MessageBox.Show(
                    "수정된 데이터가 없습니다.",
                    "변경 없음",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            // 사용 안 함으로 바꾸면 목록에서 사라지므로 한 번 더 확인
            if (isEdit && newBom.UseYn == "N" &&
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
                    _itemBOMService.UpdateItemBOM(newBom);
                }
                else
                {
                    _itemBOMService.RegisterItemBOM(newBom);
                }

                MessageBox.Show(
                    isEdit ? "BOM이 정상적으로 수정되었습니다." : "BOM이 정상적으로 등록되었습니다.",
                    "저장 완료", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearInputFields();
                LoadBomGrid();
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
                    (isEdit ? "BOM 수정" : "BOM 등록") + " 중 오류가 발생했습니다.\n" + ex.Message,
                    "저장 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 목록에서 행을 선택(클릭/방향키)하면 입력란에 값을 채우고 수정 모드로 전환합니다.
        /// 상위품목과 구성품목은 BOM의 조합 키이므로 수정 모드에서는 잠급니다.
        /// 목록 로드 직후의 자동 선택은 무시합니다.
        /// </summary>
        private void dgvBomList_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isBindingGrid || dgvBomList.SelectedRows.Count == 0)
            {
                return;
            }

            if (dgvBomList.SelectedRows[0].DataBoundItem is not ItemBOMDto row)
            {
                return;
            }

            _editingBomId = row.BomId;
            _originalRow = row;
            cmbParentItem.SelectedValue = row.ParentItemId;
            cmbChildItem.SelectedValue = row.ChildItemId;
            cmbParentItem.Enabled = false;    // 상위품목/구성품목은 수정 불가
            cmbChildItem.Enabled = false;
            txtRequiredQty.Text = row.RequiredQty.ToString(CultureInfo.InvariantCulture);
            chkUseYn.Checked = row.UseYn == "Y";
            btnSaveBom.Text = "수정 저장";
        }

        /// <summary>
        /// 입력란을 모두 비웁니다.
        /// </summary>
        private void btnClearInput_Click(object sender, EventArgs e)
        {
            ClearInputFields();
            dgvBomList.ClearSelection();
        }

        /// <summary>
        /// 입력 컨트롤들을 기본값으로 초기화하는 공통 메서드입니다.
        /// </summary>
        private void ClearInputFields()
        {
            _editingBomId = 0;
            _originalRow = null;
            cmbParentItem.Enabled = true;
            cmbChildItem.Enabled = true;
            btnSaveBom.Text = "등록";

            if (cmbParentItem.Items.Count > 0) cmbParentItem.SelectedIndex = 0;
            if (cmbChildItem.Items.Count > 0) cmbChildItem.SelectedIndex = 0;

            txtRequiredQty.Text = "1";
            chkUseYn.Checked = true;
            txtRequiredQty.Focus();
        }

        // 아래 2개는 디자이너에서 실수로 생성된 빈 이벤트 핸들러입니다.
        // Designer.cs와 연결되어 있으므로 삭제하지 말고 이대로 비워두세요.

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }
    }
}
