using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int maxHealth = 3;
    int health;

    public SpriteRenderer spriteRenderer;
    public Color original;
    public Color damageColor = Color.red;
    public float flashColorDuration = 0.1f;



    void Start()
    {
        health = maxHealth;

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TakeDamage(int damage)
    {
        health -= damage;

        if(health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("Enemy died!");

        Destroy(gameObject);
        GetComponent<Collider2D>().enabled = false;
        this.enabled = false;
    }
}
