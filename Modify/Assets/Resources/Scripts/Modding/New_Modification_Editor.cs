using UnityEngine;
using UnityEngine.UI;
using Modify;
using System.Collections.Generic;
using TMPro;
using System.Linq;

public class Create_New_Object_VALUES
{
    public Dictionary<Language_Type, Language_Type_String> Object_Name = new Dictionary<Language_Type, Language_Type_String>();
    public Dictionary<Language_Type, Language_Type_String> Object_Description = new Dictionary<Language_Type, Language_Type_String>();
}

public class New_Modification_Editor : MonoBehaviour
{
    [Header("(P) Выбранный объект из списка")]
    [SerializeField]
    private GameObject SelectedObject_In_Group = null;

    [Header("Менюшка при удалении объекта")]
    public GameObject Destroy_Object_UI = null;

    [Header("Менюшка при выборе объекта")]
    public GameObject SelectedObject_UI = null;

    [Header("Менюшка при создании объекта")]
    public Create_New_Object_Additions Create_New_Object_UI;

    [Header("Задний чёрный прозрачный фон")]
    public GameObject Background_black = null;

    [Header("Глобальный скрипт модификации")]
    public Global_Modification_Editor GME;

    [Header("Менюшка при изменении переменных в модификации")]
    public GameObject Modification_Editor_UI = null;

    private Mod_Data MD_;
    private void Awake()
    {
        SelectedObject_In_Group = null;

        if (MO.CON(SelectedObject_UI, "(New_Modification_Editor): Менюшка при выборе объекта не назначена!"))
        {
            SelectedObject_UI.SetActive(false);
        }

        if (MO.CON(Background_black, "(New_Modification_Editor): Чёрный прозрачный фон не назначен!"))
        {
            Background_black.SetActive(false);
        }

        if (MO.CON(Create_New_Object_UI, "(New_Modification_Editor): Менюшка при создании объекта не назначена!"))
        {
            Create_New_Object_UI.gameObject.SetActive(false);
        }

        if (MO.CON(Destroy_Object_UI, "(New_Modification_Editor): Менюшка при удалении объекта не назначена!"))
        {
            Destroy_Object_UI.gameObject.SetActive(false);
        }
        if (MO.CON(GME, "(New_Modification_Editor): Глобальный скрипт моддинга не назначен!"))
        {
            Debug.Log("(New_Modification_Editor): GME загружен!");
        }
        if (MO.CON(Modification_Editor_UI, "(New_Modification_Editor): Менюшка изменения переменных в модификации не назначена!"))
        {
            Modification_Editor_UI.gameObject.SetActive(false);
        }
    }

    private void Set_Values_On_Create_New_Object_UI(Create_New_Object_VALUES CNOV)
    {
        Create_New_Object_UI.gameObject.transform.Find("Name").GetComponent<TMP_InputField>().text = CNOV.Object_Name[MO.GetLanguage("Eng")].String;
        Create_New_Object_UI.gameObject.transform.Find("Description").GetComponent<TMP_InputField>().text = CNOV.Object_Description[MO.GetLanguage("Eng")].String;
        Create_New_Object_UI.SetLanguageBase(MO.GetLanguage("Eng"));
        Create_New_Object_UI.ChangeText(false);
        Create_New_Object_UI.ChangeText(true);
    }
    public void ChangeText_ModData_Author()
    {
        MD_.Author = Modification_Editor_UI.transform.Find("Author").GetComponent<TMP_InputField>().text;
    }
    public void ChangeText_ModData(bool ItsDescription)
    {
        Language_Type Selected_Language = Modification_Editor_UI.transform.Find("C_Select_Language").GetComponent<C_Select_Language_Script>().Selected_Language;
        if (Selected_Language == null)
        {
            Selected_Language = MO.GetLanguage("Eng");
        }
        TMP_InputField IF = Modification_Editor_UI.transform.Find((ItsDescription ? "Description" : "Name")).GetComponent<TMP_InputField>();
        if (ItsDescription)
        {
            Language_Type_String LTS = MD_.GetD().GetLStringFormLanguage(Selected_Language);
            LTS.Custom = true;
            LTS.String = IF.text;

            Modification_Editor_UI.transform.Find("Background").Find("description_result").GetComponent<Convert_String_To_Description>().UpdateText(IF.text);
        }
        else
        {
            Language_Type_String LTS = MD_.GetN().GetLStringFormLanguage(Selected_Language);
            LTS.Custom = true;
            LTS.String = IF.text;
        }
    }

    public void UpdateText_ModData(Language_Type LT)
    {
        string n = MO.GetStringFromLanguage(Mod_Data.Get().GetN(), LT.Abbreviated, "New Modification");
        string d = MO.GetStringFromLanguage(Mod_Data.Get().GetD(), LT.Abbreviated, "Modification Description");
        Modification_Editor_UI.transform.Find("Name").GetComponent<TMP_InputField>().text = n;
        Modification_Editor_UI.transform.Find("Description").GetComponent<TMP_InputField>().text = d;
        if (MO.CON(Modification_Editor_UI.transform.Find("Background").Find("description_result").GetComponent<Convert_String_To_Description>(), "(New_Modification_Editor [UpdateText_ModData]): Нету компонента отвечающего за готовое описание!", MO.LogType.Warning))
        {
            Modification_Editor_UI.transform.Find("Background").Find("description_result").GetComponent<Convert_String_To_Description>().UpdateText(d);
        }
    }

    private void Load_Mod_Data_To_UI(Mod_Data MD)
    {
        Transform t = Modification_Editor_UI.transform;
        t.Find("Name").GetComponent<TMP_InputField>().text = MD.GetN()[t.Find("C_Select_Language").GetComponent<C_Select_Language_Script>().Default_Language].String;
        t.Find("Description").GetComponent<TMP_InputField>().text = MD.GetD()[t.Find("C_Select_Language").GetComponent<C_Select_Language_Script>().Default_Language].String;
        t.Find("Author").GetComponent<TMP_InputField>().text = MD.Author;
        t.Find("Id").Find("Text").GetComponent<TextMeshProUGUI>().text = Mod_Data.Get().id;
        t.Find("Object_Data_Create_Background").Find("Object_Data_Create").GetComponent<TextMeshProUGUI>().text = Mod_Data.Get().Date_Create;
        t.Find("Object_Data_Change_Background").Find("Object_Data_Change").GetComponent<TextMeshProUGUI>().text = Mod_Data.Get().Date_Change;
        t.Find("Version").Find("Text").GetComponent<TextMeshProUGUI>().text = Mod_Data.Get().Version;
        t.Find("Icon").GetComponent<RawImage>().texture = (MD.Icon == null ? Texture2D.whiteTexture : MD.Icon);
    }

    public void SetActive_Modification_Values_Editor(bool Open = false)
    {
        if (Open)
        {
            Modification_Editor_UI.transform.Find("C_Select_Language").GetComponent<C_Select_Language_Script>().SelectLanguage(MO.GetLanguage("Eng"));
            MD_ = Mod_Data.Get().Clone();
            Load_Mod_Data_To_UI(Mod_Data.Get());
        }
        else
        {
            MD_ = null;
        }
        Background_black.SetActive(Open);
        Modification_Editor_UI.SetActive(Open);
    }

    public void Create_Object_Button()
    {
        Create_New_Object_UI.Create_New_CNOV();
        Set_Values_On_Create_New_Object_UI(Create_New_Object_UI.CNOV);
        SetActive_Create_New_Object(true);
    }

    public void Edit_Object_Button()
    {
        if (MO.CON(SelectedObject_In_Group, "(New_Modification_Editor [Edit_Object_Button]): Нету выбраного объекта!", MO.LogType.Warning))
        {
            Create_New_Object_UI.Load_CNOV_from_Object(SelectedObject_In_Group);
            Set_Values_On_Create_New_Object_UI(Create_New_Object_UI.CNOV);
            SetActive_Create_New_Object(true, true);
        }
    }

    public void Save_Changed_Object()
    {
        if (MO.CON(SelectedObject_In_Group, "(New_Modification_Editor [Save_Changed_Object]): Нету выбраного объекта!", MO.LogType.Warning))
        {
            Set_CNOV_To_Object(SelectedObject_In_Group, Create_New_Object_UI.CNOV);
        }

        Close_Create_Menu();
        UnSelectObject();
    }

    public void Save_Changed_Object_ModData()
    {
        GME.MD = MD_.Clone(false);
        GME.MD.name = GME.MD.GetN()[MO.GetLanguage("Eng")].String;
        SetActive_Modification_Values_Editor();
        Debug.Log("(New_Modification_Editor [Save_Changed_Object_ModData]): Данные мода перезаписаны!");
    }

    public void Close_Create_Menu()
    {
        SetActive_Create_New_Object(false);
    }

    public void SetActive_Create_New_Object(bool active, bool ChangeMode = false, bool CloneMode = false)/*Показывает менюшку при создании объекта*/
    {
        Background_black.SetActive(active);
        Create_New_Object_UI.gameObject.SetActive(active);

        Create_New_Object_UI.gameObject.transform.Find("Create").gameObject.SetActive(!ChangeMode);
        Create_New_Object_UI.gameObject.transform.Find("Save_Changes").gameObject.SetActive(ChangeMode);

        Create_New_Object_UI.gameObject.transform.Find("Clone").gameObject.SetActive(CloneMode);
    }

    private void Set_CNOV_To_Object(GameObject GO, Create_New_Object_VALUES CN, bool ThisCreate = false, bool Clone = false)
    {
        Create_New_Object_UI.Save_Data(GO, CN);
        Object_Data data = GO.GetComponent<Object_Data_Saved>().OD;
        if (Clone)
        {
            Object_Data CloneOD = SelectedObject_In_Group.GetComponent<Object_Data_Saved>().OD;
            data.Type = CloneOD.Type;
            data.Object = CloneOD.Object;

        }

        GO.transform.Find("Object_Name_Background").Find("Object_Name").GetComponent<TextMeshProUGUI>().text = data.GetN()[MO.GetLanguage("Eng")].String;
        GO.transform.Find("Object_Description_Background").Find("Object_Description").GetComponent<TextMeshProUGUI>().text = Convert_String_To_Description.MakeStringToDescription(data.GetD()[MO.GetLanguage("Eng")].String);

        GO.transform.Find("Object_Data_Create_Background").Find("Object_Data_Create").GetComponent<TextMeshProUGUI>().text = data.Date_Create;
        GO.transform.Find("Object_Data_Change_Background").Find("Object_Data_Change").GetComponent<TextMeshProUGUI>().text = data.Date_Change;

        Debug.Log("Создан объект [" + data.GetN()[MO.GetLanguage("Eng")].String + "] (" + data.Date_Create + ")");
    }

    private string ButtonName = "Selection_Button";
    public void Load_In_SelectedObject_Button_Event_Selecting_Create(GameObject EventGO)
    {
        Load_In_SelectedObject_Button_Event_Selecting(EventGO);
    }
    public void Load_In_SelectedObject_Button_Event_Selecting_Clone(GameObject EventGO)
    {
        Load_In_SelectedObject_Button_Event_Selecting(EventGO, true);
    }
    private void Load_In_SelectedObject_Button_Event_Selecting(GameObject EventGO, bool Clone = false)/*Запись эвента для созданого нового объекта, к кнопке*/
    {
        if (MO.CON(EventGO, "(New_Modification_Editor [Load_In_SelectedObject_Button_Event_Selecting]): Не задан объект для эвента!", MO.LogType.Warning))
        {
            if (MO.CON(EventGO.transform.Find(ButtonName), "(New_Modification_Editor [Load_In_SelectedObject_Button_Event_Selecting]): Не находит нужный объект (" + ButtonName + ")! Следущие действия не возможны.", MO.LogType.Warning))
            {
                Transform EGO = EventGO.transform.Find(ButtonName);

                if (MO.CON(EGO.GetComponent<Button>(), "(New_Modification_Editor [Load_In_SelectedObject_Button_Event_Selecting]): Отсутствует нужный компонент (Button)! Следущие действия не возможны.", MO.LogType.Warning))
                {
                    EGO.GetComponent<Button>().onClick.AddListener(delegate
                    {
                        SelectObject(EventGO);
                    });
                }
                Set_CNOV_To_Object(EventGO, Create_New_Object_UI.CNOV, true, Clone);
            }
        }



        Close_Create_Menu();
    }

    public void SelectObject(GameObject Button)/*Упрощённая и публичная версия выбора объекта через кнопку*/
    {
        SelectObject_from_Group(true, Button);
    }

    public void UnSelectObject()/*Упрощённая и публичная версия снятия выбора объекта*/
    {
        SelectObject_from_Group();
    }

    private void Select_Object_Change_UI(Object_Data OD)
    {
        Transform UI = this.gameObject.transform.Find("Selected_Object").Find("Background");

        //UI.Find("Icon").GetComponent<RawImage>().texture = 
        UI.Find("Object_Description_Background").Find("Object_Description").GetComponent<TextMeshProUGUI>().text = Convert_String_To_Description.MakeStringToDescription(OD.GetD()[MO.GetLanguage("Eng")].String);
        UI.Find("Object_Name_Background").Find("Object_Name").GetComponent<TextMeshProUGUI>().text = OD.GetN()[MO.GetLanguage("Eng")].String;
        UI.Find("Object_Data_Create_Background").Find("Object_Data_Create").GetComponent<TextMeshProUGUI>().text = OD.Date_Create;
        UI.Find("Object_Data_Change_Background").Find("Object_Data_Change").GetComponent<TextMeshProUGUI>().text = OD.Date_Change;
        UI.Find("Object_Id_Background").Find("Object_Id").GetComponent<TextMeshProUGUI>().text = OD.id;

    }

    public void Clone_Object()
    {
        if (SelectedObject_In_Group != null)
        {
            Create_New_Object_UI.Load_CNOV_from_Object(SelectedObject_In_Group, true);
            Set_Values_On_Create_New_Object_UI(Create_New_Object_UI.CNOV);
            SetActive_Create_New_Object(true, false, true);
        }
    }

    private string Save_Destroy_Warning_Message = "";
    public void Destroy_Object(bool Open)
    {
        if (Save_Destroy_Warning_Message == "")
        {
            Save_Destroy_Warning_Message = Destroy_Object_UI.transform.Find("warning").GetComponent<TextMeshProUGUI>().text;
        }
        if (Open)
        {
            if (SelectedObject_In_Group != null)
            {

                Destroy_Object_UI.SetActive(true);
                Background_black.SetActive(true);
                Destroy_Object_UI.transform.Find("warning").GetComponent<TextMeshProUGUI>().text = Save_Destroy_Warning_Message.Replace("{empty}", SelectedObject_In_Group.GetComponent<Object_Data_Saved>().OD.GetN()[MO.GetLanguage("Eng")].String);
            }
        }
        else
        {
            Destroy_Object_UI.SetActive(false);
            Background_black.SetActive(false);
        }
    }

    private void SelectObject_from_Group_Buttons(GameObject GO)
    {
        Destroy_Object_UI.transform.Find("Button_Delete_Object").GetComponent<button_Destroy_Object>().Destroy_This = GO;
        this.gameObject.transform.Find("Buttons_Change_Position").GetComponent<button_Change_SiblingIndex>().Change_SiblingIndex_There = GO;
    }

    private void SelectObject_from_Group(bool Select = false, GameObject Button = null)/*Выбор объекта через кнопку или снятие выбора*/
    {
        if (Select)
        {
            if (MO.CON(Button, "(New_Modification_Editor): Нету выбранной кнопки для выбора объекта!", MO.LogType.Warning))
            {
                SelectedObject_In_Group = Button;
                SelectedObject_UI.SetActive(true);
                Select_Object_Change_UI(Button.GetComponent<Object_Data_Saved>().OD);
                SelectObject_from_Group_Buttons(Button);
                GME.Selected_Object_Data = Button.GetComponent<Object_Data_Saved>().OD;
                SelectedObject_UI.transform.Find("Background").Find("Button_Open_Object_In_Editor").GetComponent<Button>().onClick.AddListener(delegate { GME.Open_Object_In_Editor_Button(); });
            }
        }
        else
        {
            SelectedObject_UI.SetActive(false);
            SelectedObject_In_Group = null;
            SelectObject_from_Group_Buttons(null);
        }
    }
}
