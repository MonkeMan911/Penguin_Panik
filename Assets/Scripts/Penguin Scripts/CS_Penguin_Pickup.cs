using TreeEditor;
using UnityEngine;

public class CS_Penguin_Pickup : MonoBehaviour, IInteractable
{
    [SerializeField] Transform middleObject;
    [SerializeField] bool isInteracted = false;
    [HideInInspector] public bool isHolding = false;
    void Start()
    {
        isHolding = false;
        middleObject = FindAnyObjectByType<CS_Empty_Hand_Script>().transform;
    }
    void Update()
    {
        if (isHolding) 
        {
            if (Input.GetKeyDown(KeyCode.G))
            {
                isInteracted = false;
            }
        }
      
        if (isInteracted) 
        {
            transform.parent = middleObject;
            transform.localPosition = Vector3.zero;
            transform.rotation = middleObject.transform.rotation;
            isHolding = true;
        }
        if (!isInteracted) 
        {
            transform.parent = null;
            isHolding = false;
        }
    }

    public void Interact() 
    {
        isInteracted = true;
    }
}
