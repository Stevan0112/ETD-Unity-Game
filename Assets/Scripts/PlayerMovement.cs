using UnityEngine;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    public Animator anim;
    public float speed = 5f;
    private Rigidbody2D rb;
    private Vector2 moveInput;
    private int facingDirection = 1;
    private SpriteRenderer spriteRenderer;
    private WeaponController weaponController;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (anim == null) anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        weaponController = GetComponent<WeaponController>();
    }

    // Update is called once per frame
    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        moveInput = new Vector2(horizontal, vertical);
        if (moveInput.sqrMagnitude > 1f) moveInput.Normalize();

        if (weaponController == null &&
            ((horizontal > 0 && facingDirection < 0) || (horizontal < 0 && facingDirection > 0)))
        {
            Flip();
        }

        anim.SetFloat("horizontal", Mathf.Abs(horizontal));
        anim.SetFloat("vertical", Mathf.Abs(vertical));
    }

    void FixedUpdate()
    {
        rb.linearVelocity = moveInput * speed;
    }

    void Flip()
    {
        facingDirection *= -1;
        if (spriteRenderer != null)
            spriteRenderer.flipX = facingDirection < 0;
    }
}