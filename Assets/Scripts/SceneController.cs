using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using TMPro;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    public static SceneController Instance { get; private set; }
    [SerializeField] private GameObject _enemyPrefab;
    [SerializeField] private Transform _enemyParent;
    [SerializeField] private float _waitTime;
    [HideInInspector] public List<GameObject> _enemies = new List<GameObject>();
    [SerializeField] private TMP_Text _nextWaveInText;
    [SerializeField] private TMP_Text _timerText;
    [SerializeField] private TMP_Text _waveCompletedText;
    [SerializeField] private TMP_Text _waveNumberText;
    [SerializeField] private TMP_Text _scoreNumberText;
    [SerializeField] private TMP_Text _turretsNumber;
    [SerializeField] private float _waveCompletedTextShowTime;
    [SerializeField] private Vector3[] _enemySpawnPoints;
    [SerializeField] private Vector3 _castlePosition;
    [SerializeField] private int _numTurretsPerCompletedWave;
    [SerializeField] private float _enemyHealthIncreaseAmount = 100f;
    [SerializeField] private Transform[] _wayPointArraysGroupParents;
    [SerializeField] private float _powerUpDuration = 5.0f;
    private bool _poweredUp = false;
    private Transform _wayPointGroup;
    private Transform[] _wayPointGroupArray;
    private int _wave = 0;
    private bool _inPreparePhase = false;
    public bool _isPaused = false;
    private bool _inStartingPhase = true;
    private bool _isSpawning = false;

    [Header ("Audio")]
    [SerializeField] private AudioClip _waveStartSound;
    [SerializeField] private AudioClip _waveEndSound;
    [SerializeField] private AudioClip _powerUpSound;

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
        //Debug.Log("Start called");
        StartCoroutine(startingPhase());
        _waveCompletedText.enabled = false;
        ScoreTracker.Instance.resetScore();
        MusicManager.Instance.SwitchTrackToPlayMusic();
    }

    private void Update()
    {
        if (_enemies.Count == 0 && !_inPreparePhase && !_inStartingPhase && !_isSpawning)
        {
            ScoreTracker.Instance.addToScore(500);
            StartCoroutine(preparePhase());
            StartCoroutine(waveCompletedText());
        }
    }

    private void getWayPointGroup(int index)
    {
        _wayPointGroup = _wayPointArraysGroupParents[index];
        _wayPointGroupArray = new Transform[_wayPointGroup.childCount];
        for (int i = 0; i < _wayPointGroup.childCount; i++)
        {
            _wayPointGroupArray[i] = _wayPointGroup.GetChild(i);
        }
    }

    private void respawnEnemies()
    {
        SFXManager.Instance.PlaySound(_waveStartSound);
        _isSpawning = true;
        _wave++;
        StartCoroutine(EnemySpawningTiming());
        _nextWaveInText.enabled = false;
        _timerText.enabled = false;
        _waveNumberText.SetText(_wave + "");
    }

    private IEnumerator EnemySpawningTiming()
    {
        for (int i = 0; i < _wave * 5; i++)
        {
            int spawnPointNumber = Random.Range(0,_enemySpawnPoints.Length);
            Vector3 spawnLocation = _enemySpawnPoints[spawnPointNumber];
            float orientation = Mathf.Atan2(_castlePosition.x - spawnLocation.x, _castlePosition.z - spawnLocation.z) * Mathf.Rad2Deg;
            GameObject enemy = Instantiate(
                _enemyPrefab,
                new Vector3(spawnLocation.x, 0.1f, spawnLocation.z), 
                Quaternion.Euler(0.0f, orientation, 0.0f),
                _enemyParent
            );

            if (enemy.TryGetComponent<NavMeshAgent>(out NavMeshAgent navMeshAgent))
            {
                if (NavMesh.SamplePosition(enemy.transform.position, out NavMeshHit hit, 5.0f, NavMesh.AllAreas))
                {
                    Debug.Log("agent warped");
                    navMeshAgent.Warp(hit.position);
                }
            }
            _enemies.Add(enemy);
            getWayPointGroup(spawnPointNumber);
            if (enemy.TryGetComponent<PathAI>(out PathAI pathAI)){
                pathAI.setWaypointGroup(_wayPointGroupArray);
                
            }
            yield return new WaitForSeconds(Random.Range(1.0f, 3.0f));
        }
        _isSpawning = false;
    }

    private IEnumerator preparePhase()
    {
        //Debug.Log("in prepare phase");
        _inPreparePhase = true;
        EnemyBehavior.increaseHealth(_enemyHealthIncreaseAmount);
        for (int i = 0; i < _numTurretsPerCompletedWave; i++)
        {
            Inventory.Instance.getNewTurret();
        }
        _nextWaveInText.enabled = true;
        _timerText.enabled = true;
        float timeLeft = _waitTime;
        while (timeLeft > 0)
        {
            if (!_isPaused){
                _timerText.SetText("{0:00}:{1:00}", (int)(timeLeft / 60), (int)(timeLeft % 60));
                yield return new WaitForSeconds(1.0f);
                timeLeft--;
            }
            yield return null;
        }
        _inPreparePhase = false;
        respawnEnemies();
    }

    private IEnumerator waveCompletedText()
    {
        SFXManager.Instance.PlaySound(_waveEndSound);
        //Debug.Log("wave completed text enabled");
        _waveCompletedText.enabled = true;
        yield return new WaitForSeconds(_waveCompletedTextShowTime);
        _waveCompletedText.enabled = false;
    }

    private IEnumerator startingPhase()
    {
        //Debug.Log("in starting phase");
        _inStartingPhase = true;
        _waveCompletedText.enabled = false;
        _nextWaveInText.enabled = true;
        yield return new WaitForSeconds(_waveCompletedTextShowTime);
        respawnEnemies();
        _inStartingPhase = false;
    }

    public void gameEnd()
    {
        Debug.Log("Game Ended");
        int score = ScoreTracker.Instance.getScore();
        ScoreTracker.Instance.setEndScore(score);
        SceneManager.LoadScene("EndScreen");
    }

    public TMP_Text getScoreNumberTMPText()
    {
        return _scoreNumberText;
    }

    public void updateTurretNumberTMP(int number)
    {
        _turretsNumber.SetText("" + number);
    }

    public void startPowerUp()
    {
        ScoreTracker.Instance.addToScore(100);
        SFXManager.Instance.PlaySound(_powerUpSound);
        StartCoroutine(playerPowerUp());
    }

    private IEnumerator playerPowerUp()
    {
        _poweredUp = true;
        FPSInput.Instance.speedUp();
        RayShooter.Instance.speedUpCoolDown();
        float duration = _powerUpDuration;
        while (duration > 0.0f)
        {
            duration -= Time.deltaTime;
            yield return null;
        }
        FPSInput.Instance.resetSpeed();
        RayShooter.Instance.resetCoolDownSpeed();
        _poweredUp = false;
    }
}
