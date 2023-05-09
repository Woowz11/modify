using Modify;
using System.Collections.Generic;
using UnityEngine;

public class Global_Modification_Editor : MonoBehaviour
{
    [Header("Дата модификации")]
    public static Mod_Data MD;
    public Mod_Data MD_NotStatic;

    [Header("Выбранный объект дата")]
    public Object_Data Selected_Object_Data = null;

    [Header("Основное меню моддинга")]
    public GameObject Modding_Screen = null;

    [Header("Редактор объекта")]
    public GameObject Object_Editor = null;
    [Header("Редактор оБъекта (Камера)")]
    public GameObject Object_Editor_Camera = null;

    public static Mod_Data Create_New_Mod_Data()
    {
        Mod_Data MD = new Mod_Data();
        MD.SetDate(); MD.SetDate(true);
        Dictionary<Language_Type, Language_Type_String> Name = new Dictionary<Language_Type, Language_Type_String>();
        Name.Add(MO.GetLanguage("Eng"), new Language_Type_String() { String = "New Modification" });
        Name.Add(MO.GetLanguage("Rus"), new Language_Type_String() { String = "Новая Модификация" });
        MD.SetN(Name);
        Dictionary<Language_Type, Language_Type_String> Description = new Dictionary<Language_Type, Language_Type_String>();
        Description.Add(MO.GetLanguage("Eng"), new Language_Type_String() { String = "Modification Description" });
        Description.Add(MO.GetLanguage("Rus"), new Language_Type_String() { String = "Описание Модификации" });
        MD.SetD(Description);
        MD.SetId();
        MD.name = MD.GetN()[MO.GetLanguage("Eng")].String;

        Global_Modification_Editor.MD = MD;
        return MD;
    }

    public void Awake()
    {
        if (MO.CON(Modding_Screen, "(Global_Modification_Editor): Отсутсвутет основное окно моддинга!"))
        {
            Modding_Screen.SetActive(true);
        }
        if (MO.CON(Object_Editor, "(Global_Modification_Editor): Отсутсвутет редактор объекта!"))
        {
            Object_Editor.SetActive(false);
        }
        if (MO.CON(Object_Editor_Camera, "(Global_Modification_Editor): Отсутсвутет редактор объекта (На камере)!"))
        {
            Object_Editor_Camera.SetActive(false);
        }
        if (MD == null)
        {
            Create_New_Mod_Data();
        }
        MD_NotStatic = MD;
    }

    public void Open_Object_In_Editor_Button()
    {
        if (Selected_Object_Data != null)
        {
            Modding_Screen.SetActive(false);
            Object_Editor.SetActive(true);
            Object_Editor_Camera.SetActive(true);

            Camera.main.GetComponent<Modding_Editor_Camera_Movement>().Set_Zero_Position();
        }
    }
}
