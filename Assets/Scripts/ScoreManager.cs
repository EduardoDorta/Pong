using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [SerializeField]
    TextMeshProUGUI scoreText;
    int playerOneGoals;
    int playerTwoGoals;
    void Start()
    {
        UpdateScoreLabel();
    }

    void UpdateScoreLabel()
    {
        scoreText.text = playerOneGoals + " : " + playerTwoGoals;
    }
    public void PlayerOneScore() 
    {
        playerOneGoals++;
        UpdateScoreLabel();  
    }
    public void PlayerTwoScore()
    {
        playerTwoGoals++;
        UpdateScoreLabel();
    }
}
