using UnityEngine;
using System.Collections.Generic;
using Modify;
using System;

public class Mod_Data : ScriptableObject
{
    public string Code = "";
    public string Author = "";
    public string Version = "0.0.0";
    public string id = "0";
    public Texture2D Icon = null;
    public Language_Type[] Name_LT;
    public Language_Type_String[] Name_LTS;
    public Language_Type[] Description_LT;
    public Language_Type_String[] Description_LTS;
    public bool CanOtherModificationsTakeThisModification = true;/*Могут ли разработчики других модов использовать этот мод для воровства объектов*/
    public string Date_Create = "";
    public string Date_Change = "";

    public static Mod_Data Get()
    {
        Global_Modification_Editor GME = FindObjectOfType<Global_Modification_Editor>() as Global_Modification_Editor;
        if (MO.CON(GME, "(Mod_Data [Get]): Нету глобального скрипта модинга!"))
        {
            return GME.MD;
        }
        return null;
    }

    public void SetNameOrDescription(Dictionary<Language_Type, Language_Type_String> list, bool name = true)
    {
        if (name)
        {
            Name_LT = list.Keys.ToArray();
            Name_LTS = list.Values.ToArray();
        }
        else
        {
            Description_LT = list.Keys.ToArray();
            Description_LTS = list.Values.ToArray();
        }
    }

    public Mod_Data Clone()
    {
        Mod_Data Cloned = new Mod_Data();

        Cloned.Code = Code;
        Cloned.Author = Author;
        Cloned.Version = Version;
        Cloned.id = id;
        Cloned.Icon = Icon;
        Cloned.Name_LT = Name_LT;
        Cloned.Name_LTS = Name_LTS.CloneModify();
        Cloned.Description_LT = Description_LT;
        Cloned.Description_LTS = Description_LTS.CloneModify();
        Cloned.CanOtherModificationsTakeThisModification = CanOtherModificationsTakeThisModification;
        Cloned.Date_Change = Date_Change;
        Cloned.Date_Create = Date_Create;

        return Cloned;
    }

    public void SetN(Dictionary<Language_Type, Language_Type_String> list)/*Поставить имя мода*/
    {
        SetNameOrDescription(list);
    }

    public void SetD(Dictionary<Language_Type, Language_Type_String> list)/*Поставить описание мода*/
    {
        SetNameOrDescription(list, false);
    }


    public Dictionary<Language_Type, Language_Type_String> GetNameOrDescription(bool name = true)
    {
        return MO.ConvertToDictionaryFromArrays((name ? Name_LT : Description_LT), (name ? Name_LTS : Description_LTS));
    }

    public Dictionary<Language_Type, Language_Type_String> GetN()/*Получить имя мода*/
    {
        return GetNameOrDescription();
    }
    public Dictionary<Language_Type, Language_Type_String> GetD()/*Получить описание мода*/
    {
        return GetNameOrDescription(false);
    }

    public void SetId(Dictionary<Language_Type, Language_Type_String> custom = null)
    {
        id = System.DateTime.Now.ToBinary().ToString().Replace("-", "") + "_" + (custom == null ? GetN()[MO.GetLanguage("Eng")].String : custom[MO.GetLanguage("Eng")].String);
    }

    public void SetDate(bool ThisCreate = false)
    {
        DateTime time = TimeZoneInfo.ConvertTime(DateTime.Now.ToUniversalTime(), TimeZoneInfo.FindSystemTimeZoneById("Russian Standard Time"));
        string date = time.Hour + ":" + time.Minute + ":" + time.Second + " [" + time.Date.Day + "." + time.Date.Month + "." + time.Date.Year + "]";
        if (ThisCreate)
        {
            Date_Create = date;
        }
        else
        {
            Date_Change = date;
        }
    }
}
