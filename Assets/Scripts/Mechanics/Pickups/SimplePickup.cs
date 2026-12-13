using UnityEngine;

public class SimplePickup : MonoBehaviour
{
    public enum PickupType 
    {
        Health,
        JumpBoost,
    }

    [SerializeField] private PickupType type;

    public AudioClip pickupSound;
    public virtual void OnPlayerPickup(PlayerController interactor) { }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerController controller = collision.GetComponent<PlayerController>();

            switch (type)
            {

                case PickupType.Health:
                    GameManager.Instance.lives++;
                    break;


                case PickupType.JumpBoost:
                    controller.JumpForceChange();
                    break;
            }
            if (pickupSound)
            {
                AudioPlayback.Instance.RequestOneShotSound(pickupSound, AudioPlayback.Instance.sfxMixer);
            }
            Destroy(gameObject);
        }

    }
}
