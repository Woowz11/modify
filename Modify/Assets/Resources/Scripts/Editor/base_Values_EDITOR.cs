using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(Base_Value))]
public class base_Values_EDITOR : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        Base_Value BV = (Base_Value)target;
        if (GUILayout.Button("Get Value"))
        {
            uint i = BV.Selected_Value;
            Debug.Log("Выбрана переменная под номером (" + i + ") [" + BV.GetValueName(i) + "] (" + BV.GetValueType(i) + ")");
        }
    }
}
