using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ui_global : MonoBehaviour
{
    public float sacrificeInterval = 40f;
    float sacrificeTimer = 40f;
    int curDay = 1;

    public bool isPlaying = false;

    script_global globalColony;

    RectTransform antEater;

    public GameObject gameoverScreen;
    public GameObject bushObj;

    void Start()
    {
        globalColony = GameObject.Find("antColony").GetComponent<script_global>();
        antEater = transform.Find("antEater").GetComponent<RectTransform>();
        sacrificeTimer = sacrificeInterval;
    }

    void Update()
    {
        if (isPlaying)
        {
            sacrificeTimer -= Time.deltaTime;

            if (sacrificeTimer <= 0)
            {
                sacrificeInterval = Mathf.Clamp(sacrificeInterval - 2.5f, 7.5f, 999f);
                sacrificeTimer = sacrificeInterval;

                GameObject newBush = Instantiate(bushObj);
                newBush.transform.position = new Vector3(Random.Range(-7.25f, 7.25f), Random.Range(-4.33f, 4.33f), 0f);

                bool scareAwayEater = false;
                if (globalColony.totalRage > 0)
                {
                    Debug.Log("current chances 1/" + (100 / Mathf.Clamp((globalColony.totalRage * 4), 0, 20)));
                    if (Random.Range(0, 100 / Mathf.Clamp((globalColony.totalRage * 5), 0, 20)) == 1)
                        scareAwayEater = true;
                }

                if (!scareAwayEater)
                {
                    for (int i = 0; i < curDay; i++)
                    {
                        if (GameObject.FindGameObjectsWithTag("antTag").Length <= 0)
                            break;
                        GameObject curAnt = GameObject.FindWithTag("antTag");
                        GameObject.Find("mouse").GetComponent<script_mouse>().attentionAnts.Remove(curAnt);
                        DestroyImmediate(curAnt);
                    }
                    if (GameObject.FindGameObjectsWithTag("antTag").Length <= 0)
                    {
                        Debug.Log("GAME OVER ");
                        gameoverScreen.SetActive(true);
                        gameoverScreen.transform.Find("text").GetComponent<TextMeshPro>().text = "game over\n\nreached day " + curDay;
                        Destroy(gameObject);
                        isPlaying = false;
                    }
                }
                else
                {
                    Debug.Log("SCARED AWAY THE EATER");
                }

                curDay++;
            }

            antEater.anchoredPosition = Vector2.Lerp(antEater.anchoredPosition,
                new Vector2(sacrificeTimer <= 5f ? 511f : 1745f, antEater.anchoredPosition.y),
                1f * Time.deltaTime);

            transform.Find("sacrificeTimer").GetComponent<TextMeshProUGUI>().text = "time until sacrifices: " + (int) sacrificeTimer;
        }
    }
}
