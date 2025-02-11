using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float force;
    private Rigidbody2D rb;
    private bool isjump = false;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            isjump = true;
            
        }
    }

    private void FixedUpdate()
    {
        if (isjump) 
        {
            rb.velocity = new Vector2(0, force);
            isjump=false;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if ((collision.gameObject.tag == "PlayerEdge"))
        {
            Destroy(this.gameObject);
        }
    }
}
