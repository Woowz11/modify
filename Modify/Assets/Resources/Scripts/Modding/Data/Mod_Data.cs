using UnityEngine;
using System.Collections.Generic;
using Modify;
public class Mod_Data : ScriptableObject
{
    public string Code = "";
    public string Author = "";
    public string Version = "0.0.0";
    public string id = "0";
    public Language_Type[] Name_LT;
    public Language_Type_String[] Name_LTS;
    public Language_Type[] Description_LT;
    public Language_Type_String[] Description_LTS;
    public bool CanOtherModificationsTakeThisModification = true;/*Могут ли разработчики других модов использовать этот мод для воровства объектов*/
    public string Date_Create = "";
    public string Date_Change = "";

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
        Dictionary<Language_Type, Language_Type_String> NewDictionary = new Dictionary<Language_Type, Language_Type_String>();

        Language_Type[] LT = (name ? Name_LT : Description_LT);
        Language_Type_String[] LTS = (name ? Name_LTS : Description_LTS);

        for (int i = 0; i < LT.Length; i++)
        {
            NewDictionary.Add(LT[i], LTS[i]);
        }

        return NewDictionary;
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
        string date = System.DateTime.Now.Hour + ":" + System.DateTime.Now.Minute + ":" + System.DateTime.Now.Second + " [" + System.DateTime.Now.Date.Day + "." + System.DateTime.Now.Date.Month + "." + System.DateTime.Now.Date.Year + "]";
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
