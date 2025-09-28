using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ant_lust : ant_basic
{
    public override void Start()
    {
        base.Start();
    }

    public override void Update()
    {
        base.Update();
        if(iconn.sprite != colony.attentionIcon)
        {
            if (foundBush)
                iconn.sprite = colony.lustIcon;
            else
                iconn.sprite = null;
        }
    }

    public override void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("bush"))
        {
            foundBush = true;
            colony.totalLust++;
        }
    }

    public override void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("bush"))
        {
            foundBush = false;
            colony.totalLust--;
        }
    }
}
