using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;
    [SerializeField] private AudioSource _musicSource;
    [SerializeField] AudioClip _homeScreenMusic;
    [SerializeField] AudioClip _playMusic;
    [SerializeField] AudioClip _endScreenMusic;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        _musicSource = gameObject.GetComponent<AudioSource>();
        PlayTrack(_homeScreenMusic);
    }

    public void PlayTrack(AudioClip newClip)
    {
        _musicSource.clip = newClip;
        _musicSource.Play();
    }

    public void SwitchTrackToPlayMusic()
    {
        // Prevent restarting the track if it is already playing
        if (_musicSource.clip == _playMusic && _musicSource.isPlaying)
            return;

        _musicSource.Stop();
        _musicSource.clip = _playMusic;
        _musicSource.Play();
    }

    public void SwitchTrackToHomeScreenMusic()
    {
        // Prevent restarting the track if it is already playing
        if (_musicSource.clip == _homeScreenMusic && _musicSource.isPlaying)
            return;

        _musicSource.Stop();
        _musicSource.clip = _homeScreenMusic;
        _musicSource.Play();
    }

    public void SwitchTrackToEndScreenMusic()
    {
        // Prevent restarting the track if it is already playing
        if (_musicSource.clip == _endScreenMusic && _musicSource.isPlaying)
            return;

        _musicSource.Stop();
        _musicSource.clip = _endScreenMusic;
        _musicSource.Play();
    }
}
