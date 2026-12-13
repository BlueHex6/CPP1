using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;

public class AudioPlayback : MonoBehaviour
{

    #region Singleton Pattern
    private static AudioPlayback instance;
    public static AudioPlayback Instance => instance;
    #endregion

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            return;
        }

        Destroy(gameObject);
    }

    [UnitHeaderInspectable("Player Sounds")]
    public AudioClip jumpSound;
    public AudioClip fireSound;
    public AudioClip oneUpSound;
    public AudioClip pauseSound;
    public AudioClip stompSound;
    public AudioClip victory;
    public AudioClip defeat;
    public AudioClip respawn;
    public AudioClip powerup;
    public AudioClip airjump;

    public AudioMixerGroup masterMixer;
    public AudioMixerGroup musicMixer;
    public AudioMixerGroup sfxMixer;

    //this function is used for when you want to play the sound on the requestor gameobject
    public void RequestOneShotSound(AudioClip clip, GameObject requestor, AudioMixerGroup mixerGroup = null)
    {
        if (!requestor)
        {
            return;
        }
        if (!mixerGroup)
        {
            Debug.LogWarning($"Mixer group is not specified on {requestor.ToString()}. Using default mixergroup");
            return;
        }

        AudioSource source = requestor.GetComponent<AudioSource>();
        if (!source)
        {
            source = requestor.AddComponent<AudioSource>();
        }
        source.outputAudioMixerGroup = mixerGroup;
        source.PlayOneShot(clip);
    }

    //this function is used for when the gameObject is destroyed when you want to play the clip. It will create a new gameObject and play the sound before cleaning it up.
    public void RequestOneShotSound(AudioClip clip, AudioMixerGroup mixerGroup)
    {
        if (!mixerGroup)
        {
            Debug.LogWarning("Mixer group is not specified. Using default mixergroup");
            mixerGroup = masterMixer;
        }

        GameObject soundObject = new GameObject("OneShotSound");
        AudioSource source = soundObject.AddComponent<AudioSource>();

        source.PlayOneShot(clip);
        Destroy(soundObject, clip.length);
    }
}
