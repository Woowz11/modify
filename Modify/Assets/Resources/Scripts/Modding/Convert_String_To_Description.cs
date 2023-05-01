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

        result = result.Replace("{n}","\n");

        return result;
    }

    public void UpdateText(string text)
    {
        if (MO.CON(Make_Text_Here, "(Convert_String_To_Description [UpdateText]): Некуда применять текст!", MO.LogType.Warning))
        {
            Make_Text_Here.text = MakeStringToDescription(text);
        }
        if (Total_Symbols != null)
        {
            Total_Symbols.text = Total_Symbols_string.Replace("{0}",text.ToCharArray().Length.ToString());
        }
    }
}
