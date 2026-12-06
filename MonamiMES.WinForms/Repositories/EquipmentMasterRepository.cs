using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using MonamiMes.WinForms.Models;

namespace MonamiMes.WinForms.Repositories
{
    /// <summary>
    /// EquipmentMaster 테이블에 대한 순수 CRUD(ADO.NET 기반) 로직을 담당하는 Repository 클래스
    /// 각 공정에서 사용하는 실제 설비 정보를 다룹니다.
    /// </summary>
    public class EquipmentMasterRepository
    {
        /// <summary>
        /// 사용 여부(UseYn='Y')인 설비 전체 목록을 설비코드 기준으로 조회합니다.
        /// ProcessMaster 테이블과 JOIN하여 공정명(ProcessName)도 함께 조회합니다.
        /// </summary>
        public List<EquipmentMasterDto> GetAll()
        {
            var resultList = new List<EquipmentMasterDto>();

            const string query = @"
                SELECT e.EquipmentId, e.EquipmentCode, e.EquipmentName, e.ProcessId, e.UseYn, e.CreatedDate,
                       p.ProcessName
                FROM dbo.EquipmentMaster e
                INNER JOIN dbo.ProcessMaster p ON e.ProcessId = p.ProcessId
                WHERE e.UseYn = 'Y'
                ORDER BY e.EquipmentCode;";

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
                            var dto = new EquipmentMasterDto
                            {
                                EquipmentId = reader.GetInt32(reader.GetOrdinal("EquipmentId")),
                                EquipmentCode = reader.GetString(reader.GetOrdinal("EquipmentCode")),
                                EquipmentName = reader.GetString(reader.GetOrdinal("EquipmentName")),
                                ProcessId = reader.GetInt32(reader.GetOrdinal("ProcessId")),
                                UseYn = reader.GetString(reader.GetOrdinal("UseYn")),
                                CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate")),
                                ProcessName = reader.GetString(reader.GetOrdinal("ProcessName"))
                            };
                            resultList.Add(dto);
                        }
                    }
                }
                catch (SqlException ex)
                {
                    throw new Exception("설비 목록 조회 중 오류가 발생했습니다.", ex);
                }
            }

            return resultList;
        }

        /// <summary>
        /// 새로운 설비를 등록합니다. Parameterized Query를 사용하여 SQL Injection을 방지합니다.
        /// </summary>
        public void Insert(EquipmentMasterDto equipment)
        {
            const string query = @"
                INSERT INTO dbo.EquipmentMaster (EquipmentCode, EquipmentName, ProcessId, UseYn)
                VALUES (@EquipmentCode, @EquipmentName, @ProcessId, @UseYn);";

            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@EquipmentCode", equipment.EquipmentCode);
                command.Parameters.AddWithValue("@EquipmentName", equipment.EquipmentName);
                command.Parameters.AddWithValue("@ProcessId", equipment.ProcessId);
                command.Parameters.AddWithValue("@UseYn", equipment.UseYn);

                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    throw new Exception("설비 등록 중 오류가 발생했습니다.", ex);
                }
            }
        }

        /// <summary>
        /// 설비코드가 이미 존재하는지 확인합니다. (중복 등록 방지용)
        /// </summary>
        public bool ExistsByEquipmentCode(string equipmentCode)
        {
            const string query = @"
                SELECT COUNT(1)
                FROM dbo.EquipmentMaster
                WHERE EquipmentCode = @EquipmentCode;";

            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@EquipmentCode", equipmentCode);

                try
                {
                    connection.Open();
                    int count = (int)command.ExecuteScalar();
                    return count > 0;
                }
                catch (SqlException ex)
                {
                    throw new Exception("설비코드 중복 확인 중 오류가 발생했습니다.", ex);
                }
            }
        }

        /// <summary>
        /// 화면의 공정 선택 콤보박스를 채우기 위해, 사용 중인 공정 전체 목록을 조회합니다.
        /// </summary>
        public List<ProcessMasterDto> GetActiveProcessList()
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
                            resultList.Add(new ProcessMasterDto
                            {
                                ProcessId = reader.GetInt32(reader.GetOrdinal("ProcessId")),
                                ProcessCode = reader.GetString(reader.GetOrdinal("ProcessCode")),
                                ProcessName = reader.GetString(reader.GetOrdinal("ProcessName")),
                                ProcessType = reader.GetString(reader.GetOrdinal("ProcessType")),
                                UseYn = reader.GetString(reader.GetOrdinal("UseYn")),
                                CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate"))
                            });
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
        /// 기존 설비의 수정 가능 항목을 UPDATE 합니다. 식별 코드는 변경하지 않습니다.
        /// </summary>
        /// <exception cref="ArgumentException">수정 대상이 존재하지 않는 경우</exception>
        public void Update(EquipmentMasterDto equipment)
        {
            const string query = @"
                UPDATE dbo.EquipmentMaster
                SET EquipmentName = @EquipmentName,
                    ProcessId = @ProcessId,
                    UseYn = @UseYn
                WHERE EquipmentId = @EquipmentId;";

            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@EquipmentId", equipment.EquipmentId);
                command.Parameters.AddWithValue("@EquipmentName", equipment.EquipmentName);
                command.Parameters.AddWithValue("@ProcessId", equipment.ProcessId);
                command.Parameters.AddWithValue("@UseYn", equipment.UseYn);

                try
                {
                    connection.Open();

                    if (command.ExecuteNonQuery() == 0)
                    {
                        throw new ArgumentException("수정할 설비 정보를 찾을 수 없습니다. 목록을 다시 조회해주세요.");
                    }
                }
                catch (SqlException ex)
                {
                    throw new Exception("설비 수정 중 오류가 발생했습니다.", ex);
                }
            }
        }

        /// <summary>
        /// 수정 전 설비의 현재 소속공정 ID를 조회합니다. 설비가 없으면 null입니다.
        /// </summary>
        public int? GetProcessId(int equipmentId)
        {
            const string query = @"
                SELECT ProcessId
                FROM dbo.EquipmentMaster
                WHERE EquipmentId = @EquipmentId;";

            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@EquipmentId", equipmentId);

                try
                {
                    connection.Open();
                    return command.ExecuteScalar() as int?;
                }
                catch (SqlException ex)
                {
                    throw new Exception("설비 소속공정 조회 중 오류가 발생했습니다.", ex);
                }
            }
        }

        /// <summary>
        /// 사출/조립 실적에서 이 설비를 사용한 이력이 있는지 확인합니다.
        /// </summary>
        public bool HasResultHistory(int equipmentId)
        {
            const string query = @"
                SELECT CASE WHEN
                       EXISTS (SELECT 1 FROM dbo.InjectionResult WHERE EquipmentId = @EquipmentId) OR
                       EXISTS (SELECT 1 FROM dbo.AssemblyResult WHERE EquipmentId = @EquipmentId)
                THEN 1 ELSE 0 END;";

            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@EquipmentId", equipmentId);

                try
                {
                    connection.Open();
                    return (int)command.ExecuteScalar() == 1;
                }
                catch (SqlException ex)
                {
                    throw new Exception("설비 실적 이력 확인 중 오류가 발생했습니다.", ex);
                }
            }
        }
    }
}
