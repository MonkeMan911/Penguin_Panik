using UnityEngine;

public class CS_Swimming : MonoBehaviour
{
    [SerializeField] GameObject swimFilter;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") || other.CompareTag("Penguin"))
        {
            if (other.gameObject.TryGetComponent(out Rigidbody rb))
            {
                rb.AddForce(Vector3.down, ForceMode.Impulse);
            }
        }
    }
    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player") || other.CompareTag("Penguin")) 
        {
            if (other.gameObject.TryGetComponent(out Rigidbody rb)) 
            {
                rb.useGravity = false;
            }
        }
        if (other.CompareTag("Player")) 
        {
            swimFilter.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") || other.CompareTag("Penguin"))
        {
            if (other.gameObject.TryGetComponent(out Rigidbody rb)) 
            {
                rb.useGravity = true;
                
            }
        }
        if (other.CompareTag("Player"))
        {
            swimFilter.SetActive(false);
        }
    }
}
