using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using MonamiMes.WinForms.Models;

namespace MonamiMes.WinForms.Repositories
{
    /// <summary>
    /// MaterialInput 테이블에 대한 순수 CRUD 로직을 담당하는 Repository 클래스
    /// PDA에서 자재코드를 스캔하여 등록하는 것을 시뮬레이션합니다.
    /// </summary>
    public class MaterialInputRepository
    {
        public List<MaterialInputDto> GetAll()
        {
            var resultList = new List<MaterialInputDto>();

            const string query = @"
                SELECT m.InputId, m.WorkOrderId, m.ItemId, m.InputQty, m.InputDate,
                       w.WorkOrderNo, i.ItemCode, i.ItemName
                FROM dbo.MaterialInput m
                INNER JOIN dbo.WorkOrderMaster w ON m.WorkOrderId = w.WorkOrderId
                INNER JOIN dbo.ItemMaster i ON m.ItemId = i.ItemId
                ORDER BY m.InputId DESC;";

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
                            resultList.Add(new MaterialInputDto
                            {
                                InputId = reader.GetInt32(reader.GetOrdinal("InputId")),
                                WorkOrderId = reader.GetInt32(reader.GetOrdinal("WorkOrderId")),
                                ItemId = reader.GetInt32(reader.GetOrdinal("ItemId")),
                                InputQty = reader.GetInt32(reader.GetOrdinal("InputQty")),
                                InputDate = reader.GetDateTime(reader.GetOrdinal("InputDate")),
                                WorkOrderNo = reader.GetString(reader.GetOrdinal("WorkOrderNo")),
                                ItemCode = reader.GetString(reader.GetOrdinal("ItemCode")),
                                ItemName = reader.GetString(reader.GetOrdinal("ItemName"))
                            });
                        }
                    }
                }
                catch (SqlException ex)
                {
                    throw new Exception("원자재투입 목록 조회 중 오류가 발생했습니다.", ex);
                }
            }

            return resultList;
        }

        public void Insert(MaterialInputDto input)
        {
            const string query = @"
                INSERT INTO dbo.MaterialInput (WorkOrderId, ItemId, InputQty)
                VALUES (@WorkOrderId, @ItemId, @InputQty);";

            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@WorkOrderId", input.WorkOrderId);
                command.Parameters.AddWithValue("@ItemId", input.ItemId);
                command.Parameters.AddWithValue("@InputQty", input.InputQty);

                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    throw new Exception("원자재투입 등록 중 오류가 발생했습니다.", ex);
                }
            }
        }

        /// <summary>
        /// PDA 화면의 작업지시 스캔용 콤보박스를 채우기 위해, 대기/진행 상태 작업지시를 조회합니다.
        /// </summary>
        public List<WorkOrderMasterDto> GetActiveWorkOrderList()
        {
            var resultList = new List<WorkOrderMasterDto>();

            const string query = @"
                SELECT w.WorkOrderId, w.WorkOrderNo, w.ItemId, w.OrderQty, w.OrderStatus, w.DueDate, w.CreatedDate,
                       i.ItemCode, i.ItemName
                FROM dbo.WorkOrderMaster w
                INNER JOIN dbo.ItemMaster i ON w.ItemId = i.ItemId
                WHERE w.OrderStatus IN ('WAIT', 'PROGRESS')
                ORDER BY w.WorkOrderNo;";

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
                            resultList.Add(new WorkOrderMasterDto
                            {
                                WorkOrderId = reader.GetInt32(reader.GetOrdinal("WorkOrderId")),
                                WorkOrderNo = reader.GetString(reader.GetOrdinal("WorkOrderNo")),
                                ItemId = reader.GetInt32(reader.GetOrdinal("ItemId")),
                                OrderQty = reader.GetInt32(reader.GetOrdinal("OrderQty")),
                                OrderStatus = reader.GetString(reader.GetOrdinal("OrderStatus")),
                                DueDate = reader.GetDateTime(reader.GetOrdinal("DueDate")),
                                CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate")),
                                ItemCode = reader.GetString(reader.GetOrdinal("ItemCode")),
                                ItemName = reader.GetString(reader.GetOrdinal("ItemName"))
                            });
                        }
                    }
                }
                catch (SqlException ex)
                {
                    throw new Exception("작업지시 목록 조회 중 오류가 발생했습니다.", ex);
                }
            }

            return resultList;
        }

        /// <summary>
        /// PDA 화면의 자재코드 스캔용 콤보박스를 채우기 위해, 원자재/반제품 목록을 조회합니다.
        /// </summary>
        public List<ItemMasterDto> GetMaterialItemList()
        {
            var resultList = new List<ItemMasterDto>();

            const string query = @"
                SELECT ItemId, ItemCode, ItemName, ItemType, Unit, SafetyStock, UseYn, CreatedDate
                FROM dbo.ItemMaster
                WHERE UseYn = 'Y' AND ItemType IN ('RAW', 'SEMI')
                ORDER BY ItemCode;";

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
                            resultList.Add(new ItemMasterDto
                            {
                                ItemId = reader.GetInt32(reader.GetOrdinal("ItemId")),
                                ItemCode = reader.GetString(reader.GetOrdinal("ItemCode")),
                                ItemName = reader.GetString(reader.GetOrdinal("ItemName")),
                                ItemType = reader.GetString(reader.GetOrdinal("ItemType")),
                                Unit = reader.GetString(reader.GetOrdinal("Unit")),
                                SafetyStock = reader.GetInt32(reader.GetOrdinal("SafetyStock")),
                                UseYn = reader.GetString(reader.GetOrdinal("UseYn")),
                                CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate"))
                            });
                        }
                    }
                }
                catch (SqlException ex)
                {
                    throw new Exception("자재 목록 조회 중 오류가 발생했습니다.", ex);
                }
            }

            return resultList;
        }
    }
}