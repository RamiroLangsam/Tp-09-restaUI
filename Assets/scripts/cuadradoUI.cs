using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class cuadradoUI : MonoBehaviour
{
public TMP_InputField input_n1;
public TextMeshProUGUI txt_resulado;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void ShowNumSquare()
    {
        int num1 = int.Parse( input_n1.text);
 txt_resulado.text = (num1 * num1).ToString();
    }
}
