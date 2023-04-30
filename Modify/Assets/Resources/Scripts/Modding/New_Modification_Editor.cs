using UnityEngine;
using UnityEngine.UI;
using Modify;
using System.Collections.Generic;

public class Create_New_Object_VALUES
{
    public Dictionary<Language_Type, string> Object_Name;
    public Dictionary<Language_Type, string> Object_Description;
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

    public void Create_Object_Button()
    {
        Create_New_Object_UI.Create_New_CNOV();
        SetActive_Create_New_Object(true);
    }

    public void SetActive_Create_New_Object(bool active)/*Показывает менюшку при создании объекта*/
    {
        Background_black.SetActive(active);
        Create_New_Object_UI.gameObject.SetActive(active);
    }

    private void Set_CNOV_To_Object(GameObject GO, Create_New_Object_VALUES CN)
    {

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
                        Set_CNOV_To_Object(EventGO,Create_New_Object_UI.CNOV);
                        SelectObject(EventGO);
                    });
                }
            }
        }

        SetActive_Create_New_Object(false);
    }

    public void SelectObject(GameObject Button)/*Упрощённая и публичная версия выбора объекта через кнопку*/
    {
        SelectObject_from_Group(true, Button);
    }

    public void UnSelectObject()/*Упрощённая и публичная версия снятия выбора объекта*/
    {
        SelectObject_from_Group();
    }

    private void SelectObject_from_Group(bool Select = false, GameObject Button = null)/*Выбор объекта через кнопку или снятие выбора*/
    {
        if (Select)
        {
            if (Button != null)
            {
                SelectedObject_In_Group = Button;
                SelectedObject_UI.SetActive(true);
            }
            else
            {
                Debug.LogWarning("(New_Modification_Editor): Нету выбранной кнопки для выбора объекта!");
            }
        }
        else
        {
            SelectedObject_UI.SetActive(false);
            SelectedObject_In_Group = null;
        }
    }
}
