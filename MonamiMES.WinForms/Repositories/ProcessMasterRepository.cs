using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using MonamiMes.WinForms.Models;

namespace MonamiMes.WinForms.Repositories
{
    /// <summary>
    /// ProcessMaster 테이블에 대한 순수 CRUD(ADO.NET 기반) 로직을 담당하는 Repository 클래스
    /// 실제 운영 중인 공정 각각(사출/조립 등)을 다룹니다.
    /// </summary>
    public class ProcessMasterRepository
    {
        /// <summary>
        /// 사용 여부(UseYn='Y')인 공정 전체 목록을 공정코드 기준으로 조회합니다.
        /// </summary>
        public List<ProcessMasterDto> GetAll()
        {
            var resultList = new List<ProcessMasterDto>();

            const string query = @"
                SELECT ProcessId, ProcessCode, ProcessName, ProcessType, UseYn, CreatedDate
                FROM dbo.ProcessMaster
                WHERE UseYn = 'Y'
                ORDER BY ProcessCode;";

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
                            var dto = new ProcessMasterDto
                            {
                                ProcessId = reader.GetInt32(reader.GetOrdinal("ProcessId")),
                                ProcessCode = reader.GetString(reader.GetOrdinal("ProcessCode")),
                                ProcessName = reader.GetString(reader.GetOrdinal("ProcessName")),
                                ProcessType = reader.GetString(reader.GetOrdinal("ProcessType")),
                                UseYn = reader.GetString(reader.GetOrdinal("UseYn")),
                                CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate"))
                            };
                            resultList.Add(dto);
                        }
                    }
                }
                catch (SqlException ex)
                {
                    throw new Exception("공정 목록 조회 중 오류가 발생했습니다.", ex);
                }
            }

            return resultList;
        }

        /// <summary>
        /// 새로운 공정을 등록합니다. Parameterized Query를 사용하여 SQL Injection을 방지합니다.
        /// </summary>
        public void Insert(ProcessMasterDto process)
        {
            const string query = @"
                INSERT INTO dbo.ProcessMaster (ProcessCode, ProcessName, ProcessType, UseYn)
                VALUES (@ProcessCode, @ProcessName, @ProcessType, @UseYn);";

            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@ProcessCode", process.ProcessCode);
                command.Parameters.AddWithValue("@ProcessName", process.ProcessName);
                command.Parameters.AddWithValue("@ProcessType", process.ProcessType);
                command.Parameters.AddWithValue("@UseYn", process.UseYn);

                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    throw new Exception("공정 등록 중 오류가 발생했습니다.", ex);
                }
            }
        }

        /// <summary>
        /// 공정코드가 이미 존재하는지 확인합니다. (중복 등록 방지용)
        /// </summary>
        public bool ExistsByProcessCode(string processCode)
        {
            const string query = @"
                SELECT COUNT(1)
                FROM dbo.ProcessMaster
                WHERE ProcessCode = @ProcessCode;";

            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@ProcessCode", processCode);

                try
                {
                    connection.Open();
                    int count = (int)command.ExecuteScalar();
                    return count > 0;
                }
                catch (SqlException ex)
                {
                    throw new Exception("공정코드 중복 확인 중 오류가 발생했습니다.", ex);
                }
            }
        }

        /// <summary>
        /// 기존 공정의 수정 가능 항목을 UPDATE 합니다. 식별 코드는 변경하지 않습니다.
        /// </summary>
        /// <exception cref="ArgumentException">수정 대상이 존재하지 않는 경우</exception>
        public void Update(ProcessMasterDto process)
        {
            const string query = @"
                UPDATE dbo.ProcessMaster
                SET ProcessName = @ProcessName,
                    ProcessType = @ProcessType,
                    UseYn = @UseYn
                WHERE ProcessId = @ProcessId;";

            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@ProcessId", process.ProcessId);
                command.Parameters.AddWithValue("@ProcessName", process.ProcessName);
                command.Parameters.AddWithValue("@ProcessType", process.ProcessType);
                command.Parameters.AddWithValue("@UseYn", process.UseYn);

                try
                {
                    connection.Open();

                    if (command.ExecuteNonQuery() == 0)
                    {
                        throw new ArgumentException("수정할 공정 정보를 찾을 수 없습니다. 목록을 다시 조회해주세요.");
                    }
                }
                catch (SqlException ex)
                {
                    throw new Exception("공정 수정 중 오류가 발생했습니다.", ex);
                }
            }
        }

        /// <summary>
        /// 수정 전 공정의 현재 공정구분을 조회합니다. 공정이 없으면 null입니다.
        /// </summary>
        public string? GetProcessType(int processId)
        {
            const string query = @"
                SELECT ProcessType
                FROM dbo.ProcessMaster
                WHERE ProcessId = @ProcessId;";

            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@ProcessId", processId);

                try
                {
                    connection.Open();
                    return command.ExecuteScalar() as string;
                }
                catch (SqlException ex)
                {
                    throw new Exception("공정구분 조회 중 오류가 발생했습니다.", ex);
                }
            }
        }

        /// <summary>
        /// 설비, 공정순서(라우팅), 작업지시에서 이 공정을 참조하는지 확인합니다.
        /// </summary>
        public bool IsProcessReferenced(int processId)
        {
            const string query = @"
                SELECT CASE WHEN
                       EXISTS (SELECT 1 FROM dbo.EquipmentMaster WHERE ProcessId = @ProcessId) OR
                       EXISTS (SELECT 1 FROM dbo.ItemRouting WHERE ProcessId = @ProcessId) OR
                       EXISTS (SELECT 1 FROM dbo.WorkOrderMaster WHERE ProcessId = @ProcessId)
                THEN 1 ELSE 0 END;";

            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@ProcessId", processId);

                try
                {
                    connection.Open();
                    return (int)command.ExecuteScalar() == 1;
                }
                catch (SqlException ex)
                {
                    throw new Exception("공정 사용 여부 확인 중 오류가 발생했습니다.", ex);
                }
            }
        }
    }
}
