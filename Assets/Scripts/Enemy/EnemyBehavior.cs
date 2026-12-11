using UnityEngine;
using System.Collections;
using UnityEngine.VFX;

public class EnemyBehavior : MonoBehaviour
{
    [SerializeField] private float _defeatAnimationTime = 1.5f;
    private SceneController _sceneController;
    private static float _health = 200f;
    private float _healthInstance;
    private bool _canAttack = true;
    [SerializeField] private float _attackCoolDownTime = 5.0f;
    [SerializeField] private GameObject _hurtEffectPrefab;
    private ScoreTracker scoreTracker;
    [Header ("Audio")]
    [SerializeField] private AudioClip _hitSound;
    [SerializeField] private AudioClip _deathSound;
    [SerializeField] private AudioClip _castleHitSound;

    private void Start()
    {
        _sceneController = GameObject.Find("SceneController").GetComponent<SceneController>();
        _healthInstance = _health;
        scoreTracker = ScoreTracker.Instance;
    }

    private void OnDestroy()
    {
        _sceneController._enemies.Remove(gameObject);
    }

    public void ReactToHit(float damage)
    {
        scoreTracker.addToScore(10);
        //Debug.Log("Health Total: " + _health + " Health Instance:" + _healthInstance);
        PathAI pathBehavior = GetComponent<PathAI>();
        _healthInstance -= damage;
        pathBehavior.changeAgentSpeed(_healthInstance, _health);
        Instantiate(_hurtEffectPrefab, transform.position, Quaternion.identity);
        SFXManager.Instance.PlaySound(_hitSound);
        if (_healthInstance <= 0)
        {
            if (pathBehavior)
            {
                pathBehavior.IsAlive = false;
            }
            ScoreTracker.Instance.addToScore(50);
            SFXManager.Instance.PlaySound(_deathSound);
            StartCoroutine(DefeatAnimation());
        }
    }

    public static void increaseHealth(float value)
    {
        _health += value;
        Debug.Log("health = " + _health);
    }

    private IEnumerator DefeatAnimation()
    {
        Quaternion initRotation = transform.rotation;

        // to combine the effect of two quaternions, we can multiply them
        Quaternion endRotation = transform.rotation * Quaternion.Euler(-75.0f, 0.0f, 0.0f);

        float elapsedTime = 0.0f;

        while (elapsedTime < _defeatAnimationTime)
        {
            // Interpolate between A and B based on an Alpha value
            transform.rotation = Quaternion.Lerp(initRotation, endRotation, elapsedTime / _defeatAnimationTime);

            elapsedTime += Time.deltaTime;

            yield return null;
        }

        transform.rotation = endRotation;

        Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Fireball"))
        {
            ReactToHit(FireBallBehavior._damage);
            GameObject fireball = other.gameObject;
            if (fireball.TryGetComponent(out FireBallBehavior fireballbehavior))
            {
                Destroy(fireball);
                Debug.Log("fireball Destroyed?");
            }
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Castle") && _canAttack)
        {
            dealDamageToCastle();
        }
    }

    private void dealDamageToCastle()
    {
        CastleBehavior.Instance.takeDamage(100.0f);
        SFXManager.Instance.PlaySound(_castleHitSound);
        Destroy(gameObject);
    }

    private IEnumerator attackCoolDown()
    {
        _canAttack = false;
        float coolDown = _attackCoolDownTime;
        while (coolDown > 0.0f)
        {
            coolDown -= Time.deltaTime;
            yield return null;
        }
        _canAttack = true;
    }
}
