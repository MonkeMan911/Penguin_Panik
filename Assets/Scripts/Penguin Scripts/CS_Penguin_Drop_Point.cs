using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class CS_Penguin_Drop_Point : MonoBehaviour
{
    [SerializeField] Vector3 jailOffset;
    [SerializeField] int amountInside;
    bool canAdd1 = false;
    [SerializeField] GameObject penguin;
    [SerializeField] GameObject player;
    [SerializeField] GameObject teleportPoint;

    private void Start()
    {
        penguin = GameObject.FindGameObjectWithTag("Penguin");
        player = GameObject.FindGameObjectWithTag("Player");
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
                if (penguin.TryGetComponent(out CS_Penguin_AI penguinAI) && penguin.TryGetComponent(out NavMeshAgent navAgent))
                {
                    penguinAI.agent.isStopped = true;
                    penguinAI.StopAllCoroutines();
                    navAgent.enabled = false;
                    Debug.Log(navAgent.enabled);
                }
                StartCoroutine(TeleportDelay());
                amountInside--;
            }
        }
    }

    IEnumerator TeleportDelay() 
    {
        yield return new WaitForSeconds(5);
        player.transform.position = teleportPoint.transform.position;
    }
}
