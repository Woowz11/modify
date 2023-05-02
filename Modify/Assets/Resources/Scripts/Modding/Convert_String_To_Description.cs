using UnityEngine;
using TMPro;
using Modify;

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

        result = result.Replace("{n}", "\n");

        result = result.Replace("{c.r}", "<color=#E22626>");/*Red*/
        result = result.Replace("{c.g}", "<color=#3DC63F>");/*Green*/
        result = result.Replace("{c.b}", "<color=#371BC4>");/*Blue*/
        result = result.Replace("{c.y}", "<color=#E5B300>");/*Yellow*/
        result = result.Replace("{c.w}", "<color=#E2E2E2>");/*White*/
        result = result.Replace("{c.bl}", "<color=#111111>");/*Black*/
        result = result.Replace("{c.p}", "<color=#7500C4>");/*Purple*/
        result = result.Replace("{c.pi}", "<color=#E28ACE>");/*Pink*/
        result = result.Replace("{c.o}", "<color=#E27C00>");/*Orange*/
        result = result.Replace("{c.c}", "<color=#428E9E>");/*Cyan*/
        result = result.Replace("{c.lr}", "<color=#E09898>");/*Light Red*/
        result = result.Replace("{c.lg}", "<color=#A6DDAD>");/*Light Green*/
        result = result.Replace("{c.lb}", "<color=#B3B3DB>");/*Light Blue*/
        result = result.Replace("{c.ly}", "<color=#F7E5C3>");/*Light Yellow*/
        result = result.Replace("{c.lo}", "<color=#F4BA7F>");/*Light Orange*/
        result = result.Replace("{c.m}", "<color=#E000BE>");/*Magenta*/
        result = result.Replace("{c.stop}", "</color>");/*Reset Color*/

        result = result.Replace("{b}", "<b>").Replace("{bold}", "<b>");
        result = result.Replace("{b.stop}", "</b>".Replace("{bold.stop}", "</b>"));
        result = result.Replace("{i}", "<i>").Replace("{italic}", "<i>");
        result = result.Replace("{i.stop}", "</i>").Replace("{italic.stop}", "</i>");
        result = result.Replace("{s}", "<s>").Replace("{strike}", "<s>");
        result = result.Replace("{strike.stop}", "</s>").Replace("{strike.stop}", "</s>");
        result = result.Replace("{u}", "<u>").Replace("{underline}", "<u>");
        result = result.Replace("{u.stop}", "</u>").Replace("{underline.stop}", "</u>");

        return result + "</color>";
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
