using UnityEngine;
using Modify;
using TMPro;
using System.Collections.Generic;
using System.Linq;

public class Create_New_Object_Additions : MonoBehaviour
{
    [HideInInspector]
    public Create_New_Object_VALUES CNOV = null;

    [Header("Выбранный язык")]
    public Language_Type Selected_Language;

    [Header("Фрагмент текста показывающий будущий текст описания")]
    public Convert_String_To_Description CSTD;

    public void Start()
    {
        SetLanguage(MO.GetLanguage("Eng"));
        Create_New_CNOV();
    }

    public void UpdateText(Language_Type LT)
    {
        string n = MO.GetStringFromLanguage(CNOV.Object_Name, LT.Abbreviated, "New Object");
        string d = MO.GetStringFromLanguage(CNOV.Object_Description, LT.Abbreviated, "Description Object");
        this.gameObject.transform.Find("Name").GetComponent<TMP_InputField>().text = n;
        this.gameObject.transform.Find("Description").GetComponent<TMP_InputField>().text = d;
        if (MO.CON(CSTD, "(Create_New_Object_Additions [UpdateText]): Нету компонента отвечающего за готовое описание!", MO.LogType.Warning))
        {
            CSTD.UpdateText(d);
        }
    }

    public void ChangeText(bool ItsDescription)
    {
        if (Selected_Language == null)
        {
            SetLanguage(MO.GetLanguage("Eng"));
        }
        TMP_InputField IF = this.gameObject.transform.Find((ItsDescription ? "Description" : "Name")).GetComponent<TMP_InputField>();
        if (ItsDescription)
        {
            Language_Type_String LTS = CNOV.Object_Description[Selected_Language];
            LTS.Custom = true;
            LTS.String = IF.text;

            if (MO.CON(CSTD, "(Create_New_Object_Additions [ChangeText]): Нету компонента отвечающего за готовое описание!", MO.LogType.Warning))
            {
                CSTD.UpdateText(IF.text);
            }
            CNOV.Object_Description[Selected_Language] = LTS;
        }
        else
        {
            Language_Type_String LTS = CNOV.Object_Name[Selected_Language];
            LTS.Custom = true;
            LTS.String = IF.text;
            CNOV.Object_Name[Selected_Language] = LTS;
        }
    }

    public Create_New_Object_VALUES Create_New_CNOV()
    {
        CNOV = new Create_New_Object_VALUES();

        CNOV.Object_Name.AddString(MO.GetLanguage("Eng"), "New Object");
        CNOV.Object_Name.AddString(MO.GetLanguage("Rus"), "Новый Объект");

        CNOV.Object_Description.AddString(MO.GetLanguage("Eng"), "Description Object");
        CNOV.Object_Description.AddString(MO.GetLanguage("Rus"), "Описание Объекта");

        return CNOV;
    }

    public Dictionary<Language_Type, Language_Type_String> Remove_Default(Dictionary<Language_Type, Language_Type_String> list, string default_ = "", bool DeleteEng = false)
    {
        Dictionary<Language_Type, Language_Type_String> result = new Dictionary<Language_Type, Language_Type_String>();
        for (int i = 0; i < list.Count; i++)
        {
            if (list.Keys.ElementAt(i).Abbreviated == "Eng")
            {
                if (DeleteEng == false)
                {
                    result.Add(list.Keys.ElementAt(i), list.Values.ElementAt(i));
                }
                else
                {
                    if (list.Values.ElementAt(i).String != default_)
                    {

                        result.Add(list.Keys.ElementAt(i), list.Values.ElementAt(i));

                    }
                }
            }
            else
            {
                if (list.Values.ElementAt(i).String != default_)
                {

                    result.Add(list.Keys.ElementAt(i), list.Values.ElementAt(i));

                }
            }
        }

        return result;
    }

    public void Save_Data(GameObject obj, Create_New_Object_VALUES CN)
    {
        Object_Data OD = obj.GetComponent<Object_Data_Saved>().OD;
        if (OD == null)
        {
            OD = new Object_Data();
            OD.SetDate(true);
            OD.SetId(CN.Object_Name);
        }
        OD.SetN(Remove_Default(CN.Object_Name, "New Object"));
        OD.SetD(Remove_Default(CN.Object_Description, "Description Object"));
        OD.SetDate();
        OD.name = CN.Object_Name[MO.GetLanguage("Eng")].String;
        obj.GetComponent<Object_Data_Saved>().OD = OD;
    }

    public void Load_CNOV_from_Object(GameObject obj, bool Clone = false)
    {
        Object_Data Obj_dat = obj.GetComponent<Object_Data_Saved>().OD;
        Dictionary<Language_Type, Language_Type_String> list = new Dictionary<Language_Type, Language_Type_String>();
        if (Clone)
        {
            for (int i = 0; i < Obj_dat.GetN().Count; i++)
            {
                list.Add(Obj_dat.GetN().Keys.ElementAt(i), new Language_Type_String() { String = Obj_dat.GetN().Values.ElementAt(i).String + " (Clone)", Custom = true });
            }

        }
        else
        {
            list = Obj_dat.GetN();
        }
        CNOV = new Create_New_Object_VALUES() { Object_Name = list, Object_Description = Obj_dat.GetD() };
    }

    public void SetLanguage(Language_Type LT)
    {
        Selected_Language = LT;
    }

    public void SetLanguageBase(Language_Type LT)
    {
        this.gameObject.transform.Find("C_Select_Language").GetComponent<C_Select_Language_Script>().SelectLanguage(LT);
        SetLanguage(LT);
    }

    public void FixedUpdate()
    {
        SetLanguage(this.gameObject.transform.Find("C_Select_Language").GetComponent<C_Select_Language_Script>().Selected_Language);
    }
}
