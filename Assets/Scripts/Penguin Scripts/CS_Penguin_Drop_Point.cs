using UnityEngine;
using UnityEngine.AI;

public class CS_Penguin_Drop_Point : MonoBehaviour
{
    [SerializeField] Vector3 jailOffset;
    [SerializeField] int amountInside;
    bool canAdd1 = false;
    [SerializeField] GameObject[] penguins;

    private void Start()
    {
        penguins = GameObject.FindGameObjectsWithTag("Penguin");
    }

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
                Debug.Log("Centered");
            }
            if (!canAdd1) 
            {
                canAdd1 = true;
                amountInside++;
            }
            if (amountInside >= 1)
            {
                if (penguins[penguins.Length - 1].gameObject.TryGetComponent(out NavMeshAgent navAgent) && penguins[penguins.Length -1 ].gameObject.TryGetComponent(out CS_Penguin_AI penguinAI))
                {
                    penguinAI.agent.isStopped = true;
                    penguinAI.StopAllCoroutines();
                    navAgent.enabled = false;
                    Debug.Log(navAgent.enabled);
                }
            }
        }
    }
}
