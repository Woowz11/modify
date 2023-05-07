using UnityEngine;

public class button_Change_SiblingIndex : MonoBehaviour
{
    [Header("Какой объект нужно переместить")]
    public GameObject Change_SiblingIndex_There = null;

    [Header("Показывать ошибку если нету объекта")]
    public bool Show_Error = true;
    public void Button_Function(bool Minus)
    {
        if (Change_SiblingIndex_There != null)
        {
            if (Minus)
            {
                Change_SiblingIndex_There.transform.SetSiblingIndex(Change_SiblingIndex_There.transform.GetSiblingIndex() - 1);
            }
            else
            {
                if (Change_SiblingIndex_There.transform.GetSiblingIndex() >= (Change_SiblingIndex_There.transform.parent.childCount - 1))
                {
                    Change_SiblingIndex_There.transform.SetSiblingIndex(0);
                }
                else
                {
                    Change_SiblingIndex_There.transform.SetSiblingIndex(Change_SiblingIndex_There.transform.GetSiblingIndex() + 1);
                }
            }
        }
        else
        {
            if (Show_Error)
            {
                Debug.LogError("(button_Change_SiblingIndex): Нету объекта");
            }
        }
    }
}
