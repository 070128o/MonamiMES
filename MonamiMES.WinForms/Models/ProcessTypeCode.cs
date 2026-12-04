using System.Collections.Generic;

namespace MonamiMes.WinForms.Models
{
    /// <summary>
    /// 공정구분의 DB 저장값(코드)과 화면 표시명(한글)을 한 곳에서 관리
    /// DB에는 코드(INJECTION/ASSEMBLY)를 그대로 저장
    /// </summary>
    public static class ProcessTypeCode
    {
        public const string Injection = "INJECTION";
        public const string Assembly = "ASSEMBLY";

        /// <summary>
        /// 콤보박스 바인딩용 목록
        /// </summary>
        public static List<ProcessTypeOption> GetOptions()
        {
            return new List<ProcessTypeOption>
            {
                new ProcessTypeOption { Code = Injection, Name = ToName(Injection) },
                new ProcessTypeOption { Code = Assembly, Name = ToName(Assembly) }
            };
        }

        /// <summary>
        /// 코드를 한글명으로 변환 ex) INJECTION → 사출
        /// </summary>
        public static string ToName(string code)
        {
            return code switch
            {
                Injection => "사출",
                Assembly => "조립/검사",
                _ => code
            };
        }

        public static bool IsValid(string code)
        {
            return code == Injection || code == Assembly;
        }
    }

    public class ProcessTypeOption
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
    }
}
