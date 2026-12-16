using System.Collections;
using TMPro;
using UnityEngine;

public class ShowScores : MonoBehaviour
{
    public TextMeshProUGUI stagesClearedText;
    public TextMeshProUGUI totalScoreText;
    public TextMeshProUGUI highScoreText;

    public void ShowFinalScores(int stagesCleared, int totalScore, bool isHighScore)
    {
        StartCoroutine(ShowScoresRoutine(stagesCleared, totalScore, isHighScore));
    }

    public void ResetPanel()
    {
        stagesClearedText.gameObject.SetActive(false);
        totalScoreText.gameObject.SetActive(false);
        highScoreText.gameObject.SetActive(false);
    }
    private IEnumerator ShowScoresRoutine(int stagesCleared, int totalScore, bool isHighScore)
    {
        yield return new WaitForSeconds(1f);

        stagesClearedText.text = "Stages Completed: " + stagesCleared;
        stagesClearedText.gameObject.SetActive(true);
        yield return new WaitForSeconds(0.7f);

        totalScoreText.text = "Total Score: " + totalScore;
        totalScoreText.gameObject.SetActive(true);
        yield return new WaitForSeconds(0.7f);

        if (isHighScore)
        {
            highScoreText.gameObject.SetActive(true);
        }
    }
}
