namespace MonamiMes.WinForms.Repositories
{
    /// <summary>
    /// 데이터베이스 연결 문자열을 중앙에서 관리하는 정적 클래스
    /// window인증을 사용해 sql서버 접속
    /// </summary>
    public static class DbConfig {

        ///summary>
        ///데이터베이스 연결 문자열
        ///</summary>
        public const string ConnectionString =
            "Server=localhost;Database=MonamiMesDb;Integrated Security=True;TrustServerCertificate=True;";
    }
}
