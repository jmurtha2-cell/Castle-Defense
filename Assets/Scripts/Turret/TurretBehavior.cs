using UnityEngine;
using System.Collections;

public class TurretBehavior : MonoBehaviour
{
    [SerializeField] private GameObject _fireballPrefab;
    [SerializeField] private float _coolDown;
    [SerializeField] private Collider _collider;
    [SerializeField] private AudioClip[] _fireballShootSound;
    private Transform _transform;
    private bool _canShoot = true;

    private void Start()
    {
        _collider = GetComponent<Collider>();
        _transform = GetComponent<Transform>();
    }

    private void Update()
    {
        
    }

    private void OnTriggerStay(Collider other)
    {
        if (_canShoot)
        {
            if (other.CompareTag("Enemy"))
            {
                ShootFireBall(other.transform.position);
                SFXManager.Instance.PlaySound(_fireballShootSound[Random.Range(0, _fireballShootSound.Length)]);
            }
        }
    }

    private void ShootFireBall(Vector3 pos)
    {
        GameObject fireball = Instantiate(_fireballPrefab,
                transform.position, 
                Quaternion.identity);
        rePointTurretModel(pos);
        StartCoroutine(Cooldown());
        if (fireball.TryGetComponent(out FireBallBehavior fireballbehavior))
        {
            fireballbehavior.getTarget(pos);
            fireballbehavior.isAimed(true);
        }
    }

    private IEnumerator Cooldown()
    {
        _canShoot = false;
        float timeRemaining = _coolDown;
        while (timeRemaining > 0.0f && !SceneController.Instance._isPaused)
        {
            timeRemaining -= Time.deltaTime;
            yield return null;
        }
        _canShoot = true;
    }

    private void rePointTurretModel(Vector3 pos)
    {
        Vector3 direction = pos - _transform.position;
        direction.y = 0f;
        float yAngle = Quaternion.LookRotation(direction).eulerAngles.y;
        _transform.localEulerAngles = new Vector3(0f, yAngle, 0f);
    }
}
