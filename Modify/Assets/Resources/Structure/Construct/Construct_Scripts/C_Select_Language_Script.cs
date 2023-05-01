using UnityEngine;
using Modify;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Events;

public class C_Select_Language_Script : MonoBehaviour
{
    [Header("Функция после выбора переменной")]
    public UnityEvent<Language_Type> After_SelectLanguage = null;

    [Space]
    [Header("Выбраный язык")]
    public Language_Type Selected_Language;

    [Header("Первоначально выбранный")]
    public Language_Type Default_Language;

    [Header("Трафорет для языка")]
    public GameObject Language_Template;

    [Header("Куда создавать языки")]
    public Transform Language_List;

    public void Start()
    {
        Generate_Languages();

        if (MO.CON(Default_Language, "(C_Select_Language_Script): Не выбран язык для начала!", MO.LogType.Warning))
        {
            SelectLanguage(Default_Language);
        }

    }

    public void SelectLanguage(Language_Type LT)
    {
        Selected_Language = LT;
        GameObject t = this.gameObject;
        t.transform.Find("Flag").GetComponent<RawImage>().texture = LT.Flag;
        t.transform.Find("Language").GetComponent<TextMeshProUGUI>().text = LT.Name_eng;
        if (After_SelectLanguage != null)
        {
            After_SelectLanguage.Invoke(LT);
        }
    }

    private void Generate_Languages()
    {
        if (MO.CON(Language_Template, "(C_Select_Language_Script [Generate_Languages]): Не выбран языковой трафорет!"))
        {
            if (MO.CON(Language_List, "(C_Select_Language_Script [Generate_Languages]): Некуда создавать языки!"))
            {
                if (MO.CON(Global.component, "(C_Select_Language_Script [Generate_Languages]): Нету компонента (Global)!"))
                {
                    foreach (Language_Type LT in Global.component.All_Language)
                    {
                        GameObject LT_Blank = GameObject.Instantiate(Language_Template, Language_List);
                        LT_Blank.name = LT.Name_eng;

                        LT_Blank.transform.Find("Button").GetComponent<Button>().onClick.AddListener(delegate
                        {
                            SelectLanguage(LT);
                            Language_List.parent.parent.gameObject.SetActive(false);
                        });
                        LT_Blank.transform.Find("Flag").GetComponent<RawImage>().texture = LT.Flag;
                        LT_Blank.transform.Find("Text").GetComponent<TextMeshProUGUI>().text = LT.Name_eng;
                    }
                }
            }
        }
    }
}
