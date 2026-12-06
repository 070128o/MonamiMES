using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using MonamiMes.WinForms.Models;

namespace MonamiMes.WinForms.Repositories
{
    /// <summary>
    /// LotTypeMaster 테이블에 대한 순수 CRUD(ADO.NET 기반) 로직을 담당하는 Repository 클래스
    /// </summary>
    public class LotTypeMasterRepository
    {
        public List<LotTypeMasterDto> GetAll()
        {
            var resultList = new List<LotTypeMasterDto>();

            const string query = @"
                SELECT LotTypeId, LotTypeCode, LotTypeName, UseYn, CreatedDate
                FROM dbo.LotTypeMaster
                WHERE UseYn = 'Y'
                ORDER BY LotTypeCode;";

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
                            resultList.Add(new LotTypeMasterDto
                            {
                                LotTypeId = reader.GetInt32(reader.GetOrdinal("LotTypeId")),
                                LotTypeCode = reader.GetString(reader.GetOrdinal("LotTypeCode")),
                                LotTypeName = reader.GetString(reader.GetOrdinal("LotTypeName")),
                                UseYn = reader.GetString(reader.GetOrdinal("UseYn")),
                                CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate"))
                            });
                        }
                    }
                }
                catch (SqlException ex)
                {
                    throw new Exception("LOT유형 목록 조회 중 오류가 발생했습니다.", ex);
                }
            }

            return resultList;
        }

        public void Insert(LotTypeMasterDto lotType)
        {
            const string query = @"
                INSERT INTO dbo.LotTypeMaster (LotTypeCode, LotTypeName, UseYn)
                VALUES (@LotTypeCode, @LotTypeName, @UseYn);";

            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@LotTypeCode", lotType.LotTypeCode);
                command.Parameters.AddWithValue("@LotTypeName", lotType.LotTypeName);
                command.Parameters.AddWithValue("@UseYn", lotType.UseYn);

                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    throw new Exception("LOT유형 등록 중 오류가 발생했습니다.", ex);
                }
            }
        }

        public bool ExistsByLotTypeCode(string lotTypeCode)
        {
            const string query = @"
                SELECT COUNT(1)
                FROM dbo.LotTypeMaster
                WHERE LotTypeCode = @LotTypeCode;";

            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@LotTypeCode", lotTypeCode);

                try
                {
                    connection.Open();
                    int count = (int)command.ExecuteScalar();
                    return count > 0;
                }
                catch (SqlException ex)
                {
                    throw new Exception("LOT유형 코드 중복 확인 중 오류가 발생했습니다.", ex);
                }
            }
        }

        /// <summary>
        /// 기존 LOT유형의 수정 가능 항목을 UPDATE 합니다. 식별 코드는 변경하지 않습니다.
        /// </summary>
        /// <exception cref="ArgumentException">수정 대상이 존재하지 않는 경우</exception>
        public void Update(LotTypeMasterDto lotType)
        {
            const string query = @"
                UPDATE dbo.LotTypeMaster
                SET LotTypeName = @LotTypeName,
                    UseYn = @UseYn
                WHERE LotTypeId = @LotTypeId;";

            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@LotTypeId", lotType.LotTypeId);
                command.Parameters.AddWithValue("@LotTypeName", lotType.LotTypeName);
                command.Parameters.AddWithValue("@UseYn", lotType.UseYn);

                try
                {
                    connection.Open();

                    if (command.ExecuteNonQuery() == 0)
                    {
                        throw new ArgumentException("수정할 LOT유형 정보를 찾을 수 없습니다. 목록을 다시 조회해주세요.");
                    }
                }
                catch (SqlException ex)
                {
                    throw new Exception("LOT유형 수정 중 오류가 발생했습니다.", ex);
                }
            }
        }
    }
}
