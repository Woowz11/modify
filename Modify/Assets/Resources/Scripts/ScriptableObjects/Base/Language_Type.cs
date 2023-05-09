using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "New_Language_Type", menuName = "Modify/ScriptableObject/Language_Type")]
public class Language_Type : ScriptableObject
{
    public string Name_eng = "Test"; /*Название языка на английском*/
    public string Name = "Test (In Test)"; /*Название языка на этом языке*/
    public string Abbreviated = "Tes"; /*Сокрщённое название языка*/
    public Texture2D Flag = null; /*Флаг страны*/
}

public class Language_Type_String : ScriptableObject
{
    public string String = "New String";
    public bool Custom = false;
}
