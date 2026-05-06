using UnityEngine;

public class PlattformScript : MonoBehaviour
{
    [SerializeField] private float platformSpeed;
    [SerializeField] private Vector3 start;
    [SerializeField] private Vector3 end;
    


    private Vector3 lastPosition;
    private Vector3 currentVelocity;


    void FixedUpdate()
    {
        lastPosition = transform.position;
        float pingPong = Mathf.PingPong(Time.time * platformSpeed, 1.0f);
        Vector3 newPosition = Vector3.Lerp(start, end, pingPong);

        currentVelocity = (newPosition - lastPosition) / Time.fixedDeltaTime;

        transform.position = newPosition;
        lastPosition = newPosition;
    }

    public Vector3 GetVelocity()
    {
        return currentVelocity;
    }
}
