using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ant_basic : MonoBehaviour
{
    public Vector3 targetPos = Vector3.zero;
    private float walkSpeed = 10f;
    public float randomOffset = 1f;
    public Vector3 curOffset = Vector3.zero;
    protected float idleTimer;
    protected script_global colony;
    protected bool foundBush = false;
    protected SpriteRenderer iconn;

    public enum antStates {
        idle,
        attention,
        moving,
        greedCollecting,
        harvesting
    }
    public antStates curState = antStates.idle;

    public enum antType
    {
        greed,
        wrath,
        sloth,
        lust,
        allMouse
    }
    public antType type = antType.greed;
    
    public virtual void Start()
    {
        iconn = transform.Find("antIcon").GetComponent<SpriteRenderer>();
        setTargetPos(Vector3.zero);
        colony = GameObject.Find("antColony").GetComponent<script_global>();
        /*switch (type)
        {
            case antType.greed:
                transform.Find("antSprite").GetComponent<SpriteRenderer>().color = Color.yellow;
                break;
            case antType.wrath:
                transform.Find("antSprite").GetComponent<SpriteRenderer>().color = Color.red;
                break;
            case antType.sloth:
                transform.Find("antSprite").GetComponent<SpriteRenderer>().color = Color.blue;
                break;
        }*/
    }

    public virtual void Update()
    {
        if(curState != antStates.greedCollecting && curState != antStates.moving)
            idleTimer -= Time.deltaTime;

        if (idleTimer <= 0f)
        {
            switch (curState)
            {
                case antStates.idle:
                    break;
                case antStates.attention:
                    GameObject.Find("mouse").GetComponent<script_mouse>().attentionAnts.Remove(gameObject);
                    changeState(antStates.idle);
                    break;
                case antStates.moving:
                    break;
                case antStates.harvesting:
                    idleTimer = 5f;
                    Debug.Log("harvested leaf !");
                    GameObject newLeaf = Instantiate(colony.leafPrefab);
                    newLeaf.transform.position = transform.position;
                    break;
            }
        }

        switch (curState)
        {
            case antStates.idle:
                if (foundBush && type == antType.sloth) {
                    changeState(antStates.harvesting);
                }
                break;
            case antStates.moving:
                if (transform.position == targetPos) {
                    changeState(antStates.idle);
                }
                break;
        }



        transform.position = Vector3.MoveTowards(transform.position, targetPos, walkSpeed * Time.deltaTime);

        transform.Find("debugText").GetComponent<TextMeshPro>().text = "curState: " + curState.ToString()
            + "\n" + "idleTimer: " + idleTimer
            ;
    }

    public virtual void changeState(antStates newState)
    {
        iconn.sprite = null;
        curState = newState;
        switch (curState)
        {
            case antStates.attention:
                iconn.sprite = colony.attentionIcon;
                targetPos = transform.position;
                idleTimer = 5f;
                break;
            case antStates.harvesting:
                iconn.sprite = colony.leafIcon;
                break;
        }
    }

    public void setTargetPos(Vector3 target)
    {
        targetPos = target + new Vector3(Random.Range(-randomOffset, randomOffset), Random.Range(-randomOffset, randomOffset), 0f);
    }

    public virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("bush"))
            foundBush = true;
    }

    public virtual void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("bush"))
            foundBush = false;
    }

    public virtual void OnTriggerStay2D(Collider2D collision)
    {

    }
}
