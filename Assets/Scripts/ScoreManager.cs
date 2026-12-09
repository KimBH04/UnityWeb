using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScoreManager : MonoBehaviour
{
    public int score;
    public GameObject resultPanel;
    public TMP_Text scoreText;
    public TMP_Text bestText;

    public TMP_Text hudText;
    public GameObject newBestText;

    public GameObject startPanel;

    bool ended = false;

    private void Start()
    {
       // Start 안에 추가 (Start 가 없으면 만듦)
        DummyAnalytics.Log("game_start");
 
        // GameOver 안, 맨 위에 추가
        if (!ended)
        {
            ended = true;
            DummyAnalytics.Log("game_over", "score", score);
        }

        Time.timeScale = 0f;
        startPanel.SetActive(true);
    }

    public void StartGame()
    {
        startPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void AddScore(int amount)
    {
        score = Mathf.Max(0, score + amount);
        hudText.text = score.ToString();
    }

    public void GameOver()
    {   
        string key = "Best_" + SceneManager.GetActiveScene().name;
        int best = PlayerPrefs.GetInt(key, 0);
        if (score > best)
        {
            best = score;
            PlayerPrefs.SetInt(key, best);
            PlayerPrefs.Save();
            newBestText.SetActive(true);
            ScoreSaver.Instance.Save(best);
        }

        scoreText.text = "SCORE: " + score;
        bestText.text = "BEST: " + best;
        resultPanel.SetActive(true);                                       // GameOver 안에 원래 있던 줄
        doubleButton.SetActive(DummyAds.Instance.IsRewardedReady());       // 그 아래에 추가. 광고가 준비됐을 때만 버튼 표시
        // GameOver 안, doubleButton.SetActive(...) 줄 아래에 추가
        coinDoubleButton.SetActive(DummyIAP.Coins >= 30);                    // 코인이 충분할 때만 버튼 표시

        Time.timeScale = 0f;
    }

    static int playCount;
    static float lastAdTime = -999f;                     // 마지막 전면 광고를 띄운 시각
    public float adCooldown = 30f;                       // 전면 광고 사이의 최소 간격 (초)

    public void Restart()                                // 실습 2 의 Restart 를 이렇게 교체
    {
        playCount++;
        bool enoughPlays = playCount >= 2;                                       // 첫 판 뒤에는 띄우지 않음
        bool enoughTime = Time.realtimeSinceStartup - lastAdTime > adCooldown;   // 마지막 광고 뒤 일정 시간
        bool noAds = DummyIAP.IsOwned("no_ads");                                 // ScoreManager.cs 의 Restart 안, if 위에 추가
        if (!noAds && enoughPlays && enoughTime && DummyAds.Instance.IsInterstitialReady())
        {
            lastAdTime = Time.realtimeSinceStartup;
            AdStats.Instance.Count("interstitial");          // Restart 의 ShowInterstitial 바로 위에 추가
            // ScoreManager.cs 의 Restart 안, DummyAds.Instance.ShowInterstitial(Reload); 바로 위에 추가
            DummyAnalytics.Log("ad_show", "kind", "interstitial");

            DummyAds.Instance.ShowInterstitial(Reload);
        }
        else Reload();
    }


    void Reload()                                        // 기존 Restart 의 내용을 여기로
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public GameObject doubleButton;                      // 결과 화면의 '광고 보고 점수 2배' 버튼
 
    public void WatchAdForDouble()                       // 버튼의 On Click
    {
        // WatchAdForDouble 안, 맨 위에 추가
        DummyAnalytics.Log("ad_show", "kind", "rewarded");
        DummyAds.Instance.ShowRewarded(OnRewardClosed);
    }
 
    void OnRewardClosed(bool earned)                     // 광고가 닫히면 DummyAds 가 부름
    {
        // OnRewardClosed 안, 맨 위에 추가
        if (earned) DummyAnalytics.Log("ad_reward", "reward", "double_score");

        if (!earned) return;                             // 중간에 닫았으면 보상 없음
        AdStats.Instance.Count("rewarded");                  // OnRewardClosed 의 score *= 2; 바로 위에 추가
        score *= 2;
        GameOver();                                      // 최고 점수 비교, 표시, 서버 저장을 다시
        doubleButton.SetActive(false);                   // 한 판에 한 번만
        // OnRewardClosed 의 doubleButton.SetActive(false); 뒤에 추가
        coinDoubleButton.SetActive(false);

    }

    public GameObject coinDoubleButton;                  // ScoreManager.cs. 결과 화면의 '코인 30개로 점수 2배' 버튼
 
    public void SpendCoinsForDouble() { DummyIAP.Spend(30, OnSpent); }       // 버튼의 On Click
 
    void OnSpent(bool ok)                                // 서버에서 코인을 깎은 뒤 불림
    {
        if (!ok) return;                                 // 코인이 모자라거나 저장에 실패하면 아무 일 없음
        // ScoreManager.cs 의 OnSpent 안, if (!ok) return; 아래에 추가
        DummyAnalytics.Log("coin_spend", "amount", 30, "where", "double_score");

        score *= 2;
        GameOver();
        doubleButton.SetActive(false); coinDoubleButton.SetActive(false);    // 2배는 한 판에 한 번
    }
}
