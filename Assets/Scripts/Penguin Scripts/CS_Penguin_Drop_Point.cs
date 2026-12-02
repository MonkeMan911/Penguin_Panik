using UnityEngine;

public class CS_Penguin_Drop_Point : MonoBehaviour
{
    [SerializeField] Vector3 jailOffset;
    [SerializeField] int amountInside;
    bool canAdd1 = false;
    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.TryGetComponent(out CS_Penguin_Pickup PP))
        {
            if (PP.isHolding)
            {
                Debug.Log("Drop Me First");
            }
            if (PP.isHolding == false) 
            {
                PP.transform.parent = this.transform;
                PP.transform.localPosition = Vector3.zero + jailOffset;
                Debug.Log("Centered");
            }
            if (!canAdd1) 
            {
                canAdd1 = true;
                amountInside++;
            }
        }
    }

    private void Update()
    {
        if (amountInside >= 1) 
        {
            
        }
    }
}
