using UnityEngine;
using UnityEngine.UI;
using Modify;
using System.Collections.Generic;
using TMPro;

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

    [Header("Менюшка при выборе объекта")]
    public GameObject SelectedObject_UI;

    [Header("Менюшка при создании объекта")]
    public Create_New_Object_Additions Create_New_Object_UI;

    [Header("Задний чёрный прозрачный фон")]
    public GameObject Background_black;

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
    }

    private void Set_Values_On_Create_New_Object_UI(Create_New_Object_VALUES CNOV)
    {
        Create_New_Object_UI.gameObject.transform.Find("Name").GetComponent<TMP_InputField>().text = CNOV.Object_Name[MO.GetLanguage("Eng")].String;
        Create_New_Object_UI.gameObject.transform.Find("Description").GetComponent<TMP_InputField>().text = CNOV.Object_Description[MO.GetLanguage("Eng")].String;
        Create_New_Object_UI.SetLanguageBase(MO.GetLanguage("Eng"));
        Create_New_Object_UI.ChangeText(false);
        Create_New_Object_UI.ChangeText(true);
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

    public void Close_Create_Menu()
    {
        SetActive_Create_New_Object(false);
    }

    public void SetActive_Create_New_Object(bool active, bool ChangeMode = false)/*Показывает менюшку при создании объекта*/
    {
        Background_black.SetActive(active);
        Create_New_Object_UI.gameObject.SetActive(active);

        Create_New_Object_UI.gameObject.transform.Find("Create").gameObject.SetActive(!ChangeMode);
        Create_New_Object_UI.gameObject.transform.Find("Save_Changes").gameObject.SetActive(ChangeMode);
    }

    private void Set_CNOV_To_Object(GameObject GO, Create_New_Object_VALUES CN, bool ThisCreate = false)
    {
        Create_New_Object_UI.Save_Data(GO, CN);
        Object_Data data = GO.GetComponent<Base_Value>().GetValue<Object_Data>(1);

        GO.transform.Find("Object_Name_Background").Find("Object_Name").GetComponent<TextMeshProUGUI>().text = data.Name[MO.GetLanguage("Eng")].String;
        GO.transform.Find("Object_Description_Background").Find("Object_Description").GetComponent<TextMeshProUGUI>().text = Convert_String_To_Description.MakeStringToDescription(data.Description[MO.GetLanguage("Eng")].String);

        GO.transform.Find("Object_Data_Create_Background").Find("Object_Data_Create").GetComponent<TextMeshProUGUI>().text = data.Date_Create;
        GO.transform.Find("Object_Data_Change_Background").Find("Object_Data_Change").GetComponent<TextMeshProUGUI>().text = data.Date_Change;

        Debug.Log("Создан объект [" + data.Name[MO.GetLanguage("Eng")].String + "] (" + data.Date_Create + ")");
    }

    public void Load_In_SelectedObject_Button_Event_Selecting(GameObject EventGO)/*Запись эвента для созданого нового объекта, к кнопке*/
    {
        string ButtonName = "Selection_Button";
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
                Set_CNOV_To_Object(EventGO, Create_New_Object_UI.CNOV, true);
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
        UI.Find("Object_Description_Background").Find("Object_Description").GetComponent<TextMeshProUGUI>().text = Convert_String_To_Description.MakeStringToDescription(OD.Description[MO.GetLanguage("Eng")].String);
        UI.Find("Object_Name_Background").Find("Object_Name").GetComponent<TextMeshProUGUI>().text = OD.Name[MO.GetLanguage("Eng")].String;
        UI.Find("Object_Data_Create_Background").Find("Object_Data_Create").GetComponent<TextMeshProUGUI>().text = OD.Date_Create;
        UI.Find("Object_Data_Change_Background").Find("Object_Data_Change").GetComponent<TextMeshProUGUI>().text = OD.Date_Change;

    }

    private void SelectObject_from_Group(bool Select = false, GameObject Button = null)/*Выбор объекта через кнопку или снятие выбора*/
    {
        if (Select)
        {
            if (MO.CON(Button, "(New_Modification_Editor): Нету выбранной кнопки для выбора объекта!", MO.LogType.Warning))
            {
                SelectedObject_In_Group = Button;
                SelectedObject_UI.SetActive(true);
                Select_Object_Change_UI(Button.GetComponent<Base_Value>().GetValue<Object_Data>(1));
            }
        }
        else
        {
            SelectedObject_UI.SetActive(false);
            SelectedObject_In_Group = null;
        }
    }
}
