using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class ui_mainMenu : MonoBehaviour
{
    public Sprite[] antSprites;

    string[] types = {
        "sloth",
        "greed",
        "lust",
        "wrath"
    };
    string[] descriptions = {
        "harvests leaves",
        "carries leaves to colony",
        "increases chance of extra ant when close to bush",
        "increases chance of scaring eater when close to bush"
    };

    int ant1 = 0;
    int ant2 = 0;

    public GameObject mousee;
    public GameObject antuii;
    public GameObject antcolonyy;

    public GameObject flowerObj;

    void Start()
    {
        for (int i = 0; i < 10; i++)
        {
            GameObject newBush = Instantiate(flowerObj);
            Color thacolor = Color.HSVToRGB(Random.Range(0f, 1f), 1f, 1f);
            thacolor = new Color(thacolor.r, thacolor.g, thacolor.b, 0.5f);
            newBush.GetComponent<SpriteRenderer>().color = thacolor;
            newBush.transform.position = new Vector3(Random.Range(-8.79f, 8.79f), Random.Range(-5.05f, 5.05f), 0f);
        }
    }

    void Update()
    {
        
    }

    public void startGame()
    {
        mousee.SetActive(true);
        antuii.SetActive(true);
        antcolonyy.SetActive(true);
        antuii.GetComponent<ui_global>().isPlaying = true;

        Instantiate(GameObject.Find("antColony").GetComponent<script_global>().antPrefabs[ant1]);
        Instantiate(GameObject.Find("antColony").GetComponent<script_global>().antPrefabs[ant2]);

        Instantiate(GameObject.Find("antColony").GetComponent<script_global>().antPrefabs[0]);
        Instantiate(GameObject.Find("antColony").GetComponent<script_global>().antPrefabs[0]);
        Instantiate(GameObject.Find("antColony").GetComponent<script_global>().antPrefabs[1]);

        Destroy(gameObject);
    }

    public void changeAntSelected(int choice)
    {
        if (choice == 1)
        {
            ant1++;
            if (ant1 >= 4)
                ant1 = 0;
            transform.Find("ant" + choice).GetComponent<SpriteRenderer>().sprite = antSprites[ant1];
            transform.Find("ant" + choice).Find("name").GetComponent<TextMeshPro>().text = types[ant1];
            transform.Find("ant" + choice).Find("description").GetComponent<TextMeshPro>().text = descriptions[ant1];
        }
        else
        {
            ant2++;
            if (ant2 >= 4)
                ant2 = 0;
            transform.Find("ant" + choice).GetComponent<SpriteRenderer>().sprite = antSprites[ant2];
            transform.Find("ant" + choice).Find("name").GetComponent<TextMeshPro>().text = types[ant2];
            transform.Find("ant" + choice).Find("description").GetComponent<TextMeshPro>().text = descriptions[ant2];
        }
    }
}
