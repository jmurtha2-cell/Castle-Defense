using UnityEngine;

public class PowerupManager : MonoBehaviour
{
    [SerializeField] private Vector3 _powerUpSpawnBounds = new Vector3(98.0f, 0.0f, 98.0f);
    [SerializeField, Range(0.000001f, 0.01f)] private float _powerUpSpawnProbability = 0.0001f;
    [SerializeField] private Transform _powerUpParent;
    [SerializeField] private GameObject _powerUpPrefab;
    private GameObject _powerUp;
    private Vector3 _prefabSize;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (_powerUpPrefab.TryGetComponent(out Collider col))
        {
            _prefabSize = col.bounds.size;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (!Utilities.Instance.IsPaused)
        {
            if (!_powerUp && Random.value < _powerUpSpawnProbability)
            {
                Vector3 position = Vector3.zero;
                int counter = 0;
                int maxNumberTries = 30;
                
                // Set your fixed ground/spawn height here (or use a serialized float field like _spawnHeight)
                float fixedYHeight = 0.5f; 

                // Physics.CheckBox requires half-extents (half the full prefab size)
                Vector3 halfExtents = _prefabSize * 0.5f;

                do
                {
                    if (counter > maxNumberTries)
                    {
                        break;
                    }

                    // Uses _powerUpSpawnBounds.x for X and _powerUpSpawnBounds.y for Z
                    position = new Vector3(
                        Random.Range(-_powerUpSpawnBounds.x, _powerUpSpawnBounds.x),
                        2.0f,
                        Random.Range(-_powerUpSpawnBounds.z, _powerUpSpawnBounds.z)
                    );
                    counter++;

                } while (
                    Physics.CheckBox(position, halfExtents, Quaternion.identity) || 
                    Physics.CheckBox(position, halfExtents, Quaternion.Euler(0f, 45f, 0f))
                );

                _powerUp = Instantiate(_powerUpPrefab, position, Quaternion.identity, _powerUpParent);
            }
        }
    }
}
