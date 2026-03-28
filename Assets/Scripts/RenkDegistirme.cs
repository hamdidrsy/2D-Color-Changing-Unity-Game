using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RenkDegistirme : MonoBehaviour
{
    public SpriteRenderer ressam1,ressam2;
    public Color[] renkler;
    public AudioSource wýn, click;
    void Start()
    {
        RenkDegistirmeler(ressam1);
        RenkDegistirmeler(ressam2);

    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            RenkDegistirmeler(ressam1);
            RenkDegistirmeler(ressam2);
            click.Play();

            if (ressam1.color == ressam2.color)
            {
                Debug.Log("Renkler Ayný");
                wýn.Play();
            }
            else
            {
                Debug.Log("Renkler Farklý");
            }
        }
    }

    private void RenkDegistirmeler(SpriteRenderer ressam)
    {
        int rastgeleSayi = Random.Range(0, 6);
        ressam.color = renkler[rastgeleSayi];
    }
}
