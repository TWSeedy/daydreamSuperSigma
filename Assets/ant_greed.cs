using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ant_greed : ant_basic
{
    GameObject curCollectible = null;
    //Vector3 lastPlace;

    public override void Start()
    {
        base.Start();
    }

    public override void Update()
    {
        base.Update();

        switch (curState)
        {
            case antStates.greedCollecting:
                targetPos = colony.transform.position;
                if(transform.position == colony.transform.position)
                {
                    Destroy(curCollectible);
                    //targetPos = lastPlace;
                    setTargetPos(targetPos);
                    changeState(antStates.moving);
                    colony.incrementLeaves(1);
                }
                break;
        }

        transform.Find("debugText").GetComponent<TextMeshPro>().text = "curState: " + curState.ToString()
        + "\n" + "idleTimer: " + idleTimer + "\n" +
        "curCollectible: " + curCollectible
        ;
    }

    public override void changeState(antStates newState)
    {
        base.changeState(newState);
        if (curState == antStates.attention && curCollectible != null)
        {
            curCollectible.transform.SetParent(null);
            curCollectible.transform.position = transform.position;
            curCollectible.tag = "greedCollectable";
            curCollectible = null;
        }
    }

    public override void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("greedCollectable") && curCollectible == null && curState == antStates.idle)
        {
            changeState(antStates.greedCollecting);
            //lastPlace = transform.position;
            curCollectible = collision.gameObject;
            curCollectible.tag = "Untagged";
            curCollectible.transform.SetParent(transform);
            curCollectible.transform.localPosition = new Vector3(0.5f, 0f, 0f);
        }
    }
}
