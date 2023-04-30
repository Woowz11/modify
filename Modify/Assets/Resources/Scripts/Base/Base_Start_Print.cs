using UnityEngine;
using Modify;
public class Base_Start_Print : MonoBehaviour
{
    [Header("Сообщение которое будет появляется при спавне объекта")]
    public string Message = string.Empty;

    [Header("Тип сообщения")]
    public MO.LogType Message_Log_Type = MO.LogType.Log;

    [Header("Запускается в Awake() или Start()?")]
    public bool Its_Awake = false;

    private void SendMessage()
    {
        if (Message != string.Empty)
        {
            MO.Log(Message, Message_Log_Type);
        }
        else
        {
            Debug.LogWarning("(Base_OnCreate): Не имеет смысла! Отсутсвтует сообщение.");
        }
    }

    private void Awake()
    {
        if (Its_Awake)
        {
            SendMessage();
        }
    }
    private void Start()
    {
        if (!Its_Awake)
        {
            SendMessage();
        }
    }
}
