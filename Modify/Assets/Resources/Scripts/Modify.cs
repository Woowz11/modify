using UnityEngine;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Modify
{
    public static class MO
    {
        public static string Remove(this string s, string removethis)
        {
            return s.Replace(removethis, string.Empty);
        }
        public static T Clone<T>(this T scriptableObject, bool CloneName = true) where T : ScriptableObject
        {
            if (CON(scriptableObject, "(Modify [ScriptableObject.Clone]): Нету чего клонировать!"))
            {
                T ins = UnityEngine.Object.Instantiate(scriptableObject);
                if (CloneName) { ins.name = scriptableObject.name; }
                return ins;
            }
            else
            {
                return (T)ScriptableObject.CreateInstance(typeof(T));
            }
        }
        public static Language_Type_String[] CloneModify(this Language_Type_String[] list)
        {
            List<Language_Type_String> newlist = new List<Language_Type_String>();
            for (int i = 0; i < list.Length; i++)
            {
                newlist.Add(UnityEngine.Object.Instantiate(list[i]));
            }
            return newlist.ToArray();
        }
        public static T[] ToArray<T, V>(this Dictionary<T, V>.KeyCollection col)
        {
            return new List<T>(col).ToArray();
        }
        public static V[] ToArray<T, V>(this Dictionary<T, V>.ValueCollection col)
        {
            return new List<V>(col).ToArray();
        }
        public static string RemoveTextMeshProTags(this string input)/*Удаление всего что находится в < >*/
        {
            return Regex.Replace(input, @"\<(.*?)\>", "");
        }

        public static T[] ConvertObjArrayToType<T>(object[] AR)/*Конвертирует object[] в T[]*/
        {
            return (T[])AR.Select(x => (T)Convert.ChangeType(x, typeof(T))).ToArray();
        }

        public static string UpperFirstChar(this string input)/*Делает первым символ в строке большим*/
        {
            if (!string.IsNullOrEmpty(input))
            {
                return char.ToUpper(input[0]) + input.Substring(1);
            }
            else
            {
                Debug.LogWarning("(Modify [UpperFirstChar]): Нету string для данной функции! Невозможно следущее выполнение.");
                return string.Empty;
            }
        }

        public static void AddString(this Dictionary<Language_Type, Language_Type_String> list, Language_Type key, string str, bool custom = false)/*Загрузить языковую переменную*/
        {
            list.Add(key, new Language_Type_String() { String = str, Custom = custom });
        }

        public static Language_Type[] ConvertToLTfromDicrionary(Dictionary<Language_Type, Language_Type_String> D)
        {
            return D.Keys.ToArray();
        }
        public static Language_Type_String[] ConvertToLTSfromDicrionary(Dictionary<Language_Type, Language_Type_String> D)
        {
            return D.Values.ToArray();
        }

        public static Dictionary<Language_Type, Language_Type_String> ConvertToDictionaryFromArrays(Language_Type[] L1, Language_Type_String[] L2)
        {
            Dictionary<Language_Type, Language_Type_String> NewDictionary = new Dictionary<Language_Type, Language_Type_String>();

            for (int i = 0; i < L1.Length; i++)
            {
                NewDictionary.Add(L1[i], L2[i]);
            }

            return NewDictionary;
        }
        public static Language_Type_String GetLStringFormLanguage(this Dictionary<Language_Type, Language_Type_String> list, Language_Type key, string IfNotExist = "")
        {
            return list.GetLStringFormLanguage(key.Abbreviated,IfNotExist);
        }
        public static Language_Type_String GetLStringFormLanguage(this Dictionary<Language_Type, Language_Type_String> list, string key, string IfNotExist = "")
        {
            if (string.IsNullOrEmpty(key)) { Debug.LogWarning("(Modify [GetStringFromLanguage]): Не задан ключ!"); return new Language_Type_String(); }
            key = key.UpperFirstChar();
            foreach (Language_Type l in list.Keys)
            {
                if (l.Abbreviated == key)
                {
                    Language_Type_String LTS;
                    if (list.TryGetValue(l, out LTS))
                    {
                        return LTS;
                    }
                    else
                    {
                        Debug.LogError("(Modify [GetStringFromLanguage]): Не может найти нужный string в листе!");
                        return new Language_Type_String() { String = "ERROR, CAN'T FIND STRING" };
                    }
                }
            }

            if (CON(GetLanguage(key), "(Modify [GetStringFromLanguage]): Не найден такой язык (" + key + ")!"))
            {
                Language_Type LT = GetLanguage(key);
                list.AddString(LT, IfNotExist);
                Debug.Log("(Modify [GetStringFromLanguage]): Нету переменной для языка (" + key + "), по этому добавлена переменная.");
                return new Language_Type_String() { String = IfNotExist };
            }

            return new Language_Type_String();

        }
        public static string GetStringFromLanguage(this Dictionary<Language_Type, Language_Type_String> list, string key, string IfNotExist = "")/*Получить языковую переменную с помощью языкового ключа*/
        {
            return list.GetLStringFormLanguage(key,IfNotExist).String;

        }

        public static Language_Type GetLanguage(string short_name)/*Находит язык из списка*/
        {
            short_name = short_name.UpperFirstChar();
            if (Global.component == null) { Debug.LogAssertion("(Modify [GetLanguage]): Отсутствует компонент (Global)!"); return null; }
            Language_Type[] list = Global.component.All_Language;
            if (list.Length == 0) { Debug.LogError("(Modify [GetLanguage]): Список языков пуст!"); return null; }
            foreach (Language_Type l in list)
            {
                if (l.Abbreviated == short_name)
                {
                    return l;
                }
            }
            Debug.LogError("(Modify [GetLanguage]): Языка (" + short_name + ") не сущесвтует! <b>(Либо функция вызвана до создания языков!)</b>");
            return null;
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
            return !Check_Object_is_Null(obj, Message, LT);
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

