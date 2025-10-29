using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Movement : MonoBehaviour

{
    public Animator animator;


    private float horizontal;
    private float jumpPower = 12f;
    private float speed = 6f;
    private bool rightFacing = true;
    float multiplierSpeed = 1f;
    float multiplierJump = 1f;


    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Transform checkGround;
    [SerializeField] private LayerMask groundLayer;

    // Start is called before the first frame update
    void Start()
    {
        Apple.OnSpeedCollected += SpeedBoost;
        Orange.OnJumpCollected += JumpBoost;
        
    }

    void JumpBoost(float mult)
    {
        StartCoroutine(JumpBoostCor(mult));
    }

    void SpeedBoost(float mult)
    {
        StartCoroutine(SpeedBoostCor(mult));
    }

    private IEnumerator JumpBoostCor(float mult)
    {
        multiplierJump = mult;
        yield return new WaitForSeconds(2f);
        multiplierJump = 1f;

    }

    private IEnumerator SpeedBoostCor(float mult)
    {
        multiplierSpeed = mult;
        yield return new WaitForSeconds(2f);
        multiplierSpeed = 1f;

    }

    // Update is called once per frame
    void Update()
    {
        horizontal = Input.GetAxisRaw("Horizontal");

        animator.SetFloat("Speed", Mathf.Abs(horizontal));

        if(Input.GetButtonDown("Jump") && IsGrounded())
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpPower);
        }

        if (Input.GetButtonUp("Jump") && rb.velocity.y > 0f)
        {
            rb.velocity = new Vector2(rb.velocity.x, rb.velocity.y * 0.5f);
        }



        Flip();
   
    }

    private bool IsGrounded()
    {
        return Physics2D.OverlapCircle(checkGround.position, 0.2f, groundLayer);
    }

    private void FixedUpdate()
    {
       rb.velocity = new Vector2(horizontal * speed * multiplierSpeed, rb.velocity.y * multiplierJump); 
        
    }

    private void Flip()
    {
        if (rightFacing && horizontal < 0f || !rightFacing && horizontal > 0f)
        {
            rightFacing = !rightFacing;
            Vector3 localScale = transform.localScale;
            localScale.x *= -1f;
            transform.localScale = localScale;
        }
    }
}
