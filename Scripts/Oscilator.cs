using UnityEngine;

public class Oscilator : MonoBehaviour
{
    Vector3 StartPosition;
    Vector3 EndPosition;
    float MovementFactor;
    [SerializeField] Vector3 MovementVector;
    [SerializeField] float Speed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartPosition = transform.position;
        EndPosition = StartPosition + MovementVector;
    }

    // Update is called once per frame
    void Update()
    {
        MovementFactor = Mathf.PingPong(Time.time*Speed,1f);
        transform.position = Vector3.Lerp(StartPosition,EndPosition,MovementFactor);
    }
}
