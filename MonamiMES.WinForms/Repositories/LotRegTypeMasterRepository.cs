using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using MonamiMes.WinForms.Models;

namespace MonamiMes.WinForms.Repositories
{
    /// <summary>
    /// LotRegTypeMaster 테이블에 대한 순수 CRUD(ADO.NET 기반) 로직을 담당하는 Repository 클래스
    /// </summary>
    public class LotRegTypeMasterRepository
    {
        public List<LotRegTypeMasterDto> GetAll()
        {
            var resultList = new List<LotRegTypeMasterDto>();

            const string query = @"
                SELECT LotRegTypeId, LotRegTypeCode, LotRegTypeName, UseYn, CreatedDate
                FROM dbo.LotRegTypeMaster
                WHERE UseYn = 'Y'
                ORDER BY LotRegTypeCode;";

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
                            resultList.Add(new LotRegTypeMasterDto
                            {
                                LotRegTypeId = reader.GetInt32(reader.GetOrdinal("LotRegTypeId")),
                                LotRegTypeCode = reader.GetString(reader.GetOrdinal("LotRegTypeCode")),
                                LotRegTypeName = reader.GetString(reader.GetOrdinal("LotRegTypeName")),
                                UseYn = reader.GetString(reader.GetOrdinal("UseYn")),
                                CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate"))
                            });
                        }
                    }
                }
                catch (SqlException ex)
                {
                    throw new Exception("LOT등록유형 목록 조회 중 오류가 발생했습니다.", ex);
                }
            }

            return resultList;
        }

        public void Insert(LotRegTypeMasterDto lotRegType)
        {
            const string query = @"
                INSERT INTO dbo.LotRegTypeMaster (LotRegTypeCode, LotRegTypeName, UseYn)
                VALUES (@LotRegTypeCode, @LotRegTypeName, @UseYn);";

            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@LotRegTypeCode", lotRegType.LotRegTypeCode);
                command.Parameters.AddWithValue("@LotRegTypeName", lotRegType.LotRegTypeName);
                command.Parameters.AddWithValue("@UseYn", lotRegType.UseYn);

                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    throw new Exception("LOT등록유형 등록 중 오류가 발생했습니다.", ex);
                }
            }
        }

        public bool ExistsByLotRegTypeCode(string lotRegTypeCode)
        {
            const string query = @"
                SELECT COUNT(1)
                FROM dbo.LotRegTypeMaster
                WHERE LotRegTypeCode = @LotRegTypeCode;";

            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@LotRegTypeCode", lotRegTypeCode);

                try
                {
                    connection.Open();
                    int count = (int)command.ExecuteScalar();
                    return count > 0;
                }
                catch (SqlException ex)
                {
                    throw new Exception("LOT등록유형 코드 중복 확인 중 오류가 발생했습니다.", ex);
                }
            }
        }

        /// <summary>
        /// 기존 LOT등록유형의 수정 가능 항목을 UPDATE 합니다. 식별 코드는 변경하지 않습니다.
        /// </summary>
        /// <exception cref="ArgumentException">수정 대상이 존재하지 않는 경우</exception>
        public void Update(LotRegTypeMasterDto lotRegType)
        {
            const string query = @"
                UPDATE dbo.LotRegTypeMaster
                SET LotRegTypeName = @LotRegTypeName,
                    UseYn = @UseYn
                WHERE LotRegTypeId = @LotRegTypeId;";

            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@LotRegTypeId", lotRegType.LotRegTypeId);
                command.Parameters.AddWithValue("@LotRegTypeName", lotRegType.LotRegTypeName);
                command.Parameters.AddWithValue("@UseYn", lotRegType.UseYn);

                try
                {
                    connection.Open();

                    if (command.ExecuteNonQuery() == 0)
                    {
                        throw new ArgumentException("수정할 LOT등록유형 정보를 찾을 수 없습니다. 목록을 다시 조회해주세요.");
                    }
                }
                catch (SqlException ex)
                {
                    throw new Exception("LOT등록유형 수정 중 오류가 발생했습니다.", ex);
                }
            }
        }
    }
}
