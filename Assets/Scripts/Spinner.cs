using UnityEngine;

public class Spinner : MonoBehaviour
{
    [SerializeField] float xSpin = 0f; 
    [SerializeField] float ySpin = 0f;
    [SerializeField] float zSpin = 0f;


    void Update()
    {
        transform.Rotate(xSpin, ySpin , zSpin);
    }
}
