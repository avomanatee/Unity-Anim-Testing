using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PLAYERMOVEMENT : MonoBehaviour
{
    Vector3 moveDirection;
    public Rigidbody rb;
    public Animator animator;
    public float spd;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

            Block();

    }
    private void FixedUpdate()
    {
        moveDirection = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical")).normalized;
        Vector3 worldDir = transform.TransformDirection(moveDirection);
        rb.velocity += worldDir * spd;
        if (rb.velocity.magnitude > 25)
        {
            rb.velocity /= 2;
        }
;
    }

    void Block() { 
    
        if(Input.GetMouseButtonDown(0)) { animator.SetTrigger("Swing"); Debug.Log("block"); } 
    }
}
