using Modify;
using UnityEngine;

public class Global_Modification_Editor : MonoBehaviour
{
    [Header("Выбранный объект дата")]
    public Object_Data Selected_Object_Data = null;

    [Header("Основное меню моддинга")]
    public GameObject Modding_Screen = null;

    [Header("Редактор объекта")]
    public GameObject Object_Editor = null;
    [Header("Редактор оБъекта (Камера)")]
    public GameObject Object_Editor_Camera = null;

    public void Awake()
    {
        if (MO.CON(Modding_Screen, "(Global_Modification_Editor): Отсутсвутет основное окно моддинга!"))
        {
            Modding_Screen.SetActive(true);
        }
        if (MO.CON(Object_Editor, "(Global_Modification_Editor): Отсутсвутет редактор объекта!"))
        {
            Object_Editor.SetActive(false);
        }
        if (MO.CON(Object_Editor_Camera, "(Global_Modification_Editor): Отсутсвутет редактор объекта (На камере)!"))
        {
            Object_Editor_Camera.SetActive(false);
        }
    }

    public void Open_Object_In_Editor_Button()
    {
        if (Selected_Object_Data != null)
        {
            Modding_Screen.SetActive(false);
            Object_Editor.SetActive(true);
            Object_Editor_Camera.SetActive(true);

            Camera.main.GetComponent<Modding_Editor_Camera_Movement>().Set_Zero_Position();
        }
    }
}
