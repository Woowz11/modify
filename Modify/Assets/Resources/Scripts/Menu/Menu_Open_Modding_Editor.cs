using Modify;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class Menu_Open_Modding_Editor : MonoBehaviour
{
    public void Open_Mod_Editor_Button()
    {
        LoadScene_Editor();
    }

    private void LoadScene_Editor()
    {
        Mod_Data MD = Global_Modification_Editor.Create_New_Mod_Data();
        SceneManager.LoadScene("Modding");
    }
}
