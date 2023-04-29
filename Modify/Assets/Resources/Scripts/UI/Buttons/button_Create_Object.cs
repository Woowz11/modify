using UnityEngine;
using UnityEngine.Events;

public class button_Create_Object : MonoBehaviour
{
    [Header("Создаваемый объект")]
    public GameObject Create_This_Object;
    [Header("Куда создаётся объект?")]
    public Transform Create_Object_There;

    [Header("Функция вызываемая для созданого объекта")]
    public UnityEvent<GameObject> After_Instantiate = null;

    public void CreateObjectButtonFunction()
    {
        if (Create_This_Object != null)
        {
            if (Create_Object_There != null)
            {
                GameObject GO = GameObject.Instantiate(Create_This_Object, Create_Object_There);
                GO.name = Create_This_Object.name;
                if (After_Instantiate != null)
                {
                    After_Instantiate.Invoke(GO);
                }
            }
            else
            {
                Debug.LogWarning("(button_Create_Object): Неясно куда нужно создать объект!");
            }
        }
        else
        {
            Debug.LogWarning("(button_Create_Object): Нету объекта который нужно создать!");
        }
    }
}
