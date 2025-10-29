using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Apple : MonoBehaviour
{
    // Start is called before the first frame update
    public static Action<float> OnSpeedCollected;
    public float speedMultiplier = 1.25f;

    AudioSource pickUp;

    private void Awake()
    {
        pickUp = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            OnSpeedCollected.Invoke(speedMultiplier);
            AudioSource.PlayClipAtPoint(pickUp.clip, gameObject.transform.position, 2f);

            GetComponent<SpriteRenderer>().enabled = false;
            GetComponent<Collider2D>().enabled = false;

            Destroy(gameObject, pickUp.clip.length);
        }

    }

}
