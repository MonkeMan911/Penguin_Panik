using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CS_Player_Movement : MonoBehaviour
{
    [SerializeField] Rigidbody rb;
    [SerializeField] float horizontalSpeed;
    [SerializeField] float verticalSpeed;
    [SerializeField] float jumpHeight;
    [SerializeField] GameObject player;
    [SerializeField] float speed;
    [SerializeField] public bool bCanJump = true;

    private void Start()
    {
        rb = gameObject.GetComponent<Rigidbody>();
    }

    private void Update()
    {

        float z = Input.GetAxis("Vertical") * verticalSpeed;
        float x = Input.GetAxis("Horizontal") * horizontalSpeed;

        Vector3 direction = z * transform.forward + x* transform.right;

        //transform.Translate(x, 0, z);

        rb.AddForce(direction, ForceMode.Force);

        //Debug.Log(rb.linearVelocity);

        //rb.linearVelocity = new Vector3(x, 0, z)* horizontalSpeed;
        if (bCanJump) 
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                rb.AddForce(Vector3.up * jumpHeight, ForceMode.Impulse);
            }
        }
        if (Input.GetKeyDown(KeyCode.LeftControl))
        {
            rb.AddForce(Vector3.down, ForceMode.Impulse);
        }

    }
}