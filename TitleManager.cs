using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleManager : MonoBehaviour
{
    [SerializeField] private AudioClip TitleBGM;
    public void GameStart()
    {
        SceneManager.LoadScene("GameScene");

        SoundManager.Instance.StopBGM();

    }

    private void Start()
    {
        SoundManager.Instance.PlayBGM(TitleBGM);
    }
}
