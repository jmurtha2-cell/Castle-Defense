using UnityEngine;
using UnityEngine.AI;

public class PathAI : MonoBehaviour
{
    [SerializeField] private float _speed = 15.0f;
    //[SerializeField] private float _obstacleRange = 5.0f;
    private readonly float _sphereRadius = 0.75f;
    [SerializeField] private float _gravity = -9.8f;
    [SerializeField] private Rigidbody _rb;
    [SerializeField] private NavMeshAgent _agent;
    [SerializeField] private Transform _target;
    [SerializeField] private Transform[] _waypoints;
    [SerializeField] private float _arrivalThreshold = 1.0f;
    [SerializeField] private float _minSpeed = 1.0f;

    private int _waypointIndex;
    private bool _reachedEnd = false;

    private bool _isAlive;
    public bool IsAlive
    {
        get => _isAlive;
        set
        {
            _isAlive = value;
            if (_agent != null && _agent.isOnNavMesh)
            {
                _agent.isStopped = !value;
            }
        }
    }

    private GameObject _fireball;
    [SerializeField] private GameObject _fireballPrefab;

    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        _rb = GetComponent<Rigidbody>();

        if (_rb != null)
        {
            _rb.isKinematic = true;
        }

        _agent.speed = _speed;
        IsAlive = true;
    }

    private void Update()
    {
        if (!IsAlive || _reachedEnd || _waypoints == null || _waypoints.Length == 0)
        {
            return;
        }

        if (!_agent.isOnNavMesh)
        {
            Debug.Log("not on nav mesh");
            return;
        }

        if (_agent.pathPending)
        {
            return;
        }

        if (!_agent.hasPath)
        {
            _target = _waypoints[_waypointIndex];
            if (_target != null && _agent.isActiveAndEnabled)
            {
                _agent.SetDestination(_target.position);
            }
            return;
        }

        float stopDistance = Mathf.Max(_arrivalThreshold, _agent.stoppingDistance);
        if (_agent.remainingDistance <= stopDistance)
        {
            if (_waypointIndex >= _waypoints.Length - 1)
            {
                _reachedEnd = true;
                _agent.ResetPath();
                return;
            }

            _waypointIndex++;
            _target = _waypoints[_waypointIndex];
            if (_target != null && _agent.isActiveAndEnabled)
            {
                _agent.SetDestination(_target.position);
            }
        }
    }

    public void changeAgentSpeed(float health, float maxHealth)
    {
        _speed = _speed * (health / maxHealth);
        _agent.speed = _speed;
        if (_agent.speed < _minSpeed)
        {
            _agent.speed = _minSpeed;
        }
    }

    public void setWaypointGroup(Transform[] waypoints)
    {
        _waypoints = waypoints;
        _waypointIndex = 0;
        _reachedEnd = false;
        _target = _waypoints[_waypointIndex];
        if (_agent != null && _agent.isOnNavMesh && _target != null)
        {
            _agent.SetDestination(_target.position);
        }
    }
}

