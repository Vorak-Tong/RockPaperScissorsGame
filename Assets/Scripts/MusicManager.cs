using UnityEngine;

public class MusicManager : MonoBehaviour
{
    private static MusicManager instance;

    void Awake()
    {
        // Check if there is already a MusicManager existing
        if (instance == null)
        {
            // If not, set this one as the main instance
            instance = this;
            // The MAGIC LINE: Keep this object alive when changing scenes
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            // If a MusicManager already exists (like when you return to the Menu),
            // destroy this NEW one so we don't have double music!
            Destroy(gameObject);
        }
    }
}