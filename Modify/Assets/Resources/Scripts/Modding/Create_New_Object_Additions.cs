using UnityEngine;
using Modify;
using TMPro;

public class Create_New_Object_Additions : MonoBehaviour
{
    [HideInInspector]
    public Create_New_Object_VALUES CNOV = null;

    public void Start()
    {
        Create_New_CNOV();
    }

    public void UpdateText(Language_Type LT)
    {
        this.gameObject.transform.Find("Name").GetComponent<TMP_InputField>().text = MO.GetStringFromLanguage(CNOV.Object_Name,LT.Abbreviated,"New Object ("+LT.Name_eng+")");
        this.gameObject.transform.Find("Description").GetComponent<TMP_InputField>().text = MO.GetStringFromLanguage(CNOV.Object_Description,LT.Abbreviated,"New Description ("+LT.Name_eng+")");
    }

    public Create_New_Object_VALUES Create_New_CNOV()
    {
        CNOV = new Create_New_Object_VALUES();

        CNOV.Object_Name.Add(MO.GetLanguage("Eng"),"New Object");
        CNOV.Object_Name.Add(MO.GetLanguage("Rus"),"Новый Объект");

        CNOV.Object_Description.Add(MO.GetLanguage("Eng"),"Description Object");
        CNOV.Object_Description.Add(MO.GetLanguage("Rus"),"Описание Объекта");

        return CNOV;
    }

    public void Save_Data(GameObject obj, Create_New_Object_VALUES CN)
    {
        Object_Data OD = obj.GetComponent<Base_Value>().GetValue<Object_Data>(1);
        string time = System.DateTime.Now.Hour+":"+System.DateTime.Now.Minute+":"+System.DateTime.Now.Second+" ["+System.DateTime.Now.Date.Day+"."+System.DateTime.Now.Date.Month+"."+System.DateTime.Now.Date.Year+"]";
        if (OD == null)
        {
            OD = new Object_Data(){Date_Create = time};
        }
        OD.Name = CN.Object_Name;
        OD.Description = CN.Object_Description;
        OD.Date_Change = time;
        obj.GetComponent<Base_Value>().SetValue(1,OD);
    }

    public void Load_CNOV_from_Object(GameObject obj)
    {

    }
}
