using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadPlayScene : MonoBehaviour
{
    //[SerializeField] private GameAudioManager _GameAudioManager;

    public void StartGame()
    {
        SceneManager.LoadScene("Play");
        //_GameAudioManager.PlayStartSound();
    }
}
