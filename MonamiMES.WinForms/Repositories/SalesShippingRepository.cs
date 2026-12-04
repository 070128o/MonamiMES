using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using MonamiMes.WinForms.Models;

namespace MonamiMes.WinForms.Repositories
{
    /// <summary>
    /// SalesShipping 테이블에 대한 CRUD 로직을 담당하는 Repository 클래스
    /// 출하 등록과 수주상태 변경을 하나의 트랜잭션으로 함께 처리
    /// </summary>
    public class SalesShippingRepository
    {
        public List<SalesShippingDto> GetAll()
        {
            var resultList = new List<SalesShippingDto>();

            const string query = @"
                SELECT sh.ShippingId, sh.SoId, sh.ShippedQty, sh.ShippedDate,
                       so.SoNo, so.OrderQty, i.ItemCode, i.ItemName
                FROM dbo.SalesShipping sh
                INNER JOIN dbo.SalesOrderMaster so ON sh.SoId = so.SoId
                INNER JOIN dbo.ItemMaster i ON so.ItemId = i.ItemId
                ORDER BY sh.ShippingId DESC;";

            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                try
                {
                    connection.Open();

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            resultList.Add(new SalesShippingDto
                            {
                                ShippingId = reader.GetInt32(reader.GetOrdinal("ShippingId")),
                                SoId = reader.GetInt32(reader.GetOrdinal("SoId")),
                                ShippedQty = reader.GetInt32(reader.GetOrdinal("ShippedQty")),
                                ShippedDate = reader.GetDateTime(reader.GetOrdinal("ShippedDate")),
                                SoNo = reader.GetString(reader.GetOrdinal("SoNo")),
                                OrderQty = reader.GetInt32(reader.GetOrdinal("OrderQty")),
                                ItemCode = reader.GetString(reader.GetOrdinal("ItemCode")),
                                ItemName = reader.GetString(reader.GetOrdinal("ItemName"))
                            });
                        }
                    }
                }
                catch (SqlException ex)
                {
                    throw new Exception("영업출하 목록 조회 중 오류가 발생했습니다.", ex);
                }
            }

            return resultList;
        }

        /// <summary>
        /// 수주 잔량과 완제품 재고를 검증한 뒤 출하합니다. 누적 출하가 수주수량이 되면 SHIPPED
        /// </summary>
        /// <returns>출하 후 수주 잔량</returns>
        public int RegisterShipping(SalesShippingDto shipping)
        {
            return DbTransactionRunner.Run("영업출하 등록 중 오류가 발생하여 전체 처리가 취소되었습니다.",
                (connection, transaction) =>
            {
                int itemId, orderQty;
                using (var command = DbTransactionRunner.Command(connection, transaction, @"
                    SELECT ItemId, OrderQty FROM dbo.SalesOrderMaster WITH (UPDLOCK)
                    WHERE SoId = @SoId AND SoStatus = 'WAIT';", ("@SoId", shipping.SoId)))
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        throw new ArgumentException("이미 출하완료되었거나 취소된 수주입니다.");
                    }

                    itemId = reader.GetInt32(0);
                    orderQty = reader.GetInt32(1);
                }

                int stock = ProductionSql.LockAndGetStock(connection, transaction, itemId);

                int shipped = (int)DbTransactionRunner.Scalar(connection, transaction,
                    "SELECT ISNULL(SUM(ShippedQty), 0) FROM dbo.SalesShipping WHERE SoId = @SoId;",
                    ("@SoId", shipping.SoId))!;
                int remain = orderQty - shipped;

                if (shipping.ShippedQty > remain)
                {
                    throw new ArgumentException($"출하수량({shipping.ShippedQty})이 수주 잔량({remain})을 초과합니다.");
                }

                if (shipping.ShippedQty > stock)
                {
                    throw new ArgumentException($"완제품 양품 재고({Math.Max(stock, 0)})가 부족합니다.");
                }

                DbTransactionRunner.Execute(connection, transaction,
                    "INSERT INTO dbo.SalesShipping (SoId, ShippedQty) VALUES (@SoId, @Qty);",
                    ("@SoId", shipping.SoId), ("@Qty", shipping.ShippedQty));

                remain -= shipping.ShippedQty;

                if (remain == 0)
                {
                    DbTransactionRunner.Execute(connection, transaction,
                        "UPDATE dbo.SalesOrderMaster SET SoStatus = 'SHIPPED' WHERE SoId = @SoId;",
                        ("@SoId", shipping.SoId));
                }

                return remain;
            });
        }

        /// <summary>
        /// 대기 수주 목록 (누적 출하수량, 완제품 재고 포함)
        /// </summary>
        public List<ShippableSoDto> GetWaitingSoList()
        {
            string query = @"
                SELECT s.SoId, s.SoNo, s.ItemId, s.OrderQty, s.SoStatus, s.DueDate, s.CreatedDate,
                       i.ItemCode, i.ItemName,
                       (SELECT ISNULL(SUM(x.ShippedQty), 0) FROM dbo.SalesShipping x WHERE x.SoId = s.SoId) AS ShippedTotal,
                       " + string.Format(ProductionSql.StockExpression, "s.ItemId") + @" AS StockQty
                FROM dbo.SalesOrderMaster s
                INNER JOIN dbo.ItemMaster i ON s.ItemId = i.ItemId
                WHERE s.SoStatus = 'WAIT'
                ORDER BY s.SoNo;";

            return WorkOrderQueryRepository.Query(query, "대기 수주 목록 조회 중 오류가 발생했습니다.", r => new ShippableSoDto
            {
                SoId = (int)r["SoId"],
                SoNo = (string)r["SoNo"],
                ItemId = (int)r["ItemId"],
                OrderQty = (int)r["OrderQty"],
                SoStatus = (string)r["SoStatus"],
                DueDate = (DateTime)r["DueDate"],
                CreatedDate = (DateTime)r["CreatedDate"],
                ItemCode = (string)r["ItemCode"],
                ItemName = (string)r["ItemName"],
                ShippedTotal = (int)r["ShippedTotal"],
                StockQty = Math.Max((int)r["StockQty"], 0)
            });
        }
    }
}
