using DG.Tweening;
using System;
using UnityEngine;

public class Flatten : MonoBehaviour
{
    private bool flattened = false;
    [SerializeField] AudioSource deathSound;

    public void Animate()
    {
        if (flattened) return;
        flattened = true;

        var randomWalk = GetComponent<RandomWalk>();
        if (randomWalk != null) randomWalk.enabled = false;

        if (deathSound != null) deathSound.Play();

        var sequence = DOTween.Sequence();
        sequence.Append(transform.DOScaleY(0.0f, 2.2f));
        sequence.OnComplete(() =>
        {
            if (this != null && gameObject != null)
                Destroy(gameObject);
        });
    }
}