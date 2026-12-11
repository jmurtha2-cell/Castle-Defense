using UnityEngine;
using System.Collections;

public class FireBallBehavior : MonoBehaviour
{
    [SerializeField] private float _speed = 30.0f;
    [SerializeField] private float _lifespan = 3.0f;
    [SerializeField] public static float _damage = 50.0f;
    private Rigidbody _rb;
    private Vector3 _location;
    public Vector3 _target;
    private Vector3 _angle;
    private bool _isAimed;
    private Vector3 _linearVelocity;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _location = transform.position;
        StartCoroutine(Lifespan());
        _angle = Quaternion.Euler(RayShooter.Instance.getXRotation(), MouseLook.Instance.getYRotation(), 0f) * Vector3.forward;
        if (_isAimed)
        {
            Debug.Log("actually aimed true");
            _linearVelocity = (_target - _location).normalized * _speed;
        }
        else
        {
            Debug.Log("actually aimed false");
            _linearVelocity = _angle.normalized * _speed;
        }
            
    }

    public void getTarget(Vector3 Target)
    {
        _target = Target;
    }

    public void isAimed(bool booleanValue)
    {
        _isAimed = booleanValue;
        Debug.Log("is Aimed is " + booleanValue);
    }

    // Update is called once per frame
    void Update()
    {
        _rb.linearVelocity = _linearVelocity;
    }

    /*
    void OnCollisionEnter (Collision other)
    {
        Debug.Log("Damage dealt?");
        if (other.gameObject.CompareTag("Enemy"))
        {
            if (other.gameObject.TryGetComponent(out EnemyBehavior enemybehavior))
            {                
                enemybehavior.ReactToHit(_damage);
            }
        }
    }
    */

    IEnumerator Lifespan()
    {
        float lifespan = _lifespan;
        while (lifespan > 0)
        {
            lifespan -= Time.deltaTime;
            yield return null;
        }
        Destroy(gameObject);
    }

    public void deleteGameObject()
    {
        Destroy(gameObject);
    }
}
