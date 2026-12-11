using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class EndScreenManager : MonoBehaviour
{
    public static EndScreenManager Instance;

    [SerializeField] TMP_Text _endScoreText;
    [SerializeField] TMP_Text _topScoreText;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        ScoreTracker.Instance.setEndScoreTextCall();
        ScoreTracker.Instance.compareTopScore();
        MusicManager.Instance.SwitchTrackToEndScreenMusic();
    }

    public void setEndScoreText(string score)
    {
        _endScoreText.SetText(score);
    }

    public void setTopScoreText(string score)
    {
        _topScoreText.SetText(score);
    }

    public void toHomeScreen()
    {
        MusicManager.Instance.SwitchTrackToHomeScreenMusic();
        SceneManager.LoadScene("HomeScreen");
    }

    public void playAgain()
    {
        SceneManager.LoadScene("Play");
    }
}
