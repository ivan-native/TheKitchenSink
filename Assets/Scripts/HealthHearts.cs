using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HealthHearts : MonoBehaviour
{
    public GameObject Health1;
    public GameObject Health2;
    public GameObject Health3;
    public GameObject Health4;
    public GameObject Health5;

    public GameObject DamagePopUp;
    public TextShowDamage textShowDamage;

    public int health = 3;

    public string scene = "Death Screen";

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {


        switch (health)
        {
            case 0:
                Health1.gameObject.SetActive(false);
                Health2.gameObject.SetActive(false);
                Health3.gameObject.SetActive(false);
                Health4.gameObject.SetActive(false);
                Health5.gameObject.SetActive(false);
            break;
            case 1:
                Health1.gameObject.SetActive(true);
                Health2.gameObject.SetActive(false);
                Health3.gameObject.SetActive(false);
                Health4.gameObject.SetActive(false);
                Health5.gameObject.SetActive(false);
                break;
            case 2:
                Health1.gameObject.SetActive(true);
                Health2.gameObject.SetActive(true);
                Health3.gameObject.SetActive(false);
                Health4.gameObject.SetActive(false);
                Health5.gameObject.SetActive(false);
                break;
            case 3:
                Health1.gameObject.SetActive(true);
                Health2.gameObject.SetActive(true);
                Health3.gameObject.SetActive(true);
                Health4.gameObject.SetActive(false);
                Health5.gameObject.SetActive(false);
                break;
            case 4:
                Health1.gameObject.SetActive(true);
                Health2.gameObject.SetActive(true);
                Health3.gameObject.SetActive(true);
                Health4.gameObject.SetActive(true);
                Health5.gameObject.SetActive(false);
                break;
            case 5:
                Health1.gameObject.SetActive(true);
                Health2.gameObject.SetActive(true);
                Health3.gameObject.SetActive(true);
                Health4.gameObject.SetActive(true);
                Health5.gameObject.SetActive(true);
                break;


        }

        if (health > 5)
        {
            Health1.gameObject.SetActive(true);
            Health2.gameObject.SetActive(true);
            Health3.gameObject.SetActive(true);
            Health4.gameObject.SetActive(true);
            Health5.gameObject.SetActive(true);
        }
        
    }

    public void Damage(int damage)
    {

        if (health > 0)
        {
            health -= damage;
            textShowDamage.ShowDamage(damage);
        }

        if (health <= 0)
        {
            SceneManager.LoadScene(scene);
        }

    }
}

