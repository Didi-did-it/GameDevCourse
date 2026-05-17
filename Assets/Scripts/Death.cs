using UnityEngine;

public class Death : MonoBehaviour
{
    [SerializeField] private GameObject character;
    [SerializeField] private Character script;



    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) {
            Respawn();
        }
    }

    private void Respawn()
    {
        script.SetCurrentHealth(0);
       
    }
}
