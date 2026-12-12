using UnityEngine;

public class Dropper : MonoBehaviour
{
    [SerializeField] float timeToWait = 3f;

    MeshRenderer myMeshRedender;
    Rigidbody myRigidbody;

    void Start()
    {
        myMeshRedender = GetComponent<MeshRenderer>();
        myRigidbody = GetComponent<Rigidbody>();
        
        myMeshRedender.enabled = false;
        myRigidbody.useGravity = false;
    }

    void Update()
    {
        if (Time.time >= timeToWait)
        {
            Debug.Log("LOOK OUT!!!");

            myMeshRedender.enabled = true;
            myRigidbody.useGravity = true;
        }
    }
}
