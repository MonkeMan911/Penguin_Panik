using UnityEngine;

public class CS_Penguin_AI : MonoBehaviour
{

    void Start()
    {

    }

    private void Update()
    {

    }

    void PenguinTravel() 
    {
        float y = 0f;
        y = Mathf.Clamp(y, -21, 22);
        float x = 0f;
        x = Mathf.Clamp(x, -19, 20);

    }
}
