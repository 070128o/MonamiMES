namespace MonamiMes.WinForms.UI
{
    partial class MainMdiForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStripMain = new MenuStrip();
            menuMasterDate = new ToolStripMenuItem();
            menuCommonCode = new ToolStripMenuItem();
            menuItemMaster = new ToolStripMenuItem();
            menuProcessMaster = new ToolStripMenuItem();
            menuEquipmentMaster = new ToolStripMenuItem();
            menuDefectTypeMaster = new ToolStripMenuItem();
            menuUserMaster = new ToolStripMenuItem();
            menuItemBOM = new ToolStripMenuItem();
            menuProcessManagement = new ToolStripMenuItem();
            menuWorkOrder = new ToolStripMenuItem();
            menuInjectionResult = new ToolStripMenuItem();
            menuAssemblyResult = new ToolStripMenuItem();
            lOT관리ToolStripMenuItem = new ToolStripMenuItem();
            menuLotType = new ToolStripMenuItem();
            menuLotRegType = new ToolStripMenuItem();
            menuLotSearch = new ToolStripMenuItem();
            menuPurchaseManagement = new ToolStripMenuItem();
            menuPurchaseOrder = new ToolStripMenuItem();
            menuPurchaseReceiving = new ToolStripMenuItem();
            menuSalesOrder = new ToolStripMenuItem();
            영업수주관리ToolStripMenuItem = new ToolStripMenuItem();
            menuSalesShipping = new ToolStripMenuItem();
            menuPdaIntegration = new ToolStripMenuItem();
            menuMaterialInput = new ToolStripMenuItem();
            menuPdaReceiving = new ToolStripMenuItem();
            menuPdaShipping = new ToolStripMenuItem();
            statusStripMain = new StatusStrip();
            menuStripMain.SuspendLayout();
            SuspendLayout();
            // 
            // menuStripMain
            // 
            menuStripMain.Items.AddRange(new ToolStripItem[] { menuMasterDate, menuProcessManagement, lOT관리ToolStripMenuItem, menuPurchaseManagement, menuSalesOrder, menuPdaIntegration });
            menuStripMain.Location = new Point(0, 0);
            menuStripMain.Name = "menuStripMain";
            menuStripMain.Size = new Size(800, 24);
            menuStripMain.TabIndex = 1;
            menuStripMain.Text = "menuStrip1";
            menuStripMain.ItemClicked += menuStripMain_ItemClicked;
            // 
            // menuMasterDate
            // 
            menuMasterDate.DropDownItems.AddRange(new ToolStripItem[] { menuCommonCode, menuItemMaster, menuProcessMaster, menuEquipmentMaster, menuDefectTypeMaster, menuUserMaster, menuItemBOM });
            menuMasterDate.Name = "menuMasterDate";
            menuMasterDate.Size = new Size(91, 20);
            menuMasterDate.Text = "기준정보관리";
            // 
            // menuCommonCode
            // 
            menuCommonCode.Name = "menuCommonCode";
            menuCommonCode.Size = new Size(150, 22);
            menuCommonCode.Text = "공통코드 관리";
            menuCommonCode.Click += menuCommonCode_Click;
            // 
            // menuItemMaster
            // 
            menuItemMaster.Name = "menuItemMaster";
            menuItemMaster.Size = new Size(150, 22);
            menuItemMaster.Text = "품목정보 관리";
            menuItemMaster.Click += menuItemMaster_Click;
            // 
            // menuProcessMaster
            // 
            menuProcessMaster.Name = "menuProcessMaster";
            menuProcessMaster.Size = new Size(150, 22);
            menuProcessMaster.Text = "공정정보 관리";
            menuProcessMaster.Click += menuProcessMaster_Click;
            // 
            // menuEquipmentMaster
            // 
            menuEquipmentMaster.Name = "menuEquipmentMaster";
            menuEquipmentMaster.Size = new Size(150, 22);
            menuEquipmentMaster.Text = "설비정보 관리";
            menuEquipmentMaster.Click += menuEquipmentMaster_Click;
            // 
            // menuDefectTypeMaster
            // 
            menuDefectTypeMaster.Name = "menuDefectTypeMaster";
            menuDefectTypeMaster.Size = new Size(150, 22);
            menuDefectTypeMaster.Text = "불량유형 관리";
            menuDefectTypeMaster.Click += menuDefectTypeMaster_Click;
            // 
            // menuUserMaster
            // 
            menuUserMaster.Name = "menuUserMaster";
            menuUserMaster.Size = new Size(150, 22);
            menuUserMaster.Text = "사용자 관리";
            menuUserMaster.Click += menuUserMaster_Click;
            // 
            // menuItemBOM
            // 
            menuItemBOM.Name = "menuItemBOM";
            menuItemBOM.Size = new Size(150, 22);
            menuItemBOM.Text = "BOM 관리";
            menuItemBOM.Click += menuItemBOM_Click;
            // 
            // menuProcessManagement
            // 
            menuProcessManagement.DropDownItems.AddRange(new ToolStripItem[] { menuWorkOrder, menuInjectionResult, menuAssemblyResult });
            menuProcessManagement.Name = "menuProcessManagement";
            menuProcessManagement.Size = new Size(67, 20);
            menuProcessManagement.Text = "공정관리";
            menuProcessManagement.Click += menuProcessManagement_Click;
            // 
            // menuWorkOrder
            // 
            menuWorkOrder.Name = "menuWorkOrder";
            menuWorkOrder.Size = new Size(179, 22);
            menuWorkOrder.Text = "작업지시 관리";
            menuWorkOrder.Click += menuWorkOrder_Click;
            // 
            // menuInjectionResult
            // 
            menuInjectionResult.Name = "menuInjectionResult";
            menuInjectionResult.Size = new Size(179, 22);
            menuInjectionResult.Text = "사출실적 등록";
            menuInjectionResult.Click += menuInjectionResult_Click;
            // 
            // menuAssemblyResult
            // 
            menuAssemblyResult.Name = "menuAssemblyResult";
            menuAssemblyResult.Size = new Size(179, 22);
            menuAssemblyResult.Text = "조립/검사실적 등록";
            menuAssemblyResult.Click += menuAssemblyResult_Click;
            // 
            // lOT관리ToolStripMenuItem
            // 
            lOT관리ToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { menuLotType, menuLotRegType, menuLotSearch });
            lOT관리ToolStripMenuItem.Name = "lOT관리ToolStripMenuItem";
            lOT관리ToolStripMenuItem.Size = new Size(64, 20);
            lOT관리ToolStripMenuItem.Text = "LOT관리";
            // 
            // menuLotType
            // 
            menuLotType.Name = "menuLotType";
            menuLotType.Size = new Size(171, 22);
            menuLotType.Text = "LOT유형 관리";
            menuLotType.Click += menuLotType_Click;
            // 
            // menuLotRegType
            // 
            menuLotRegType.Name = "menuLotRegType";
            menuLotRegType.Size = new Size(171, 22);
            menuLotRegType.Text = "LOT등록유형 관리";
            menuLotRegType.Click += menuLotRegType_Click;
            // 
            // menuLotSearch
            // 
            menuLotSearch.Name = "menuLotSearch";
            menuLotSearch.Size = new Size(171, 22);
            menuLotSearch.Text = "LOT조회";
            menuLotSearch.Click += menuLotSearch_Click;
            // 
            // menuPurchaseManagement
            // 
            menuPurchaseManagement.DropDownItems.AddRange(new ToolStripItem[] { menuPurchaseOrder, menuPurchaseReceiving });
            menuPurchaseManagement.Name = "menuPurchaseManagement";
            menuPurchaseManagement.Size = new Size(67, 20);
            menuPurchaseManagement.Text = "구매관리";
            // 
            // menuPurchaseOrder
            // 
            menuPurchaseOrder.Name = "menuPurchaseOrder";
            menuPurchaseOrder.Size = new Size(150, 22);
            menuPurchaseOrder.Text = "구매발주 관리";
            menuPurchaseOrder.Click += menuPurchaseOrder_Click;
            // 
            // menuPurchaseReceiving
            // 
            menuPurchaseReceiving.Name = "menuPurchaseReceiving";
            menuPurchaseReceiving.Size = new Size(150, 22);
            menuPurchaseReceiving.Text = "구매입고 관리";
            menuPurchaseReceiving.Click += menuPurchaseReceiving_Click;
            // 
            // menuSalesOrder
            // 
            menuSalesOrder.DropDownItems.AddRange(new ToolStripItem[] { 영업수주관리ToolStripMenuItem, menuSalesShipping });
            menuSalesOrder.Name = "menuSalesOrder";
            menuSalesOrder.Size = new Size(67, 20);
            menuSalesOrder.Text = "영업관리";
            // 
            // 영업수주관리ToolStripMenuItem
            // 
            영업수주관리ToolStripMenuItem.Name = "영업수주관리ToolStripMenuItem";
            영업수주관리ToolStripMenuItem.Size = new Size(150, 22);
            영업수주관리ToolStripMenuItem.Text = "영업수주 관리";
            영업수주관리ToolStripMenuItem.Click += 영업수주관리ToolStripMenuItem_Click;
            // 
            // menuSalesShipping
            // 
            menuSalesShipping.Name = "menuSalesShipping";
            menuSalesShipping.Size = new Size(150, 22);
            menuSalesShipping.Text = "영업출하 관리";
            menuSalesShipping.Click += menuSalesShipping_Click;
            // 
            // menuPdaIntegration
            // 
            menuPdaIntegration.DropDownItems.AddRange(new ToolStripItem[] { menuMaterialInput, menuPdaReceiving, menuPdaShipping });
            menuPdaIntegration.Name = "menuPdaIntegration";
            menuPdaIntegration.Size = new Size(67, 20);
            menuPdaIntegration.Text = "PDA연동";
            // 
            // menuMaterialInput
            // 
            menuMaterialInput.Name = "menuMaterialInput";
            menuMaterialInput.Size = new Size(180, 22);
            menuMaterialInput.Text = "원자재투입 연동";
            menuMaterialInput.Click += menuMaterialInput_Click;
            // 
            // menuPdaReceiving
            // 
            menuPdaReceiving.Name = "menuPdaReceiving";
            menuPdaReceiving.Size = new Size(180, 22);
            menuPdaReceiving.Text = "구매입고 연동";
            menuPdaReceiving.Click += menuPdaReceiving_Click;
            // 
            // menuPdaShipping
            // 
            menuPdaShipping.Name = "menuPdaShipping";
            menuPdaShipping.Size = new Size(180, 22);
            menuPdaShipping.Text = "출하 연동";
            menuPdaShipping.Click += menuPdaShipping_Click;
            // 
            // statusStripMain
            // 
            statusStripMain.Location = new Point(0, 428);
            statusStripMain.Name = "statusStripMain";
            statusStripMain.Size = new Size(800, 22);
            statusStripMain.TabIndex = 2;
            statusStripMain.Text = "statusStrip1";
            // 
            // MainMdiForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(statusStripMain);
            Controls.Add(menuStripMain);
            IsMdiContainer = true;
            MainMenuStrip = menuStripMain;
            Name = "MainMdiForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "모나미153_MES";
            WindowState = FormWindowState.Maximized;
            menuStripMain.ResumeLayout(false);
            menuStripMain.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStripMain;
        private StatusStrip statusStripMain;
        private ToolStripMenuItem menuMasterDate;
        private ToolStripMenuItem menuCommonCode;
        private ToolStripMenuItem menuItemMaster;
        private ToolStripMenuItem menuProcessMaster;
        private ToolStripMenuItem menuEquipmentMaster;
        private ToolStripMenuItem menuDefectTypeMaster;
        private ToolStripMenuItem menuUserMaster;
        private ToolStripMenuItem menuProcessManagement;
        private ToolStripMenuItem menuWorkOrder;
        private ToolStripMenuItem menuInjectionResult;
        private ToolStripMenuItem menuAssemblyResult;
        private ToolStripMenuItem lOT관리ToolStripMenuItem;
        private ToolStripMenuItem menuLotType;
        private ToolStripMenuItem menuLotRegType;
        private ToolStripMenuItem menuLotSearch;
        private ToolStripMenuItem menuItemBOM;
        private ToolStripMenuItem menuPurchaseManagement;
        private ToolStripMenuItem menuPurchaseOrder;
        private ToolStripMenuItem menuPurchaseReceiving;
        private ToolStripMenuItem menuSalesOrder;
        private ToolStripMenuItem 영업수주관리ToolStripMenuItem;
        private ToolStripMenuItem menuSalesShipping;
        private ToolStripMenuItem menuPdaIntegration;
        private ToolStripMenuItem menuMaterialInput;
        private ToolStripMenuItem menuPdaReceiving;
        private ToolStripMenuItem menuPdaShipping;
    }
}