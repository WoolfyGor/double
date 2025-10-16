using UnityEngine;

public class BgMusicController : MonoBehaviour
{
    public static BgMusicController instance;

    void Start()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);

        }
        else Destroy(gameObject);
        
    }


    void Update()
    {

    }
}
