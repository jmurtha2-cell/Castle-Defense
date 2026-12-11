using UnityEngine;
using System.Collections.Generic;

public class Inventory : MonoBehaviour
{
    [SerializeField] public static Inventory Instance;
    [SerializeField] private GameObject _turret;
    [SerializeField] private Transform _turretParent;
    [SerializeField] private int _startingTurretCount;
    public List<GameObject> _turrets = new List<GameObject>();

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
        for (int i = 0; i < _startingTurretCount; i++)
        {
            GameObject turretClone = Instantiate(_turret, _turretParent);
            _turrets.Add(turretClone);
        }
        SceneController.Instance.updateTurretNumberTMP(_turrets.Count);
    }

    public void getNewTurret()
    {
        GameObject turretClone = Instantiate(_turret, _turretParent);
        _turrets.Add(turretClone);
        SceneController.Instance.updateTurretNumberTMP(_turrets.Count);
    }

    public void placeTurret(Vector3 location)
    {
        if (_turrets.Count > 0){
            GameObject turret = _turrets[_turrets.Count - 1];
            _turrets.RemoveAt(_turrets.Count - 1);
            Instantiate(turret, location, Quaternion.identity);
        }
        SceneController.Instance.updateTurretNumberTMP(_turrets.Count);
    }
}
