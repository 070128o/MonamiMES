using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using MonamiMes.WinForms.Models;

namespace MonamiMes.WinForms.Repositories
{
    /// <summary>
    /// WorkOrderMaster 테이블에 대한 순수 CRUD(ADO.NET 기반) 로직을 담당하는 Repository 클래스입니다.
    /// 생산할 품목/수량/납기 및 작지상태를 다룹니다.
    /// </summary>
    public class WorkOrderMasterRepository
    {
        /// <summary>
        /// 작업지시 전체 목록을 최신순으로 조회합니다.
        /// ItemMaster 테이블과 JOIN하여 품목코드/품목명도 함께 조회합니다.
        /// </summary>
        public List<WorkOrderMasterDto> GetAll()
        {
            var resultList = new List<WorkOrderMasterDto>();

            const string query = @"
                SELECT w.WorkOrderId, w.WorkOrderNo, w.ItemId, w.OrderQty, w.OrderStatus, w.DueDate, w.CreatedDate,
                       i.ItemCode, i.ItemName
                FROM dbo.WorkOrderMaster w
                INNER JOIN dbo.ItemMaster i ON w.ItemId = i.ItemId
                ORDER BY w.WorkOrderId DESC;";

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
                            var dto = new WorkOrderMasterDto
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
                            };
                            resultList.Add(dto);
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
        /// 새로운 작업지시를 등록합니다. Parameterized Query를 사용하여 SQL Injection을 방지합니다.
        /// 초기 상태는 항상 'WAIT'(대기)로 등록됩니다.
        /// </summary>
        public void Insert(WorkOrderMasterDto workOrder)
        {
            const string query = @"
                INSERT INTO dbo.WorkOrderMaster (WorkOrderNo, ItemId, OrderQty, OrderStatus, DueDate)
                VALUES (@WorkOrderNo, @ItemId, @OrderQty, @OrderStatus, @DueDate);";

            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@WorkOrderNo", workOrder.WorkOrderNo);
                command.Parameters.AddWithValue("@ItemId", workOrder.ItemId);
                command.Parameters.AddWithValue("@OrderQty", workOrder.OrderQty);
                command.Parameters.AddWithValue("@OrderStatus", workOrder.OrderStatus);
                command.Parameters.AddWithValue("@DueDate", workOrder.DueDate);

                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    throw new Exception("작업지시 등록 중 오류가 발생했습니다.", ex);
                }
            }
        }

        /// <summary>
        /// 작업지시번호가 이미 존재하는지 확인합니다. (중복 등록 방지용)
        /// </summary>
        public bool ExistsByWorkOrderNo(string workOrderNo)
        {
            const string query = @"
                SELECT COUNT(1)
                FROM dbo.WorkOrderMaster
                WHERE WorkOrderNo = @WorkOrderNo;";

            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@WorkOrderNo", workOrderNo);

                try
                {
                    connection.Open();
                    int count = (int)command.ExecuteScalar();
                    return count > 0;
                }
                catch (SqlException ex)
                {
                    throw new Exception("작업지시번호 중복 확인 중 오류가 발생했습니다.", ex);
                }
            }
        }

        /// <summary>
        /// 특정 작업지시의 상태(OrderStatus)를 변경합니다. ("작지상태 변경등록" 기능의 핵심)
        /// </summary>
        public void UpdateStatus(int workOrderId, string newStatus)
        {
            const string query = @"
                UPDATE dbo.WorkOrderMaster
                SET OrderStatus = @NewStatus
                WHERE WorkOrderId = @WorkOrderId;";

            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@NewStatus", newStatus);
                command.Parameters.AddWithValue("@WorkOrderId", workOrderId);

                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    throw new Exception("작업지시 상태 변경 중 오류가 발생했습니다.", ex);
                }
            }
        }

        /// <summary>
        /// 작업지시 등록 화면의 품목 선택 콤보박스를 채우기 위해, 사용 중인 완제품/반제품 목록을 조회합니다.
        /// </summary>
        public List<ItemMasterDto> GetActiveItemList()
        {
            var resultList = new List<ItemMasterDto>();

            const string query = @"
                SELECT ItemId, ItemCode, ItemName, ItemType, Unit, SafetyStock, UseYn, CreatedDate
                FROM dbo.ItemMaster
                WHERE UseYn = 'Y'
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
                    throw new Exception("품목 목록 조회 중 오류가 발생했습니다.", ex);
                }
            }

            return resultList;
        }
    }
}