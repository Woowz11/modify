using UnityEngine;
using System;

namespace Modify
{
    public static class MO
    {
        public static void Log(object text = null, LogType LT = LogType.Log)
        {
            switch (LT)
            {
                case LogType.Assert:
                    Debug.LogAssertion(text); break;
                case LogType.Error:
                    Debug.LogError(text); break;
                case LogType.Exception:
                    Debug.LogWarning("(MO [Log]): Функция не принимает LogType.Exception! Из-за своей сложности и ненужности.");
                    Debug.LogError(text); break;
                case LogType.Log:
                    Debug.Log(text); break;
                case LogType.Warning:
                    Debug.LogWarning(text); break;
            }
        }
    }
}

