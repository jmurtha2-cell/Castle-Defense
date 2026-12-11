using UnityEngine;
using System.Collections;

public class RayShooter : MonoBehaviour
{
    public static RayShooter Instance {get; private set;}

    private Camera _cam;

    private GameObject _fireball;
    [SerializeField] private GameObject _fireballPrefab;
    [SerializeField] private GameObject _ground;

    [Header ("fireballs")]
    [SerializeField] private float _coolDown;
    private float _normalCoolDown;
    private bool _canShoot = true;

    [Header ("Audio")]
    [SerializeField] private AudioClip[] _fireballShootSound;
    [SerializeField] private AudioClip _turretPlaceSound;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        _normalCoolDown = _coolDown;
        _cam = GetComponent<Camera>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0) && _canShoot)
        {
            Vector3 point = new(_cam.pixelWidth * 0.5f, _cam.pixelHeight * 0.5f, 0.0f);

            Ray ray = _cam.ScreenPointToRay(point);

            RaycastHit hit;

            ShootFireBall();

            int randomfireballsound = Random.Range(0, _fireballShootSound.Length);
            SFXManager.Instance.PlaySound(_fireballShootSound[randomfireballsound]);

            if (Physics.Raycast(ray, out hit))
            {
                GameObject hitObj = hit.transform.gameObject;

                // EnemyBehavior enemyBehavior = hitObj.GetComponent<EnemyBehavior>();

                // if (enemyBehavior)
                // {
                //     enemyBehavior.ReactToHit();
                // }
                // else
                // {
                //     StartCoroutine(SphereIndicator(hit.point));
                // }

                //StartCoroutine(SphereIndicator(hit.point));
            }
        }

        if (Input.GetMouseButtonDown(1))
        {
            Vector3 point = new(_cam.pixelWidth * 0.5f, _cam.pixelHeight * 0.5f, 0.0f);

            Ray ray = _cam.ScreenPointToRay(point);

            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                GameObject hitObj = hit.transform.gameObject;

                if (hitObj == _ground)
                {
                    Inventory.Instance.placeTurret(hit.point);

                    SFXManager.Instance.PlaySound(_turretPlaceSound);
                }
            }
        }
    }

    /*
    private IEnumerator SphereIndicator(Vector3 position)
    {
        GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        sphere.transform.position = position;

        yield return new WaitForSeconds(1.0f);

        Destroy(sphere);
    }
    */

    private void ShootFireBall()
    {
        GameObject fireball = Instantiate(_fireballPrefab,
                transform.position, 
                Quaternion.identity);
        StartCoroutine(Cooldown());
        if (fireball.TryGetComponent(out FireBallBehavior fireballbehavior))
        {
            fireballbehavior.isAimed(false);
        }
    }
    /*
    private void OnGUI()
    {
        // size of the area where the GUI will be rendered
        int size = 60;

        float posX = _cam.pixelWidth * 0.5f - size * 0.25f;
        float posY = _cam.pixelHeight * 0.5f - size * 0.25f;

        GUI.contentColor = Color.red;

        GUI.Label(new Rect(posX, posY, size, size), "+");
    }
    */

    public float getXRotation()
    {
        float value = gameObject.transform.eulerAngles.x;
        return value;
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

    public void speedUpCoolDown()
    {
        _coolDown -= 1.0f;
    }

    public void resetCoolDownSpeed()
    {
        _coolDown = _normalCoolDown;
    }
}
