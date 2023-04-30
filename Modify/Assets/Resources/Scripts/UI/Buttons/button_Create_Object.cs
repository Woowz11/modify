using UnityEngine;
using UnityEngine.Events;
using Modify;

public class button_Create_Object : MonoBehaviour
{
    [Header("Создаваемый объект")]
    public GameObject Create_This_Object;
    [Header("Куда создаётся объект?")]
    public Transform Create_Object_There;

    [Header("Функция вызываемая для созданого объекта")]
    public UnityEvent<GameObject> After_Instantiate = null;

    public void Button_Function()
    {
        if (MO.CON(Create_This_Object,"(button_Create_Object): Нету объекта который нужно создать!",MO.LogType.Warning))
        {
            if (MO.CON(Create_Object_There,"(button_Create_Object): Неясно куда нужно создать объект!",MO.LogType.Warning))
            {
                GameObject GO = GameObject.Instantiate(Create_This_Object, Create_Object_There);
                GO.name = Create_This_Object.name;
                if (After_Instantiate != null)
                {
                    After_Instantiate.Invoke(GO);
                }
            }
        }
    }
}
