using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MonamiMes.WinForms.Services;

namespace MonamiMes.WinForms.UI
{
    public partial class FormLotSearch : Form
    {
        private readonly LotSearchService _lotSearchService;

        public FormLotSearch()
        {
            InitializeComponent();
            _lotSearchService = new LotSearchService();
        }

        /// <summary>
        /// 폼이 로드될 때 LOT 전체 목록을 조회하여 그리드에 표시합니다.
        /// </summary>
        private void FormLotSearch_Load(object sender, EventArgs e)
        {
            LoadLotGrid(string.Empty);
        }

        /// <summary>
        /// 지정된 검색어로 LOT 목록을 조회하여 그리드에 표시합니다.
        /// </summary>
        /// <param name="keyword">검색어. 비어있으면 전체 목록을 조회합니다.</param>
        private void LoadLotGrid(string keyword)
        {
            try
            {
                var list = _lotSearchService.SearchLot(keyword);
                dgvLotList.DataSource = list;
                dgvLotList.Columns["LotId"].HeaderText = "번호";
                dgvLotList.Columns["LotNo"].HeaderText = "LOT번호";
                dgvLotList.Columns["ItemId"].Visible = false;
                dgvLotList.Columns["LotQty"].HeaderText = "생성수량";
                dgvLotList.Columns["CreatedDate"].HeaderText = "생성일시";
                dgvLotList.Columns["ItemCode"].HeaderText = "품목코드";
                dgvLotList.Columns["ItemName"].HeaderText = "품목명";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "LOT 목록 조회 중 오류가 발생했습니다.\n" + ex.Message,
                    "조회 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 입력된 검색어로 LOT번호를 검색합니다.
        /// </summary>
        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadLotGrid(txtSearchKeyword.Text);
        }

        /// <summary>
        /// 검색어를 초기화하고 LOT 전체 목록을 다시 표시합니다.
        /// </summary>
        private void btnShowAll_Click(object sender, EventArgs e)
        {
            txtSearchKeyword.Clear();
            LoadLotGrid(string.Empty);
        }

        // 아래는 디자이너에서 실수로 생성된 빈 이벤트 핸들러입니다.
        // Designer.cs와 연결되어 있으므로 삭제하지 말고 이대로 비워두세요.

        private void label2_Click(object sender, EventArgs e)
        {
        }
    }
}