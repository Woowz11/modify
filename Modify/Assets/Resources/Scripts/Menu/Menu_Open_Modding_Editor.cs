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
        SceneManager.LoadScene("Modding");
    }
}
