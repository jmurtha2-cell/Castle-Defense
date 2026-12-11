using UnityEngine;
using TMPro;

public class CastleBehavior : MonoBehaviour
{
    public static CastleBehavior Instance;
    private float _castleHealth = 1000f;
    [SerializeField] private TMP_Text _CastleHealthText;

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
        _CastleHealthText.SetText(_castleHealth + "");
    }
    
    public void takeDamage(float damage)
    {
        _castleHealth -= damage;
        _CastleHealthText.SetText(_castleHealth + "");
        if (_castleHealth <= 0)
        {
            _CastleHealthText.SetText("0");
            SceneController.Instance.gameEnd();
        }
    }
}
