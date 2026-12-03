using System.Collections.Generic;

namespace MonamiMes.WinForms.Models
{
    /// <summary>
    /// 품목구분의 DB 저장값(코드)과 화면 표시명(한글)을 한 곳에서 관리
    /// DB에는 코드(RAW/SEMI/FINISHED)를 그대로 저장하므로 데이터 마이그레이션이 필요 없음
    /// </summary>
    public static class ItemTypeCode
    {
        public const string Raw = "RAW";
        public const string Semi = "SEMI";
        public const string Finished = "FINISHED";

        /// <summary>
        /// 콤보박스 바인딩용 목록
        /// </summary>
        public static List<ItemTypeOption> GetOptions()
        {
            return new List<ItemTypeOption>
            {
                new ItemTypeOption { Code = Raw, Name = ToName(Raw) },
                new ItemTypeOption { Code = Semi, Name = ToName(Semi) },
                new ItemTypeOption { Code = Finished, Name = ToName(Finished) }
            };
        }

        /// <summary>
        /// 코드를 한글명으로 변환 ex) RAW → 원자재
        /// </summary>
        public static string ToName(string code)
        {
            return code switch
            {
                Raw => "원자재",
                Semi => "반제품",
                Finished => "완제품",
                _ => code
            };
        }

        public static bool IsValid(string code)
        {
            return code == Raw || code == Semi || code == Finished;
        }
    }

    public class ItemTypeOption
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
    }
}
