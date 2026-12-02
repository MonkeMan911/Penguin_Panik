using UnityEngine;

public class CS_Player_Interact : MonoBehaviour
{
    [SerializeField] Transform playerCam;
    [SerializeField] LayerMask layerMask;
    [SerializeField] float interactDis;
    RaycastHit hitInfo;
    bool canInteract = true;
    void Update()
    {
        Ray ray = new Ray(playerCam.position, playerCam.forward);
        if (Physics.Raycast(ray, out hitInfo, interactDis, layerMask))
        {
            Debug.DrawRay(playerCam.position, playerCam.forward * hitInfo.distance, Color.green);
        }
        else
        {
            Debug.DrawRay(playerCam.position, playerCam.forward * hitInfo.distance, Color.red);
        }

        if (canInteract)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                PlayerInteract();
            }
        }
    }
    
    public void PlayerInteract()
    {
        Ray ray = new Ray(playerCam.position, playerCam.forward);
        if (!Physics.Raycast(ray, out RaycastHit hitInfo, interactDis))
        {
            return;
        }

        if (hitInfo.collider.gameObject.TryGetComponent(out IInteractable interactableObject))
        {
            interactableObject.Interact();
        }
    }
}
