using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Orange : MonoBehaviour
{
    // Start is called before the first frame update

    public static Action<float> OnJumpCollected;
    public float jumpMultiplier = 1.5f;

    AudioSource pickUp;
    private void Awake()
    {
        pickUp = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            OnJumpCollected.Invoke(jumpMultiplier);
            AudioSource.PlayClipAtPoint(pickUp.clip, gameObject.transform.position, 2f);

            GetComponent<SpriteRenderer>().enabled = false;
            GetComponent<Collider2D>().enabled = false;

            Destroy(gameObject, pickUp.clip.length);
        }

    }
}
