using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Jewel : MonoBehaviour
{
    [SerializeField] private CanvasGroup victory;
    [SerializeField] private CanvasGroup hudCanvasGroup;
    [SerializeField] private float fadingTime = 2.0f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            StartCoroutine(FadeIn());
            
        }
    }

    private IEnumerator FadeIn()
    {      
        float timer = 0.0f;
        while (timer < this.fadingTime)
        {
            float percent = timer / this.fadingTime;
            this.hudCanvasGroup.alpha = 1.0f - percent;
            this.victory.alpha = percent;
            yield return null;
            timer += Time.deltaTime;
        }
        this.hudCanvasGroup.alpha = 0.0f;
        this.victory.alpha = 1.0f;
    }
}
