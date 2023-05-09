using System.Collections.Generic;
using Modify;
using UnityEngine;

public class Object_Data : ScriptableObject
{
    public enum ObjectType { Physic_Object };

    public string Object = "";
    public ObjectType Type = ObjectType.Physic_Object;
    public Language_Type[] Name_LT;
    public Language_Type_String[] Name_LTS;
    public Language_Type[] Description_LT;
    public Language_Type_String[] Description_LTS;
    public string Date_Create = "", Date_Change = "";
    public string id = "0";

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

    public void SetN(Dictionary<Language_Type, Language_Type_String> list)/*Поставить имя объекта*/
    {
        SetNameOrDescription(list);
    }

    public void SetD(Dictionary<Language_Type, Language_Type_String> list)/*Поставить описание объекта*/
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

    public Dictionary<Language_Type, Language_Type_String> GetN()/*Получить имя объекта*/
    {
        return GetNameOrDescription();
    }
    public Dictionary<Language_Type, Language_Type_String> GetD()/*Получить описание объекта*/
    {
        return GetNameOrDescription(false);
    }

    public void SetId(Dictionary<Language_Type, Language_Type_String> custom = null)
    {
        id = System.DateTime.Now.ToBinary().ToString().Replace("-", "") + "_" + (custom == null ? GetN()[MO.GetLanguage("Eng")].String : custom[MO.GetLanguage("Eng")].String);
    }

    public Object_Data Clone()
    {
        Object_Data cloned = new Object_Data();

        cloned.Object = Object;
        cloned.Type = Type;
        cloned.Name_LT = Name_LT;
        cloned.Name_LTS = Name_LTS;
        cloned.Description_LT = Description_LT;
        cloned.Description_LTS = Description_LTS;
        cloned.Date_Create = Date_Create;
        cloned.Date_Change = Date_Change;
        cloned.id = id;

        return cloned;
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
