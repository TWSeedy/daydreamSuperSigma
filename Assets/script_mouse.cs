using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class script_mouse : MonoBehaviour
{
    List<GameObject> antss;
    public List<GameObject> attentionAnts;

    int curMouseType = (int) ant_basic.antType.allMouse;

    void Start()
    {
        antss = new List<GameObject>();
        attentionAnts = new List<GameObject>();
    }

    void Update()
    {
        Vector3 mousePos = Input.mousePosition;
        mousePos = Camera.main.ScreenToWorldPoint(mousePos);
        mousePos = new Vector3(mousePos.x, mousePos.y, 0f);
        transform.position = mousePos;

        /*
        greed,
        wrath,
        sloth,
        lust,
        allMouse
        */
        if (Input.GetMouseButton(1))
        {
            //Debug.Log(curMouseType);
            foreach(GameObject ant in antss)
            {
                if((ant_basic.antType)curMouseType == ant.GetComponent<ant_basic>().type || curMouseType == 4)
                {
                    ant.GetComponent<ant_basic>().changeState(ant_basic.antStates.attention);
                    if (!attentionAnts.Contains(ant))
                        attentionAnts.Add(ant);
                }
            }
        }

        transform.localScale = Vector2.Lerp( transform.localScale,
            Input.GetMouseButton(1) ? Vector2.one : Vector2.one * 0.15f,
            Time.deltaTime*3f
            );

        if (Input.GetMouseButtonDown(0))
        {
            foreach (GameObject ant in attentionAnts)
            {
                ant.GetComponent<ant_basic>().setTargetPos(transform.position);
                ant.GetComponent<ant_basic>().changeState(ant_basic.antStates.moving);
            }
            attentionAnts.Clear();
        }
        /*
        greed,
        wrath,
        sloth,
        lust,
        allMouse
        */
        if (Input.mouseScrollDelta.y != 0f)
        {
            curMouseType += (int) Mathf.Sign(Input.mouseScrollDelta.y);
            if (curMouseType > 4)
                curMouseType = 0;
            if (curMouseType < 0)
                curMouseType = 4;

            Color newColor = Color.white;
            switch (curMouseType)
            {
                case 0:
                    newColor = Color.green; break;
                case 1:
                    newColor = Color.red; break;
                case 2:
                    newColor = Color.blue; break;
                case 3:
                    newColor = Color.magenta; break;
                case 4:
                    newColor = Color.white; break;
            }

            transform.Find("Square").GetComponent<SpriteRenderer>().color = new Color(newColor.r, newColor.g, newColor.b, 0.27f);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!antss.Contains(other.transform.gameObject) && other.CompareTag("antTag") ) {
            antss.Add(other.transform.gameObject);
        }
    }
    
    private void OnTriggerExit2D(Collider2D other)
    {
        if (antss.Contains(other.transform.gameObject) && other.CompareTag("antTag") ) {
            antss.Remove(other.transform.gameObject);
        }
    }
}
