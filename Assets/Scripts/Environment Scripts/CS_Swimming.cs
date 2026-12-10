using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class CS_Swimming : MonoBehaviour
{
    [SerializeField] GameObject swimFilter;
    private GameObject playerPos;
    [SerializeField] Image swimWarningMessage;
    private float swimY;
    int index = 0;

    private void Start()
    {
        swimWarningMessage.gameObject.SetActive(false);
        playerPos = GameObject.FindGameObjectWithTag("Player");
        swimY = playerPos.transform.position.y;
        Debug.Log(swimY);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (other.gameObject.TryGetComponent(out Rigidbody rb))
            {
                rb.AddForce(Vector3.up, ForceMode.Impulse);
            }
            swimWarningMessage.gameObject.SetActive(true);
        }
        if (other.CompareTag("Penguin")) 
        {
            if (other.gameObject.TryGetComponent(out Rigidbody rb))
            {
                rb.AddForce(Vector3.up, ForceMode.Impulse);

            }
        }
    }
    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player")) 
        {
            if (other.gameObject.TryGetComponent(out Rigidbody rb)) 
            {
                rb.useGravity = false;
                swimFilter.SetActive(true);
                if (swimY >= 2) 
                {
                    rb.AddForce(Vector3.down, ForceMode.Impulse);
                }
            }
            StartCoroutine(SwimWarningLerp());
        }
        if (other.CompareTag("Penguin")) 
        {
            if (other.gameObject.TryGetComponent(out Rigidbody rb))
            {
                rb.useGravity = false;
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (other.gameObject.TryGetComponent(out Rigidbody rb)) 
            {
                rb.useGravity = true;
                swimFilter.SetActive(false);
            }
            swimWarningMessage.gameObject.SetActive(false);
        }
        if (other.CompareTag("Penguin"))
        {
            if (other.gameObject.TryGetComponent(out Rigidbody rb))
            {
                rb.useGravity = true;
            }
        }
    }

    IEnumerator SwimWarningLerp() 
    {
        float targetValue = 0;
        float originValue = swimWarningMessage.canvasRenderer.GetAlpha();
        
        if (index == 0)
        {
            targetValue = 0;
            index = 1;
        }
        else if (index == 1) 
        {
            targetValue = 1;
            index = 0;
        }

        float timeToGo = 1;
        float timeElapsed = 0;
        while (timeElapsed < timeToGo) 
        {
            float alphaValue = swimWarningMessage.canvasRenderer.GetAlpha();
            alphaValue = Mathf.Lerp(originValue, targetValue, timeElapsed / timeToGo);
            timeElapsed += Time.deltaTime;
            swimWarningMessage.canvasRenderer.SetAlpha(alphaValue);
            yield return null;
        }
        swimWarningMessage.canvasRenderer.SetAlpha(targetValue);
        StartCoroutine(SwimWarningLerp());
    }
}
