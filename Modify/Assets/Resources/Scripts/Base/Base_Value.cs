using UnityEngine;

public class Base_Value : MonoBehaviour
{
    [Header("Названия для сохранения переменных.")]
    public string Value1_Name = "Empty Value (1)";
    public object Value1 = null;
    public string Value2_Name = "Empty Value (2)";
    public object Value2 = null;
    public string Value3_Name = "Empty Value (3)";
    public object Value3 = null;
    public string Value4_Name = "Empty Value (4)";
    public object Value4 = null;
    public string Value5_Name = "Empty Value (5)";
    public object Value5 = null;
    public string Value6_Name = "Empty Value (6)";
    public object Value6 = null;
    public string Value7_Name = "Empty Value (7)";
    public object Value7 = null;
    public string Value8_Name = "Empty Value (8)";
    public object Value8 = null;
    public string Value9_Name = "Empty Value (9)";
    public object Value9 = null;
    public string Value10_Name = "Empty Value (10)";
    public object Value10 = null;
    public string Value11_Name = "Empty Value (11)";
    public object Value11 = null;
    public string Value12_Name = "Empty Value (12)";
    public object Value12 = null;
    public string Value13_Name = "Empty Value (13)";
    public object Value13 = null;
    public string Value14_Name = "Empty Value (14)";
    public object Value14 = null;
    public string Value15_Name = "Empty Value (15)";
    public object Value15 = null;
    public string Value16_Name = "Empty Value (16)";
    public object Value16 = null;

    [Header("Выбранная переменная для кнопки")]
    [Range(1, 16)]
    public uint Selected_Value = 1;
    public void SetValue(string key, object value)
    {
        if (key == Value1_Name)
        {
            Value1 = value;
        }
        else if (key == Value2_Name)
        {
            Value2 = value;
        }
        else if (key == Value3_Name)
        {
            Value3 = value;
        }
        else if (key == Value4_Name)
        {
            Value4 = value;
        }
        else if (key == Value5_Name)
        {
            Value5 = value;
        }
        else if (key == Value6_Name)
        {
            Value6 = value;
        }
        else if (key == Value7_Name)
        {
            Value7 = value;
        }
        else if (key == Value8_Name)
        {
            Value8 = value;
        }
        else if (key == Value9_Name)
        {
            Value9 = value;
        }
        else if (key == Value10_Name)
        {
            Value10 = value;
        }
        else if (key == Value11_Name)
        {
            Value11 = value;
        }
        else if (key == Value12_Name)
        {
            Value12 = value;
        }
        else if (key == Value13_Name)
        {
            Value13 = value;
        }
        else if (key == Value14_Name)
        {
            Value14 = value;
        }
        else if (key == Value15_Name)
        {
            Value15 = value;
        }
        else if (key == Value16_Name)
        {
            Value16 = value;
        }
        else
        {
            Debug.LogError("(Base_Value [SetValue]): Переменной под названием (" + value + ") не существует!");
        }
    }

    public void SetValue(uint key, object value)
    {
        if (key == 1)
        {
            Value1 = value;
        }
        else if (key == 2)
        {
            Value2 = value;
        }
        else if (key == 3)
        {
            Value3 = value;
        }
        else if (key == 4)
        {
            Value4 = value;
        }
        else if (key == 5)
        {
            Value5 = value;
        }
        else if (key == 6)
        {
            Value6 = value;
        }
        else if (key == 7)
        {
            Value7 = value;
        }
        else if (key == 8)
        {
            Value8 = value;
        }
        else if (key == 9)
        {
            Value9 = value;
        }
        else if (key == 10)
        {
            Value10 = value;
        }
        else if (key == 11)
        {
            Value11 = value;
        }
        else if (key == 12)
        {
            Value12 = value;
        }
        else if (key == 13)
        {
            Value13 = value;
        }
        else if (key == 14)
        {
            Value14 = value;
        }
        else if (key == 15)
        {
            Value15 = value;
        }
        else if (key == 16)
        {
            Value16 = value;
        }
        else
        {
            if (key < 1)
            {
                Debug.LogError("(Base_Value [SetValue]): Переменная не может быть меньше 1!");
            }
            else
            {
                Debug.LogError("(Base_Value [SetValue]): Переменная не может быть больше 16!");
            }
        }
    }

    public T GetValue<T>(uint value)
    {
        if (value == 1)
        {
            return (T)Value1;
        }
        else if (value == 2)
        {
            return (T)Value2;
        }
        else if (value == 3)
        {
            return (T)Value3;
        }
        else if (value == 4)
        {
            return (T)Value4;
        }
        else if (value == 5)
        {
            return (T)Value5;
        }
        else if (value == 6)
        {
            return (T)Value6;
        }
        else if (value == 7)
        {
            return (T)Value7;
        }
        else if (value == 8)
        {
            return (T)Value8;
        }
        else if (value == 9)
        {
            return (T)Value9;
        }
        else if (value == 10)
        {
            return (T)Value10;
        }
        else if (value == 11)
        {
            return (T)Value11;
        }
        else if (value == 12)
        {
            return (T)Value12;
        }
        else if (value == 13)
        {
            return (T)Value13;
        }
        else if (value == 14)
        {
            return (T)Value14;
        }
        else if (value == 15)
        {
            return (T)Value15;
        }
        else if (value == 16)
        {
            return (T)Value16;
        }
        else
        {
            if (value < 1)
            {
                Debug.LogError("(Base_Value [GetValue]): Переменная не может быть меньше 1!");
            }
            else
            {
                Debug.LogError("(Base_Value [GetValue]): Переменная не может быть больше 16!");
            }
            return default(T);
        }
    }

    public T GetValue<T>(string value)
    {
        if (value == Value1_Name)
        {
            return (T)Value1;
        }
        else if (value == Value2_Name)
        {
            return (T)Value2;
        }
        else if (value == Value3_Name)
        {
            return (T)Value3;
        }
        else if (value == Value4_Name)
        {
            return (T)Value4;
        }
        else if (value == Value5_Name)
        {
            return (T)Value5;
        }
        else if (value == Value6_Name)
        {
            return (T)Value6;
        }
        else if (value == Value7_Name)
        {
            return (T)Value7;
        }
        else if (value == Value8_Name)
        {
            return (T)Value8;
        }
        else if (value == Value9_Name)
        {
            return (T)Value9;
        }
        else if (value == Value10_Name)
        {
            return (T)Value10;
        }
        else if (value == Value11_Name)
        {
            return (T)Value11;
        }
        else if (value == Value12_Name)
        {
            return (T)Value12;
        }
        else if (value == Value13_Name)
        {
            return (T)Value13;
        }
        else if (value == Value14_Name)
        {
            return (T)Value14;
        }
        else if (value == Value15_Name)
        {
            return (T)Value15;
        }
        else if (value == Value16_Name)
        {
            return (T)Value16;
        }
        else
        {
            Debug.LogError("(Base_Value [GetValue]): Переменной под названием (" + value + ") не существует!");
            return default(T);
        }
    }

    public string GetValueType(uint value)
    {
        if (value < 1)
        {
            Debug.LogError("(Base_Value [GetValueType]): Переменная не может быть меньше 1!");
            return "(ERROR)";
        }
        else if (value > 16)
        {
            Debug.LogError("(Base_Value [GetValueType]): Переменная не может быть больше 16!");
            return "(ERROR)";
        }
        return (GetValue<object>(value) == null ? "Null" : GetValue<object>(value).GetType().ToString());
    }

    public string GetValueName(uint value)
    {
        switch (value)
        {
            case 1:
                return Value1_Name;
            case 2:
                return Value2_Name;
            case 3:
                return Value3_Name;
            case 4:
                return Value4_Name;
            case 5:
                return Value5_Name;
            case 6:
                return Value6_Name;
            case 7:
                return Value7_Name;
            case 8:
                return Value8_Name;
            case 9:
                return Value9_Name;
            case 10:
                return Value10_Name;
            case 11:
                return Value11_Name;
            case 12:
                return Value12_Name;
            case 13:
                return Value13_Name;
            case 14:
                return Value14_Name;
            case 15:
                return Value15_Name;
            case 16:
                return Value16_Name;
        }

        if (value < 1)
        {
            Debug.LogError("(Base_Value [GetValueName]): Переменная не может быть меньше 1!");
        }
        else
        {
            Debug.LogError("(Base_Value [GetValueName]): Переменная не может быть больше 16!");
        }
        return "(ERROR)";

    }
}
