using UnityEngine;
using System.Collections;

public class PowerupBehavior : MonoBehaviour
{
    [SerializeField] float _lifespan = 20.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(life());
    }

    IEnumerator life()
    {
        float lifespan = _lifespan;
        while (lifespan > 0)
        {
            lifespan -= Time.deltaTime;
            yield return null;
        }
        Destroy(gameObject);
    }

    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            SceneController.Instance.startPowerUp();
            Destroy(gameObject);
        }
    }
}
