using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using MonamiMes.WinForms.Models;

namespace MonamiMes.WinForms.Repositories
{
    /// <summary>
    /// LotMaster 테이블에 대한 순수 CRUD(ADO.NET 기반) 로직을 담당하는 Repository 클래스입니다.
    /// </summary>
    public class LotMasterRepository
    {
        /// <summary>
        /// LOT 번호가 이미 존재하는지 확인합니다. (중복 등록 방지용)
        /// </summary>
        public bool ExistsByLotNo(string lotNo)
        {
            const string query = @"
                SELECT COUNT(1)
                FROM dbo.LotMaster
                WHERE LotNo = @LotNo;";

            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@LotNo", lotNo);

                try
                {
                    connection.Open();
                    int count = (int)command.ExecuteScalar();
                    return count > 0;
                }
                catch (SqlException ex)
                {
                    throw new Exception("LOT번호 중복 확인 중 오류가 발생했습니다.", ex);
                }
            }
        }
    }
}