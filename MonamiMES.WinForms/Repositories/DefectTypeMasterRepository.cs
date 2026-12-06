using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using MonamiMes.WinForms.Models;

namespace MonamiMes.WinForms.Repositories
{
    /// <summary>
    /// DefectTypeMaster 테이블에 대한 순수 CRUD(ADO.NET 기반) 로직을 담당하는 Repository 클래스
    /// 실제 운영 중인 불량유형 각각을 다룹니다.
    /// </summary>
    public class DefectTypeMasterRepository
    {
        /// <summary>
        /// 사용 여부(UseYn='Y')인 불량유형 전체 목록을 불량코드 기준으로 조회합니다.
        /// </summary>
        public List<DefectTypeMasterDto> GetAll()
        {
            var resultList = new List<DefectTypeMasterDto>();

            const string query = @"
                SELECT DefectTypeId, DefectCode, DefectName, ProcessType, UseYn, CreatedDate
                FROM dbo.DefectTypeMaster
                WHERE UseYn = 'Y'
                ORDER BY DefectCode;";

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
                            var dto = new DefectTypeMasterDto
                            {
                                DefectTypeId = reader.GetInt32(reader.GetOrdinal("DefectTypeId")),
                                DefectCode = reader.GetString(reader.GetOrdinal("DefectCode")),
                                DefectName = reader.GetString(reader.GetOrdinal("DefectName")),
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
                    throw new Exception("불량유형 목록 조회 중 오류가 발생했습니다.", ex);
                }
            }

            return resultList;
        }

        /// <summary>
        /// 새로운 불량유형을 등록합니다. Parameterized Query를 사용하여 SQL Injection을 방지합니다.
        /// </summary>
        public void Insert(DefectTypeMasterDto defectType)
        {
            const string query = @"
                INSERT INTO dbo.DefectTypeMaster (DefectCode, DefectName, ProcessType, UseYn)
                VALUES (@DefectCode, @DefectName, @ProcessType, @UseYn);";

            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@DefectCode", defectType.DefectCode);
                command.Parameters.AddWithValue("@DefectName", defectType.DefectName);
                command.Parameters.AddWithValue("@ProcessType", defectType.ProcessType);
                command.Parameters.AddWithValue("@UseYn", defectType.UseYn);

                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    throw new Exception("불량유형 등록 중 오류가 발생했습니다.", ex);
                }
            }
        }

        /// <summary>
        /// 불량유형 코드가 이미 존재하는지 확인합니다. (중복 등록 방지용)
        /// </summary>
        public bool ExistsByDefectCode(string defectCode)
        {
            const string query = @"
                SELECT COUNT(1)
                FROM dbo.DefectTypeMaster
                WHERE DefectCode = @DefectCode;";

            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@DefectCode", defectCode);

                try
                {
                    connection.Open();
                    int count = (int)command.ExecuteScalar();
                    return count > 0;
                }
                catch (SqlException ex)
                {
                    throw new Exception("불량유형 코드 중복 확인 중 오류가 발생했습니다.", ex);
                }
            }
        }

        /// <summary>
        /// 기존 불량유형의 수정 가능 항목을 UPDATE 합니다. 식별 코드는 변경하지 않습니다.
        /// </summary>
        /// <exception cref="ArgumentException">수정 대상이 존재하지 않는 경우</exception>
        public void Update(DefectTypeMasterDto defectType)
        {
            const string query = @"
                UPDATE dbo.DefectTypeMaster
                SET DefectName = @DefectName,
                    ProcessType = @ProcessType,
                    UseYn = @UseYn
                WHERE DefectTypeId = @DefectTypeId;";

            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@DefectTypeId", defectType.DefectTypeId);
                command.Parameters.AddWithValue("@DefectName", defectType.DefectName);
                command.Parameters.AddWithValue("@ProcessType", defectType.ProcessType);
                command.Parameters.AddWithValue("@UseYn", defectType.UseYn);

                try
                {
                    connection.Open();

                    if (command.ExecuteNonQuery() == 0)
                    {
                        throw new ArgumentException("수정할 불량유형 정보를 찾을 수 없습니다. 목록을 다시 조회해주세요.");
                    }
                }
                catch (SqlException ex)
                {
                    throw new Exception("불량유형 수정 중 오류가 발생했습니다.", ex);
                }
            }
        }

        /// <summary>
        /// 수정 전 불량유형의 현재 공정구분을 조회합니다. 불량유형이 없으면 null입니다.
        /// </summary>
        public string? GetProcessType(int defectTypeId)
        {
            const string query = @"
                SELECT ProcessType
                FROM dbo.DefectTypeMaster
                WHERE DefectTypeId = @DefectTypeId;";

            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@DefectTypeId", defectTypeId);

                try
                {
                    connection.Open();
                    return command.ExecuteScalar() as string;
                }
                catch (SqlException ex)
                {
                    throw new Exception("불량유형 공정구분 조회 중 오류가 발생했습니다.", ex);
                }
            }
        }

        /// <summary>
        /// 사출/조립 실적과 불량등록에서 이 불량유형을 참조하는지 확인합니다.
        /// </summary>
        public bool IsDefectTypeReferenced(int defectTypeId)
        {
            const string query = @"
                SELECT CASE WHEN
                       EXISTS (SELECT 1 FROM dbo.InjectionResult WHERE DefectTypeId = @DefectTypeId) OR
                       EXISTS (SELECT 1 FROM dbo.AssemblyResult WHERE DefectTypeId = @DefectTypeId) OR
                       EXISTS (SELECT 1 FROM dbo.DefectRecord WHERE DefectTypeId = @DefectTypeId)
                THEN 1 ELSE 0 END;";

            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@DefectTypeId", defectTypeId);

                try
                {
                    connection.Open();
                    return (int)command.ExecuteScalar() == 1;
                }
                catch (SqlException ex)
                {
                    throw new Exception("불량유형 사용 여부 확인 중 오류가 발생했습니다.", ex);
                }
            }
        }
    }
}
