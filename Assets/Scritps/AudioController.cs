using UnityEngine;

public class AudioController : MonoBehaviour
{
    [SerializeField]
    AudioClip winSound, loseSound, cardFlip;
    [SerializeField]
    AudioSource source;

    public static AudioController instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(instance);
        }
        else
            Destroy(gameObject);
    }

    void Start()
    {
        source = GetComponent<AudioSource>();
    }

    public void PlayFlip()
    {
        source.pitch = Random.Range(0.95f, 1.05f);
        source.PlayOneShot(cardFlip);
    }

    public void PlayWin()
    {
        source.pitch = 1;
        source.PlayOneShot(winSound);
    }

    public void PlayLose()
    {
        source.pitch = 1;
        source.PlayOneShot(loseSound);
    }
}
