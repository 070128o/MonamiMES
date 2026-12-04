using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MonamiMes.WinForms.UI
{
    public partial class MainMdiForm : Form
    {
        public MainMdiForm()
        {
            InitializeComponent();

            // 디자이너 수정 없이 [기준정보관리] 메뉴에 공정순서 항목을 추가
            var menuItemRouting = new ToolStripMenuItem("품목별 공정순서");
            menuItemRouting.Click += menuItemRouting_Click;
            menuMasterDate.DropDownItems.Add(menuItemRouting);

            var menuDefectRecord = new ToolStripMenuItem("불량 등록");
            menuDefectRecord.Click += menuDefectRecord_Click;
            menuProcessManagement.DropDownItems.Add(menuDefectRecord);

            menuInjectionResult.Text = "중간공정 실적 등록";
            menuAssemblyResult.Text = "최종공정 실적 등록";
        }

        private void menuStripMain_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        /// <summary>
        /// [기준정보관리 > 공통코드 관리] 메뉴 클릭 시, 공통코드 관리 화면을
        /// MDI 자식 폼으로 엽니다. 이미 열려있는 경우 새로 만들지 않고 활성화만 합니다.
        /// </summary>
        private void menuCommonCode_Click(object sender, EventArgs e)
        {
            // MDI 자식 폼 중복 생성 방지: 이미 열려있는 FormCommonCode 창이 있는지 확인
            foreach (Form childForm in this.MdiChildren)
            {
                if (childForm is FormCommonCode)
                {
                    childForm.Activate();
                    return;
                }
            }

            // 열려있지 않다면 새로 생성하여 MDI 자식으로 표시
            var formCommonCode = new FormCommonCode();
            formCommonCode.MdiParent = this;
            formCommonCode.Show();
        }

        private void menuItemMaster_Click(object sender, EventArgs e)
        {
            // MDI 자식 폼 중복 생성 방지: 이미 열려있는 FormItemMaster 창이 있는지 확인
            foreach (Form childForm in this.MdiChildren)
            {
                if (childForm is FormItemMaster)
                {
                    childForm.Activate();
                    return;
                }
            }

            // 열려있지 않다면 새로 생성하여 MDI 자식으로 표시
            var formItemMaster = new FormItemMaster();
            formItemMaster.MdiParent = this;
            formItemMaster.Show();
        }

        private void menuProcessMaster_Click(object sender, EventArgs e)
        {
            // MDI 자식 폼 중복 생성 방지
            foreach (Form childForm in this.MdiChildren)
            {
                if (childForm is FormProcessMaster)
                {
                    childForm.Activate();
                    return;
                }
            }

            var formProcessMaster = new FormProcessMaster();
            formProcessMaster.MdiParent = this;
            formProcessMaster.Show();
        }

        private void menuEquipmentMaster_Click(object sender, EventArgs e)
        {
            // MDI 자식 폼 중복 생성 방지
            foreach (Form childForm in this.MdiChildren)
            {
                if (childForm is FormEquipmentMaster)
                {
                    childForm.Activate();
                    return;
                }
            }

            var formEquipmentMaster = new FormEquipmentMaster();
            formEquipmentMaster.MdiParent = this;
            formEquipmentMaster.Show();

        }

        private void menuDefectTypeMaster_Click(object sender, EventArgs e)
        {
            // MDI 자식 폼 중복 생성 방지
            foreach (Form childForm in this.MdiChildren)
            {
                if (childForm is FormDefectTypeMaster)
                {
                    childForm.Activate();
                    return;
                }
            }

            var formDefectTypeMaster = new FormDefectTypeMaster();
            formDefectTypeMaster.MdiParent = this;
            formDefectTypeMaster.Show();
        }

        private void menuUserMaster_Click(object sender, EventArgs e)
        {
            // MDI 자식 폼 중복 생성 방지
            foreach (Form childForm in this.MdiChildren)
            {
                if (childForm is FormUserMaster)
                {
                    childForm.Activate();
                    return;
                }
            }

            var formUserMaster = new FormUserMaster();
            formUserMaster.MdiParent = this;
            formUserMaster.Show();
        }

        private void menuProcessManagement_Click(object sender, EventArgs e)
        {

        }

        private void menuWorkOrder_Click(object sender, EventArgs e)
        {
            // MDI 자식 폼 중복 생성 방지
            foreach (Form childForm in this.MdiChildren)
            {
                if (childForm is FormWorkOrder)
                {
                    childForm.Activate();
                    return;
                }
            }

            var formWorkOrder = new FormWorkOrder();
            formWorkOrder.MdiParent = this;
            formWorkOrder.Show();
        }

        private void menuInjectionResult_Click(object sender, EventArgs e)
        {
            // MDI 자식 폼 중복 생성 방지
            foreach (Form childForm in this.MdiChildren)
            {
                if (childForm is FormInjectionResult)
                {
                    childForm.Activate();
                    return;
                }
            }

            var formInjectionResult = new FormInjectionResult();
            formInjectionResult.MdiParent = this;
            formInjectionResult.Show();
        }

        private void menuAssemblyResult_Click(object sender, EventArgs e)
        {
            // MDI 자식 폼 중복 생성 방지
            foreach (Form childForm in this.MdiChildren)
            {
                if (childForm is FormAssemblyResult)
                {
                    childForm.Activate();
                    return;
                }
            }

            var formAssemblyResult = new FormAssemblyResult();
            formAssemblyResult.MdiParent = this;
            formAssemblyResult.Show();
        }

        private void menuLotType_Click(object sender, EventArgs e)
        {
            foreach (Form childForm in this.MdiChildren)
            {
                if (childForm is FormLotTypeMaster)
                {
                    childForm.Activate();
                    return;
                }
            }

            var formLotTypeMaster = new FormLotTypeMaster();
            formLotTypeMaster.MdiParent = this;
            formLotTypeMaster.Show();
        }

        private void menuLotRegType_Click(object sender, EventArgs e)
        {
            foreach (Form childForm in this.MdiChildren)
            {
                if (childForm is FormLotRegTypeMaster)
                {
                    childForm.Activate();
                    return;
                }
            }

            var formLotRegTypeMaster = new FormLotRegTypeMaster();
            formLotRegTypeMaster.MdiParent = this;
            formLotRegTypeMaster.Show();
        }

        private void menuLotSearch_Click(object sender, EventArgs e)
        {
            foreach (Form childForm in this.MdiChildren)
            {
                if (childForm is FormLotSearch)
                {
                    childForm.Activate();
                    return;
                }
            }

            var formLotSearch = new FormLotSearch();
            formLotSearch.MdiParent = this;
            formLotSearch.Show();
        }

        private void menuItemBOM_Click(object sender, EventArgs e)
        {
            foreach (Form childForm in this.MdiChildren)
            {
                if (childForm is FormItemBOM)
                {
                    childForm.Activate();
                    return;
                }
            }

            var formItemBOM = new FormItemBOM();
            formItemBOM.MdiParent = this;
            formItemBOM.Show();
        }

        private void menuPurchaseOrder_Click(object sender, EventArgs e)
        {
            foreach (Form childForm in this.MdiChildren)
            {
                if (childForm is FormPurchaseOrder)
                {
                    childForm.Activate();
                    return;
                }
            }

            var formPurchaseOrder = new FormPurchaseOrder();
            formPurchaseOrder.MdiParent = this;
            formPurchaseOrder.Show();

        }

        private void menuPurchaseReceiving_Click(object sender, EventArgs e)
        {
            foreach (Form childForm in this.MdiChildren)
            {
                if (childForm is FormPurchaseReceiving)
                {
                    childForm.Activate();
                    return;
                }
            }

            var formPurchaseReceiving = new FormPurchaseReceiving();
            formPurchaseReceiving.MdiParent = this;
            formPurchaseReceiving.Show();
        }

        private void 영업수주관리ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form childForm in this.MdiChildren)
            {
                if (childForm is FormSalesOrder)
                {
                    childForm.Activate();
                    return;
                }
            }

            var formSalesOrder = new FormSalesOrder();
            formSalesOrder.MdiParent = this;
            formSalesOrder.Show();
        }

        private void menuSalesShipping_Click(object sender, EventArgs e)
        {
            foreach (Form childForm in this.MdiChildren)
            {
                if (childForm is FormSalesShipping)
                {
                    childForm.Activate();
                    return;
                }
            }

            var formSalesShipping = new FormSalesShipping();
            formSalesShipping.MdiParent = this;
            formSalesShipping.Show();
        }

        private void menuMaterialInput_Click(object sender, EventArgs e)
        {
            foreach (Form childForm in this.MdiChildren)
            {
                if (childForm is FormMaterialInput)
                {
                    childForm.Activate();
                    return;
                }
            }

            var formMaterialInput = new FormMaterialInput();
            formMaterialInput.MdiParent = this;
            formMaterialInput.Show();
        }

        private void menuPdaReceiving_Click(object sender, EventArgs e)
        {
            foreach (Form childForm in this.MdiChildren)
            {
                if (childForm is FormPdaReceiving)
                {
                    childForm.Activate();
                    return;
                }
            }

            var formPdaReceiving = new FormPdaReceiving();
            formPdaReceiving.MdiParent = this;
            formPdaReceiving.Show();
        }

        private void menuPdaShipping_Click(object sender, EventArgs e)
        {
            foreach (Form childForm in this.MdiChildren)
            {
                if (childForm is FormPdaShipping)
                {
                    childForm.Activate();
                    return;
                }
            }

            var formPdaShipping = new FormPdaShipping();
            formPdaShipping.MdiParent = this;
            formPdaShipping.Show();
        }

        /// <summary>
        /// [기준정보관리 > 품목별 공정순서] 메뉴 클릭
        /// </summary>
        private void menuItemRouting_Click(object? sender, EventArgs e)
        {
            foreach (Form childForm in this.MdiChildren)
            {
                if (childForm is FormItemRouting)
                {
                    childForm.Activate();
                    return;
                }
            }

            var formItemRouting = new FormItemRouting();
            formItemRouting.MdiParent = this;
            formItemRouting.Show();
        }

        /// <summary>
        /// [공정관리 > 불량 등록] 메뉴 클릭
        /// </summary>
        private void menuDefectRecord_Click(object? sender, EventArgs e)
        {
            foreach (Form childForm in this.MdiChildren)
            {
                if (childForm is FormDefectRecord)
                {
                    childForm.Activate();
                    return;
                }
            }

            var formDefectRecord = new FormDefectRecord();
            formDefectRecord.MdiParent = this;
            formDefectRecord.Show();
        }
    }
}
