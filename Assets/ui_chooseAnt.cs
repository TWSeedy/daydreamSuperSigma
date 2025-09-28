using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ui_chooseAnt : MonoBehaviour
{
    public int lala = 1;
    private void OnMouseDown()
    {
        Debug.Log("clicked on " + transform.name);
        transform.parent.GetComponent<ui_mainMenu>().changeAntSelected(lala);
    }
}
