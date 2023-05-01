using System.Collections.Generic;
using UnityEngine;

public class Object_Data
{
    public enum ObjectType {Physic_Object};

    public string Object = "";
    public ObjectType Type = ObjectType.Physic_Object;
    public Dictionary<Language_Type,Language_Type_String> Name;
    public Dictionary<Language_Type,Language_Type_String> Description;
    public string Date_Create = "", Date_Change = "";
}
