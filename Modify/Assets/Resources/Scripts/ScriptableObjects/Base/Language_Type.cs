using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "New_Language_Type", menuName = "Modify/ScriptableObject/Language_Type")]
public class Language_Type : ScriptableObject
{
    public string name_eng = "Test";/*Название языка на английском*/
    public string name = "Test (In Test)";/*Название языка на русском*/
    public string abbreviated = "Tes";/*Сокрщённое название языка*/
    public Image flag = null;/*Флаг страны для языка*/
}
