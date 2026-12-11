using UnityEngine;
using TMPro;

public class ScoreTracker : MonoBehaviour
{
    public static ScoreTracker Instance;

    [SerializeField] TMP_Text _scoreTracker;
    int _endScore;
    int _topScore;
    int _score;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        _score = 0;
        _endScore = 0;
        _topScore = 0;
    }

    public void addToScore(int num)
    {
        _score += num;
        _scoreTracker.SetText(_score + "");
    }

    public int getScore()
    {
        return _score;
    }

    public void setEndScore(int score)
    {
        _endScore = score;
    }

    public void setEndScoreTextCall()
    {
        EndScreenManager.Instance.setEndScoreText("" + _endScore);
    }

    public void compareTopScore()
    {
        if(_endScore > _topScore)
        {
            _topScore = _endScore;
        }
        EndScreenManager.Instance.setTopScoreText("" + _topScore);
    }

    public void resetScore()
    {
        _score = 0;
        _scoreTracker = SceneController.Instance.getScoreNumberTMPText();
    }
}
