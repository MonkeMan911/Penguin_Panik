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

    private void Start()
    {
        rb = gameObject.GetComponent<Rigidbody>();
    }

    private void Update()
    {
        float z = Input.GetAxis("Vertical") * verticalSpeed;
        float x = Input.GetAxis("Horizontal") * horizontalSpeed;

        z *= Time.deltaTime;
        x *= Time.deltaTime;

        transform.Translate(x, 0, z);

        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForce(Vector3.up * jumpHeight, ForceMode.Impulse);
        }
        if (Input.GetKeyDown(KeyCode.LeftControl))
        {
            rb.AddForce(Vector3.down, ForceMode.Impulse);
        }

    }
}