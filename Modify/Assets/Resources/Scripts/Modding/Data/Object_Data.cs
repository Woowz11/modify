using System.Collections.Generic;
using Modify;
using UnityEngine;

public class Object_Data : ScriptableObject
{
    public enum ObjectType { Physic_Object };

    public string Object = "";
    public ObjectType Type = ObjectType.Physic_Object;
    public Dictionary<Language_Type, Language_Type_String> Name;
    public Dictionary<Language_Type, Language_Type_String> Description;
    public string Date_Create = "", Date_Change = "";
    public string id = "0";

    public void SetId(Dictionary<Language_Type, Language_Type_String> custom = null)
    {
        id = System.DateTime.Now.ToBinary().ToString().Replace("-","") + "_" + (custom == null ? Name[MO.GetLanguage("Eng")].String : custom[MO.GetLanguage("Eng")].String);
    }

    public Object_Data Clone()
    {
        Object_Data cloned = new Object_Data();
        
        cloned.Object = Object;
        cloned.Type = Type;
        cloned.Name = Name;
        cloned.Description = Description;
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
