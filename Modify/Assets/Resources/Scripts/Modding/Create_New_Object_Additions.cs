using UnityEngine;

public class Create_New_Object_Additions : MonoBehaviour
{
    public Create_New_Object_VALUES CNOV = null;

    public void Start()
    {
        Create_New_CNOV();
    }

    public void Create_New_CNOV()
    {
        CNOV = new Create_New_Object_VALUES();
    }
}
