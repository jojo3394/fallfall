using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Scene Settings")]
    public string titleSceneName = "TitleScene";

    public TextMeshProUGUI timerText;
    public float timeLimit = 60f;

    // リザルト画面
    public GameObject resultPanel;

    public TextMeshProUGUI clearText;
    public TextMeshProUGUI FinalScoreText;
    public TextMeshProUGUI TotalScoreText;
    public TextMeshProUGUI SimilarText;
    public TextMeshProUGUI RankScoreText;

    [Header("Bonus Settings")]
    [SerializeField] private float bonusMultiplier1 = 2.0f;
    [SerializeField] private float bonusMultiplier2 = 1.6f;
    [SerializeField] private float bonusMultiplier3 = 1.3f;
    [SerializeField] private float bonusMultiplier4 = 1.0f;

    [Header("Rank Settings")]
    [SerializeField] private int rankS = 1800;
    [SerializeField] private int rankA = 1400;
    [SerializeField] private int rankB = 1000;

    [SerializeField] ScoreManager scoreManager;
    [SerializeField] PlayerHealthManager PlayerHealthManager;

    private bool isCleared = false;
    private int FinalScore;
    private int TotalScore = 0;
    private int Difference;

    private float BonusMultiplier =1f;
    private float currentTime;
    private bool isAlarmPlayed = false;

    [SerializeField] private AudioClip GameBGM;
    [SerializeField] private AudioClip GameArart;
    [SerializeField] private AudioClip GameClearSE;

    void Start()
    {

        Time.timeScale = 1f;
        currentTime = timeLimit;


        resultPanel.SetActive(false);

        UpdateTimer();

        SoundManager.Instance.PlayBGM(GameBGM);
    }

    void Update()
    {
        if (isCleared) return;

        // カウントダウン
        currentTime -= Time.deltaTime;

        if(currentTime <= 0)
        {
            currentTime = 0;
            GameClear();
        }



        UpdateTimer();
        
    }

    // タイマー表示
    void UpdateTimer()
    {
        timerText.text = "TIME : " + Mathf.CeilToInt(currentTime);

        if(currentTime <= 10f)
        {
            timerText.color = Color.red;
            if (!isAlarmPlayed)
            {
                SoundManager.Instance.PlaySE(GameArart,5f);
                isAlarmPlayed = true;
            }
        }

        else
        {
            timerText.color = Color.white;
        }
    }



    public void GameClear()
    {
        if (isCleared) return;
        isCleared = true;

        TotalScore += scoreManager.PlayerLeftScore + scoreManager.PlayerRightScore;

        // スコア差
        Difference = Mathf.Abs(scoreManager.PlayerLeftScore - scoreManager.PlayerRightScore);

        // ボーナス倍率
        if (Difference <= 5)
        {
            BonusMultiplier = bonusMultiplier1;
        }
        else if (Difference <= 10)
        {
            BonusMultiplier = bonusMultiplier2;
        }
        else if (Difference <= 20)
        {
            BonusMultiplier = bonusMultiplier3;
        }
        else
        {
            BonusMultiplier = bonusMultiplier4;
        }


        if(PlayerHealthManager._playerHitpoint <= 0)
        {
            // 最終スコア
            FinalScore = 0;
            clearText.text = "GAMEOVER!!";
        }
        else
        {
            // 最終スコア
            FinalScore = Mathf.RoundToInt(
                TotalScore * BonusMultiplier
            );

            clearText.text = "FINISH!!";
        }


        // ランク判定
        string rank;

        if (FinalScore >= rankS)
        {
            rank = "S";
        }
        else if (FinalScore >= rankA)
        {
            rank = "A";
        }
        else if (FinalScore >= rankB)
        {
            rank = "B";
        }
        else
        {
            rank = "C";
        }

        SoundManager.Instance.StopBGM();

        // 結果表示
        resultPanel.SetActive(true);

        

        // SE再生
        SoundManager.Instance.PlaySE(GameClearSE, 5f);

        // 合計スコア表示
        TotalScoreText.text = "TOTAL : " + TotalScore.ToString();
        // スコア差によるボーナス
        SimilarText.text =
            "x Similar Bonus : " + BonusMultiplier.ToString("F1");

        // 最終スコア表示
        FinalScoreText.text = "FINAL : " + FinalScore.ToString();

        // ランク
        RankScoreText.text =rank;


        // ゲーム一時停止
        Time.timeScale = 0f;

    }

    // リトライ
    public void Retry()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

    }

    // タイトル
    public void Title()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(titleSceneName);
    }
}
