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

    public void Create_New_CNOV()
    {
        CNOV = new Create_New_Object_VALUES();

        CNOV.Object_Name.Add(MO.GetLanguage("Eng"),"New Object");
        CNOV.Object_Name.Add(MO.GetLanguage("Rus"),"Новый Объект");

        CNOV.Object_Description.Add(MO.GetLanguage("Eng"),"Description Object");
        CNOV.Object_Description.Add(MO.GetLanguage("Rus"),"Описание Объекта");
    }

    public void Load_CNOV_from_Object(GameObject obj)
    {

    }
}
