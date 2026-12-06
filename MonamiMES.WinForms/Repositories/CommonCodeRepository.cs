using Microsoft.Data.SqlClient;
using MonamiMes.WinForms.Models;
using System;
using System.Collections.Generic;

namespace MonamiMes.WinForms.Repositories
{
    /// <summary>
    /// CommonCode 테이블에 대한 순수 CRUD 로직을 담당하는 클래스이며,
    /// SQL 명령 실행에만 집중하며 비즈니스 유효성 검증은 포함x
    /// </summary>
    public class CommonCodeRepository
    {
        /// <summary>
        /// 사용여부(UseYn='Y')인 공통코드 전체 목록을 그룹코드/정렬순서 기준으로 조회
        /// </summary>
        public List<CommonCodeDto> GetAll()
        {
            var resultList = new List<CommonCodeDto>();

            const string query = @"
                SELECT CommonCodeId, GroupCode, DetailCode, CodeName, SortOrder, UseYn, CreatedDate
                FROM dbo.CommonCode
                WHERE UseYn = 'Y'
                ORDER BY GroupCode, SortOrder;";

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
                            var dto = new CommonCodeDto
                            {
                                CommonCodeId = reader.GetInt32(reader.GetOrdinal("CommonCodeId")),
                                GroupCode = reader.GetString(reader.GetOrdinal("GroupCode")),
                                DetailCode = reader.GetString(reader.GetOrdinal("DetailCode")),
                                CodeName = reader.GetString(reader.GetOrdinal("CodeName")),
                                SortOrder = reader.GetInt32(reader.GetOrdinal("SortOrder")),
                                UseYn = reader.GetString(reader.GetOrdinal("UseYn")),
                                CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate"))
                            };
                            resultList.Add(dto);
                        }
                    }
                }
                catch (SqlException ex)
                {
                    throw new Exception("공통코드 목록 조회 중 오류가 발생했습니다.", ex);
                }
            }

            return resultList;
        }

        /// <summary>
        /// 새로운 공통코드를 등록합니다. Parameterized Query를 사용하여 SQL Injection을 방지
        /// </summary>
        public void Insert(CommonCodeDto commonCode)
        {
            const string query = @"
                INSERT INTO dbo.CommonCode (GroupCode, DetailCode, CodeName, SortOrder, UseYn)
                VALUES (@GroupCode, @DetailCode, @CodeName, @SortOrder, @UseYn);";

            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@GroupCode", commonCode.GroupCode);
                command.Parameters.AddWithValue("@DetailCode", commonCode.DetailCode);
                command.Parameters.AddWithValue("@CodeName", commonCode.CodeName);
                command.Parameters.AddWithValue("@SortOrder", commonCode.SortOrder);
                command.Parameters.AddWithValue("@UseYn", commonCode.UseYn);

                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    throw new Exception("공통코드 등록 중 오류가 발생했습니다.", ex);
                }
            }
        }

        /// <summary>
        /// 그룹코드와 상세코드 조합이 이미 존재하는지 확인합니다. (중복 등록 방지용)
        /// </summary>
        public bool ExistsByGroupAndDetail(string groupCode, string detailCode)
        {
            const string query = @"
                SELECT COUNT(1)
                FROM dbo.CommonCode
                WHERE GroupCode = @GroupCode AND DetailCode = @DetailCode;";

            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@GroupCode", groupCode);
                command.Parameters.AddWithValue("@DetailCode", detailCode);

                try
                {
                    connection.Open();
                    int count = (int)command.ExecuteScalar();
                    return count > 0;
                }
                catch (SqlException ex)
                {
                    throw new Exception("공통코드 중복 확인 중 오류가 발생했습니다.", ex);
                }
            }
        }

        /// <summary>
        /// 기존 공통코드의 수정 가능 항목을 UPDATE 합니다. 식별 코드는 변경하지 않습니다.
        /// </summary>
        /// <exception cref="ArgumentException">수정 대상이 존재하지 않는 경우</exception>
        public void Update(CommonCodeDto commonCode)
        {
            const string query = @"
                UPDATE dbo.CommonCode
                SET CodeName = @CodeName,
                    SortOrder = @SortOrder,
                    UseYn = @UseYn
                WHERE CommonCodeId = @CommonCodeId;";

            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@CommonCodeId", commonCode.CommonCodeId);
                command.Parameters.AddWithValue("@CodeName", commonCode.CodeName);
                command.Parameters.AddWithValue("@SortOrder", commonCode.SortOrder);
                command.Parameters.AddWithValue("@UseYn", commonCode.UseYn);

                try
                {
                    connection.Open();

                    if (command.ExecuteNonQuery() == 0)
                    {
                        throw new ArgumentException("수정할 공통코드 정보를 찾을 수 없습니다. 목록을 다시 조회해주세요.");
                    }
                }
                catch (SqlException ex)
                {
                    throw new Exception("공통코드 수정 중 오류가 발생했습니다.", ex);
                }
            }
        }
    }
}
