using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerH : MonoBehaviour
{

    public int maxHealth = 3;

    public HealthHearts hearts;
    // Start is called before the first frame update

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Spike"))
        {
            if (hearts != null)
            {
                hearts.Damage(1);
            }
        }

    }
}
