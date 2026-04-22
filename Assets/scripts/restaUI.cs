using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


public class restaUI : MonoBehaviour
{
    public TMP_InputField input_n1;
public TextMeshProUGUI txt_resulado;
public TMP_InputField input_n2;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void ShowNumSquare()
    {
        int num1 = int.Parse( input_n1.text);
        int num2 = int.Parse( input_n2.text);
    txt_resulado.text = (num1-num2).ToString();
     int resultado = num1-num2;
    }
}
