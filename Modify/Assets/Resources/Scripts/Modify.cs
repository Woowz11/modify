using UnityEngine;
using System;
using System.Linq;

namespace Modify
{
    public static class MO
    {
        public static T[] ConvertObjArrayToType<T>(object[] AR)/*Конвертирует object[] в T[]*/
        {
            return (T[])AR.Select(x => (T)Convert.ChangeType(x,typeof(T))).ToArray();
        }

        public enum LogType { Log, Warning, Error, FatalError };
        public static void Log(object text = null, MO.LogType LT = MO.LogType.Log, UnityEngine.Object obj = null)/*Debug.Log но с функцией выбирать*/
        {
            if (text != null)
            {
                switch (LT)
                {
                    case LogType.Log:
                        Debug.Log(text, obj); break;
                    case LogType.Warning:
                        Debug.LogWarning(text, obj); break;
                    case LogType.Error:
                        Debug.LogError(text, obj); break;
                    case LogType.FatalError:
                        Debug.LogAssertion(text, obj); break;
                }
            }
            else
            {
                Debug.LogWarning("(Modify [Log]): Не имеет смысла! Отсутсвтует сообщение");
            }
        }

        public static bool CON(object obj = null, string Message = "", MO.LogType LT = MO.LogType.Error)/*Укороченная и инвертированная версия Check_Object_is_Null*/
        {
            return !Check_Object_is_Null(obj,Message,LT);
        }

        public static bool Check_Object_is_Null(object obj = null, string Message = "", MO.LogType LT = MO.LogType.Error)/*Проверяет существует ли объект если нет то выдаёт ошибку*/
        {
            if (obj != null)
            {
                return false;
            }
            else
            {
                if (Message != string.Empty)
                {
                    Log(Message, LT);
                }
                else
                {
                    Debug.LogWarning("(?): Отсутствует нужный компонент! Следущие действия не возможны.");
                }
                return true;
            }
        }
    }
}

