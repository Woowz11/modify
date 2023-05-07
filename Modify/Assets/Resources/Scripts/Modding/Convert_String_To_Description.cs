using UnityEngine;
using TMPro;
using Modify;
using System;

public class Convert_String_To_Description : MonoBehaviour
{
    [Header("Где будет изменятся текст под описание")]
    public TextMeshProUGUI Make_Text_Here;

    [Header("Показывает кол-во символов в описании [Используй {0} для обозначения цифр]")]
    public TextMeshProUGUI Total_Symbols = null;

    private string savedText = "";
    private string Total_Symbols_string = "";

    private void Awake()
    {
        if (Total_Symbols != null)
        {
            Total_Symbols_string = Total_Symbols.text;
        }
    }

    public static string MakeStringToDescription(string text)
    {
        string result = text.RemoveTextMeshProTags();
        string stopallcolor = "</color></color></color></color></color></color></color></color></color></color></color></color></color></color></color></color></color></color></color></color></color></color></color></color>";

        result = result.Replace("{n}", "\n", StringComparison.OrdinalIgnoreCase);

        result = result.Replace("{c.r}", "<color=#E22626>", StringComparison.OrdinalIgnoreCase);/*Red*/
        result = result.Replace("{c.g}", "<color=#3DC63F>", StringComparison.OrdinalIgnoreCase);/*Green*/
        result = result.Replace("{c.b}", "<color=#371BC4>", StringComparison.OrdinalIgnoreCase);/*Blue*/
        result = result.Replace("{c.y}", "<color=#E5B300>", StringComparison.OrdinalIgnoreCase);/*Yellow*/
        result = result.Replace("{c.w}", "<color=#E2E2E2>", StringComparison.OrdinalIgnoreCase);/*White*/
        result = result.Replace("{c.bl}", "<color=#111111>", StringComparison.OrdinalIgnoreCase);/*Black*/
        result = result.Replace("{c.p}", "<color=#7500C4>", StringComparison.OrdinalIgnoreCase);/*Purple*/
        result = result.Replace("{c.pi}", "<color=#E28ACE>", StringComparison.OrdinalIgnoreCase);/*Pink*/
        result = result.Replace("{c.o}", "<color=#E27C00>", StringComparison.OrdinalIgnoreCase);/*Orange*/
        result = result.Replace("{c.c}", "<color=#428E9E>", StringComparison.OrdinalIgnoreCase);/*Cyan*/
        result = result.Replace("{c.lc}", "<color=#23A3FF>", StringComparison.OrdinalIgnoreCase);/*Light Cyan (Голубой)*/
        result = result.Replace("{c.lr}", "<color=#E09898>", StringComparison.OrdinalIgnoreCase);/*Light Red*/
        result = result.Replace("{c.lg}", "<color=#A6DDAD>", StringComparison.OrdinalIgnoreCase);/*Light Green*/
        result = result.Replace("{c.lb}", "<color=#B3B3DB>", StringComparison.OrdinalIgnoreCase);/*Light Blue*/
        result = result.Replace("{c.ly}", "<color=#F7E5C3>", StringComparison.OrdinalIgnoreCase);/*Light Yellow*/
        result = result.Replace("{c.lo}", "<color=#F4BA7F>", StringComparison.OrdinalIgnoreCase);/*Light Orange*/
        result = result.Replace("{c.m}", "<color=#E000BE>", StringComparison.OrdinalIgnoreCase);/*Magenta*/
        result = result.Replace("{c.stop}", "</color>", StringComparison.OrdinalIgnoreCase);/*Reset Color*/
        result = result.Replace("{c.stop.all}", stopallcolor, StringComparison.OrdinalIgnoreCase);/*Reset All Color*/

        result = result.Replace("{b}", "<b>", StringComparison.OrdinalIgnoreCase).Replace("{bold}", "<b>", StringComparison.OrdinalIgnoreCase);
        result = result.Replace("{b.stop}", "</b>", StringComparison.OrdinalIgnoreCase).Replace("{bold.stop}", "</b>", StringComparison.OrdinalIgnoreCase);
        result = result.Replace("{i}", "<i>", StringComparison.OrdinalIgnoreCase).Replace("{italic}", "<i>", StringComparison.OrdinalIgnoreCase);
        result = result.Replace("{i.stop}", "</i>", StringComparison.OrdinalIgnoreCase).Replace("{italic.stop}", "</i>", StringComparison.OrdinalIgnoreCase);
        result = result.Replace("{s}", "<s>", StringComparison.OrdinalIgnoreCase).Replace("{strike}", "<s>", StringComparison.OrdinalIgnoreCase);
        result = result.Replace("{strike.stop}", "</s>", StringComparison.OrdinalIgnoreCase).Replace("{strike.stop}", "</s>", StringComparison.OrdinalIgnoreCase);
        result = result.Replace("{u}", "<u>", StringComparison.OrdinalIgnoreCase).Replace("{underline}", "<u>", StringComparison.OrdinalIgnoreCase);
        result = result.Replace("{u.stop}", "</u>", StringComparison.OrdinalIgnoreCase).Replace("{underline.stop}", "</u>", StringComparison.OrdinalIgnoreCase);

        return result + stopallcolor;
    }

    public void UpdateText(string text)
    {
        if (MO.CON(Make_Text_Here, "(Convert_String_To_Description [UpdateText]): Некуда применять текст!", MO.LogType.Warning))
        {
            Make_Text_Here.text = MakeStringToDescription(text);
        }
        if (Total_Symbols != null)
        {
            Total_Symbols.text = Total_Symbols_string.Replace("{0}", text.ToCharArray().Length.ToString());
        }
    }
}
