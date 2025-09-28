using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class script_global : MonoBehaviour
{
    int curLeaves = 0;
    public GameObject leafPrefab;
    public GameObject[] antPrefabs;

    public Sprite lustIcon;
    public Sprite leafIcon;
    public Sprite attentionIcon;
    public Sprite rageIcon;

    public int totalLust = 0;
    public int totalRage = 0;

    TextMeshProUGUI leavesCounter;

    void Start()
    {
        leavesCounter = GameObject.Find("antUi").transform.Find("leavesCounter").GetComponent<TextMeshProUGUI>();
    }

    void Update()
    {
        leavesCounter.text = "leaves: " + curLeaves
            + "\n" + "lust: " + totalLust
            + "\n" + "rage: " + totalRage
            ;
    }

    public void incrementLeaves(int num)
    {
        curLeaves += num;
        if(curLeaves >= 5)
        {
            curLeaves = 0;
            GameObject newAnt = Instantiate(antPrefabs[Random.Range(0, antPrefabs.Length - 1)]);
            newAnt.transform.position = transform.position;

            if(totalLust > 0)
            {
                if (Random.Range(0, 100 / (totalLust * 5)) == 1)
                {
                    Debug.Log("SPAWNED SECOND ANT !");
                    newAnt = Instantiate(antPrefabs[Random.Range(0, antPrefabs.Length - 1)]);
                    newAnt.transform.position = transform.position;
                }
            }
        }
    }
}
