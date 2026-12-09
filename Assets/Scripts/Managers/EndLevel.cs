using UnityEngine;

public class EndLevel : MonoBehaviour
{
    public AudioClip pickupSound;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerController controller = collision.GetComponent<PlayerController>();
            if (pickupSound)
            {
                AudioPlayback.Instance.RequestOneShotSound(pickupSound, AudioPlayback.Instance.sfxMixer);
            }
            Destroy(gameObject);
        }

    }
}
