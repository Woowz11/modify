using UnityEngine;
using Modify;
public class button_Set_Active : MonoBehaviour
{
    [Header("Назначить SetActive() для этого объекта")]
    public GameObject SetActive_On_Object;

    [Header("Включить этот объект или выключить?")]
    public SetActiveType Enabled = SetActiveType.Toggle;
    public enum SetActiveType { Enabled, Disabled, Toggle };

    [Header("Выключать объект когда этот объект выключен")]
    public bool OffActive_when_Disabled = false;
    public void Button_Function()
    {
        if (MO.CON(SetActive_On_Object, "(button_Set_Active): Нету объекта которому нужно поменять Active!"))
        {
            SetActive_On_Object.SetActive((Enabled == SetActiveType.Toggle ? !SetActive_On_Object.activeSelf : (Enabled == SetActiveType.Enabled ? true : false)));
        }
    }

    private void OnDisable()
    {
        if (OffActive_when_Disabled)
        {
             if (MO.CON(SetActive_On_Object, "(button_Set_Active [OnDisable]): Нету объекта которому нужно поменять Active!"))
        {
            SetActive_On_Object.SetActive(false);
        }
        }
    }
}
