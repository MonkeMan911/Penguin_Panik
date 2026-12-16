using UnityEngine;

public class CS_Ground_Check : MonoBehaviour
{
    GameObject player;
    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            if (player.TryGetComponent(out Rigidbody rb)) 
            {
                rb.linearDamping = 5f;
            }
            if (player.TryGetComponent(out CS_Player_Movement pMovement)) 
            {
                pMovement.bCanJump = true;
            }
        }
        if (other.gameObject.CompareTag("Ice"))
        {
            if (player.TryGetComponent(out Rigidbody rb))
            {
                rb.linearDamping = 3.25f;
            }
            if (player.TryGetComponent(out CS_Player_Movement pMovement))
            {
                pMovement.bCanJump = true;
            }
        }
        if (other.gameObject.CompareTag("Water"))
        {
            if (player.TryGetComponent(out CS_Player_Movement pMovement))
            {
                pMovement.bCanJump = true;
            }
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            if (player.TryGetComponent(out Rigidbody rb))
            {
                rb.linearDamping = 5f;
            }
            if (player.TryGetComponent(out CS_Player_Movement pMovement))
            {
                pMovement.bCanJump = false;
            }
        }
        if (other.gameObject.CompareTag("Ice"))
        {
            if (player.TryGetComponent(out Rigidbody rb))
            {
                rb.linearDamping = 3.25f;
            }
            if (player.TryGetComponent(out CS_Player_Movement pMovement))
            {
                pMovement.bCanJump = false;
            }
        }
    }
}
