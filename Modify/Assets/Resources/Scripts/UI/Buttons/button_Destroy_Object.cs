using UnityEngine;
using UnityEngine.Events;

public class button_Destroy_Object : MonoBehaviour
{
    [Header("Какой нужно уничтожить объект по нажатии кнопки")]
    public GameObject Destroy_This = null;

    [Header("Показывать ошибку если нету объекта который нужно уничтожить")]
    public bool Show_Error = true;

    [Header("Функция вызываемая перед удалением объекта")]
    public UnityEvent<GameObject> Before_Destroy = null;

    [Header("Функция вызываемая после удаления объекта")]
    public UnityEvent After_Destroy = null;
    public void Button_Function()
    {
        if (Destroy_This != null)
        {
            Before_Destroy.Invoke(Destroy_This);
            Destroy(Destroy_This);
            After_Destroy.Invoke();
        }
        else
        {
            if (Show_Error)
            {
                Debug.LogError("(button_Destroy_Object): Нету объекта который нужно уничтожить!");
            }
        }
    }
}
