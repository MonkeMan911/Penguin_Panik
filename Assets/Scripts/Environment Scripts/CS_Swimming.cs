using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CS_Swimming : MonoBehaviour
{
    [SerializeField] GameObject swimFilter;
    [SerializeField] bool bStartDrowning;
    [SerializeField] bool bBreathing;
    private GameObject playerPos;
    public GameObject o2Slider;
    [SerializeField] Image swimWarningMessage;
    private float swimY;
    int index = 0;
    [SerializeField] private float maxOxygenLevels;
    private float currentOxygenLevels;

    private void Start()
    {
        swimWarningMessage.gameObject.SetActive(false);
        playerPos = GameObject.FindGameObjectWithTag("Player");
        swimY = playerPos.transform.position.y;
        Debug.Log(swimY);
        if (o2Slider.TryGetComponent(out Slider oxygenSlider))
        {
            oxygenSlider.maxValue = maxOxygenLevels;
            oxygenSlider.enabled = false;
            oxygenSlider.gameObject.SetActive(false);
            currentOxygenLevels = maxOxygenLevels;
            oxygenSlider.value = currentOxygenLevels;
            Debug.Log("Set Levels " + oxygenSlider.value);
        }
        bStartDrowning = false;
        bBreathing = false;
    }

    private void Update()
    {
        if (bStartDrowning && !bBreathing)
        {
            currentOxygenLevels -= Time.deltaTime;
            if (o2Slider.TryGetComponent(out Slider oxySlider)) 
            {
                oxySlider.value = currentOxygenLevels;
            }
            if (currentOxygenLevels <= 0)
            {
                SceneManager.LoadScene("Penguin Panik");
            }
        }
        else if (!bStartDrowning && bBreathing)
        {
            currentOxygenLevels += Time.deltaTime;
            if (currentOxygenLevels >= maxOxygenLevels)
            {
                currentOxygenLevels = maxOxygenLevels;
                bBreathing = false;
            }
        }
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
            if (o2Slider.gameObject.TryGetComponent(out Slider oxygenSlider)) 
            {
                oxygenSlider.enabled = true;
                oxygenSlider.gameObject.SetActive(true);
                currentOxygenLevels = maxOxygenLevels;
                oxygenSlider.value = currentOxygenLevels;
                Debug.Log("Levels " + oxygenSlider.value);
            }
            if (o2Slider != null)
            {
                bStartDrowning = true;
                Debug.Log("start drowing");
            }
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
            if (o2Slider.gameObject.TryGetComponent(out Slider oxygenSlider)) 
            {
                oxygenSlider.enabled = false;
                oxygenSlider.gameObject.SetActive(false);
                oxygenSlider.value = maxOxygenLevels;
                Debug.Log("Levels " + oxygenSlider.value);
            }
            swimWarningMessage.gameObject.SetActive(false);
            bStartDrowning = false;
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
