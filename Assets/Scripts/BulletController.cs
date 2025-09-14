using UnityEngine;
using System;

public class BulletController : MonoBehaviour
{
    public static event Action<GameObject, string> OnBulletHit;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Meteor") || other.CompareTag("UFO") || other.CompareTag("Comet"))
        {
            OnBulletHit?.Invoke(other.gameObject, other.tag);
            gameObject.SetActive(false);
        }
    }
}
