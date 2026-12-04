using System;
using Microsoft.Data.SqlClient;

namespace MonamiMes.WinForms.Repositories
{
    /// <summary>
    /// 트랜잭션 공통 처리: 성공하면 Commit, 실패하면 Rollback
    /// 비즈니스 검증 오류(ArgumentException)는 그대로, 그 외는 시스템 오류(Exception)로 전달
    /// </summary>
    internal static class DbTransactionRunner
    {
        public static T Run<T>(string errorMessage, Func<SqlConnection, SqlTransaction, T> work)
        {
            try
            {
                using (var connection = new SqlConnection(DbConfig.ConnectionString))
                {
                    connection.Open();

                    // using을 벗어날 때 Commit되지 않은 트랜잭션은 자동 Rollback
                    using (var transaction = connection.BeginTransaction())
                    {
                        T result = work(connection, transaction);
                        transaction.Commit();
                        return result;
                    }
                }
            }
            catch (ArgumentException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception(errorMessage, ex);
            }
        }

        public static SqlCommand Command(SqlConnection connection, SqlTransaction transaction, string query,
            params (string Name, object? Value)[] parameters)
        {
            var command = new SqlCommand(query, connection, transaction);

            foreach (var (name, value) in parameters)
            {
                command.Parameters.AddWithValue(name, value ?? DBNull.Value);
            }

            return command;
        }

        public static int Execute(SqlConnection connection, SqlTransaction transaction, string query,
            params (string Name, object? Value)[] parameters)
        {
            using (var command = Command(connection, transaction, query, parameters))
            {
                return command.ExecuteNonQuery();
            }
        }

        public static object? Scalar(SqlConnection connection, SqlTransaction transaction, string query,
            params (string Name, object? Value)[] parameters)
        {
            using (var command = Command(connection, transaction, query, parameters))
            {
                object? value = command.ExecuteScalar();
                return value == DBNull.Value ? null : value;
            }
        }
    }
}
