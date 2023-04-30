using Modify;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Global : MonoBehaviour
{
    [Header("Все языки в игре")]
    public Language_Type[] All_Language;

    [Header("Путь до папки с языками")]
    public string Language_Path = "Scripts/ScriptableObjects/Default_Language_Types";

    [Header("Этот компонент")]
    public static Global component;

    private void Awake()
    {
        Load_Resources();
    }

    public void Load_Resources()
    {
        Debug.Log("Start Loading all Resources...");

        Global.component = this;
        Load_Languages();

        Debug.Log("Loading all Resoruces Finish!");
    }

    public void Load_Languages()
    {
        All_Language = MO.ConvertObjArrayToType<Language_Type>(Resources.LoadAll(Language_Path,typeof(Language_Type)));
        foreach(Language_Type LT in All_Language)
        {
            if(LT.Flag == null)
            {
                LT.Flag = Resources.Load<Texture2D>("Scripts/ScriptableObjects/Default_Language_Types/Flags/empty");
            }
        }
        Debug.Log("Languages Loaded!");
    }
}
