using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class CS_Penguin_Palace_AI : MonoBehaviour
{
    [SerializeField] public NavMeshAgent agent;
    [SerializeField] GameObject[] wavePoints;
    void Start()
    {
        wavePoints = new GameObject[wavePoints.Length];
        wavePoints = GameObject.FindGameObjectsWithTag("Palace Wave Points");
        agent = GetComponent<NavMeshAgent>();
        StartCoroutine(RandomPT());
    }
    void PenguinTravel()
    {
        int randomPosNum;
        randomPosNum = Random.Range(1, wavePoints.Length);
        agent.SetDestination(wavePoints[randomPosNum].transform.position);
    }

    IEnumerator RandomPT()
    {
        yield return new WaitForSeconds(5);
        PenguinTravel();
        yield return null;
        StartCoroutine(RandomPT());
    }
}