using UnityEngine;
using System.Collections;
using UnityEngine.VFX;

public class HurtEffectBehavior : MonoBehaviour
{
    [SerializeField] float _lifespan = 1.0f;
    VisualEffect _vfx;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _vfx = gameObject.GetComponent<VisualEffect>();
        _vfx.Play();
        StartCoroutine(Lifespan());
    }

    private IEnumerator Lifespan()
    {
        float life = _lifespan;
        while (life > 0)
        {
            life -= Time.deltaTime;
            yield return null;
        }
        Destroy(gameObject);
    }
}
