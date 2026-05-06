using UnityEngine;

public class RandomWalk : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] float speed = 0.1f;
    Vector3 direction;
    Rigidbody rb;
    
    void Start() {
        rb = GetComponent<Rigidbody>();
    }
    void FixedUpdate()
    {
        if (Time.frameCount % 60 == 0)
            direction = new Vector3(Random.Range(-1f, 1f), 0, Random.Range(-1f, 1f)).normalized;

        var move = direction * speed;

        rb.MovePosition(rb.position + move * Time.fixedDeltaTime);
        if (direction != Vector3.zero) rb.rotation = Quaternion.LookRotation(direction);
        this.animator.SetBool("isWalking", move != Vector3.zero);
    }
}
