using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class New_Modification_Editor : MonoBehaviour
{
    [Header("(P) Выбранный объект из списка")]
    [SerializeField]
    private GameObject SelectedObject_In_Group = null;

    [Header("Менюшка при выборе объекта")]
    public GameObject SelectedObject_UI;

    private void Awake()
    {
        SelectedObject_In_Group = null;

        if (SelectedObject_UI != null)
        {
            SelectedObject_UI.SetActive(false);
        }
        else
        {
            Debug.LogError("(New_Modification_Editor): Менюшка при выборе объекта не назначена!");
        }
    }

    public void Load_In_SelectedObject_Button_Event_Selecting(GameObject EventGO)/*Запись эвента для созданого нового объекта, к кнопке*/
    {
        string ButtonName = "Selection_Button";
        if (EventGO != null)
        {
            if (EventGO.transform.Find(ButtonName) != null)
            {
                Transform EGO = EventGO.transform.Find(ButtonName);

                if (EGO.GetComponent<Button>() != null)
                {
                    EGO.GetComponent<Button>().onClick.AddListener(delegate { SelectObject(EGO.GetComponent<Button>().gameObject); });
                }
                else
                {
                    Debug.LogWarning("(New_Modification_Editor [Load_In_SelectedObject_Button_Event_Selecting]): Отсутствует нужный компонент (Button)! Следущие действия не возможны.");
                }
            }
            else
            {
                Debug.LogWarning("(New_Modification_Editor [Load_In_SelectedObject_Button_Event_Selecting]): Не находит нужный объект ("+ButtonName+")! Следущие действия не возможны.");
            }
        }
        else
        {
            Debug.LogWarning("(New_Modification_Editor [Load_In_SelectedObject_Button_Event_Selecting]): Не задан объект для эвента!");
        }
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
