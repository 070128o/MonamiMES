namespace MonamiMes.WinForms.Models
{
    /// <summary>
    /// 출하 화면 콤보박스용: 대기 수주 + 누적 출하수량 + 완제품 재고
    /// </summary>
    public class ShippableSoDto : SalesOrderMasterDto
    {
        public int ShippedTotal { get; set; }
        public int StockQty { get; set; }
        public int RemainQty => OrderQty - ShippedTotal;
        public string DisplayName => $"{SoNo} {ItemName} (잔량 {RemainQty} / 재고 {StockQty})";
    }
}
