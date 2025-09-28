using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ui_startGame : MonoBehaviour
{
    private void OnMouseDown()
    {
        Debug.Log("clicked on " + transform.name);
        transform.parent.GetComponent<ui_mainMenu>().startGame();
    }
}
