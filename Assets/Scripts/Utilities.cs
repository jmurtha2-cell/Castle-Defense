using UnityEngine;
using System;
using TMPro;
using UnityEngine.UI;

public class Utilities : MonoBehaviour
{
    public static Utilities Instance;
    public bool IsPaused { get; private set; }
    
    // Optional event for scripts that need to disable inputs or update UI
    public event Action<bool> OnPauseStateChanged;
    [SerializeField] private TMP_Text _pausedText;
    [SerializeField] private Button _pausedQuitButton;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        _pausedText.enabled = false;
        _pausedQuitButton.gameObject.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P) && !IsPaused)
        {
            Pause(true);
        }
        else if (Input.GetKeyDown(KeyCode.P) && IsPaused)
        {
            Resume();
        }
    }

    public void Pause(bool pauseAudio = true)
    {
        if (IsPaused) return;

        IsPaused = true;
        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        
        if (pauseAudio)
        {
            AudioListener.pause = true;
        }

        OnPauseStateChanged?.Invoke(true);
        _pausedText.enabled = true;
        _pausedQuitButton.gameObject.SetActive(true);
    }

    public void Resume()
    {
        if (!IsPaused) return;

        IsPaused = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        OnPauseStateChanged?.Invoke(false);
        _pausedText.enabled = false;
        _pausedQuitButton.gameObject.SetActive(false);
    }

    public void Toggle(bool pauseAudio = true)
    {
        if (IsPaused) Resume();
        else Pause(pauseAudio);
    }
}
