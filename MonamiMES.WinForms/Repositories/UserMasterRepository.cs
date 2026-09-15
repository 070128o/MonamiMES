using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.SqlClient;
using MonamiMes.WinForms.Models;

namespace MonamiMes.WinForms.Repositories
{
    /// <summary>
    /// UserMaster 테이블에 대한 순수 CRUD(ADO.NET 기반) 로직을 담당하는 Repository 클래스입니다.
    /// 시스템 로그인 및 사용자 정보를 다룹니다.
    /// </summary>
    public class UserMasterRepository
    {
        /// <summary>
        /// 사용 여부(UseYn='Y')인 사용자 전체 목록을 로그인아이디 기준으로 조회합니다.
        /// (Password 컬럼은 보안상 조회 결과에 포함하지 않습니다)
        /// </summary>
        public List<UserMasterDto> GetAll()
        {
            var resultList = new List<UserMasterDto>();

            const string query = @"
                SELECT UserId, LoginId, UserName, Department, UseYn, CreatedDate
                FROM dbo.UserMaster
                WHERE UseYn = 'Y'
                ORDER BY LoginId;";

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
                            var dto = new UserMasterDto
                            {
                                UserId = reader.GetInt32(reader.GetOrdinal("UserId")),
                                LoginId = reader.GetString(reader.GetOrdinal("LoginId")),
                                UserName = reader.GetString(reader.GetOrdinal("UserName")),
                                Department = reader.IsDBNull(reader.GetOrdinal("Department"))
                                    ? null
                                    : reader.GetString(reader.GetOrdinal("Department")),
                                UseYn = reader.GetString(reader.GetOrdinal("UseYn")),
                                CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate"))
                            };
                            resultList.Add(dto);
                        }
                    }
                }
                catch (SqlException ex)
                {
                    throw new Exception("사용자 목록 조회 중 오류가 발생했습니다.", ex);
                }
            }

            return resultList;
        }

        /// <summary>
        /// 새로운 사용자를 등록합니다. 비밀번호는 반드시 해시 처리된 값이 전달되어야 합니다.
        /// </summary>
        public void Insert(UserMasterDto user)
        {
            const string query = @"
                INSERT INTO dbo.UserMaster (LoginId, UserName, Password, Department, UseYn)
                VALUES (@LoginId, @UserName, @Password, @Department, @UseYn);";

            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@LoginId", user.LoginId);
                command.Parameters.AddWithValue("@UserName", user.UserName);
                command.Parameters.AddWithValue("@Password", user.Password);
                command.Parameters.AddWithValue("@Department", (object?)user.Department ?? DBNull.Value);
                command.Parameters.AddWithValue("@UseYn", user.UseYn);

                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    throw new Exception("사용자 등록 중 오류가 발생했습니다.", ex);
                }
            }
        }

        /// <summary>
        /// 로그인 아이디가 이미 존재하는지 확인합니다. (중복 등록 방지용)
        /// </summary>
        public bool ExistsByLoginId(string loginId)
        {
            const string query = @"
                SELECT COUNT(1)
                FROM dbo.UserMaster
                WHERE LoginId = @LoginId;";

            using (var connection = new SqlConnection(DbConfig.ConnectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@LoginId", loginId);

                try
                {
                    connection.Open();
                    int count = (int)command.ExecuteScalar();
                    return count > 0;
                }
                catch (SqlException ex)
                {
                    throw new Exception("로그인 아이디 중복 확인 중 오류가 발생했습니다.", ex);
                }
            }
        }

        /// <summary>
        /// 비밀번호 원문(평문)을 SHA256으로 해시하여 반환하는 정적 유틸리티 메서드입니다.
        /// 등록 시와 로그인 검증 시 모두 이 메서드를 통해 동일한 방식으로 변환한 뒤 비교합니다.
        /// </summary>
        public static string HashPassword(string plainPassword)
        {
            using (var sha256 = SHA256.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(plainPassword);
                byte[] hashBytes = sha256.ComputeHash(inputBytes);

                var sb = new StringBuilder();
                foreach (byte b in hashBytes)
                {
                    sb.Append(b.ToString("x2")); // 2자리 16진수 문자열로 변환 ex) "1a", "ff"
                }

                return sb.ToString();
            }
        }
    }
}