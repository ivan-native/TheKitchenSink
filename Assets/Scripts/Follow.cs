using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class Follow : MonoBehaviour
{
    // Start is called before the first frame update
    private Transform target;
    public Transform fire;
    public float speed;
    private SpriteRenderer spriteRenderer;
    private Vector3 originalPos;


    void Start()
    {
        target = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();

        if (fire != null)
        {
            originalPos = fire.localPosition;
        }
    }

   // Update is called once per frame
    void Update()
   {
       transform.position = Vector2.MoveTowards(transform.position, target.position, speed * Time.deltaTime);

        bool flip = target.position.x < transform.position.x;

       Vector3 firePoint = transform.localScale;
       firePoint.x = Mathf.Abs(firePoint.x) * (flip ? -1 : 1);
       transform.localScale = firePoint;

        if (fire != null)
        {
            Vector3 newPos = originalPos;
            newPos.x *= flip ? -1 : 1;
            fire.localPosition = newPos;
        }

   }
}