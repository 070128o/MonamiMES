using System;
using System.Windows.Forms;
using MonamiMes.WinForms.Models;

namespace MonamiMes.WinForms.UI
{
    /// <summary>
    /// 소속공정 콤보박스를 "공정명 (한글 공정구분)"으로 표시
    /// 저장에 쓰는 값은 바꾸지 않고 표시 텍스트만 변환
    /// </summary>
    public partial class FormEquipmentMaster
    {
        protected override void OnLoad(EventArgs e)
        {
            // 기존 Load 이벤트에서 콤보박스가 채워진 뒤 표시 형식을 적용
            base.OnLoad(e);

            cmbProcess.Format += cmbProcess_Format;
            cmbProcess.DropDownWidth = 220;
            cmbProcess.Width = 180;

            // 이미 바인딩된 항목을 다시 그림
            cmbProcess.FormattingEnabled = false;
            cmbProcess.FormattingEnabled = true;
        }

        private void cmbProcess_Format(object? sender, ListControlConvertEventArgs e)
        {
            if (e.ListItem is ProcessMasterDto process)
            {
                // ex) 사출1공정 (사출)
                e.Value = $"{process.ProcessName} ({process.ProcessTypeName})";
            }
            else if (e.Value is string code)
            {
                e.Value = ProcessTypeCode.ToName(code);
            }
        }
    }
}
