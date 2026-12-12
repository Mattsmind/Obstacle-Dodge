using UnityEngine;

public class Scorer : MonoBehaviour
{
    int hits;

    void Start()
    {
        hits = 0;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag != "Hit" && collision.gameObject.tag != "Floor")
        {
            hits++;
            Debug.Log("You've bumped into things this many times: " + hits);            
        }

    }
}
