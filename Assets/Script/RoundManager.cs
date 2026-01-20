using UnityEngine;

using TMPro;
namespace Script
{
    public class RoundManager : MonoBehaviour
    {
        public TMP_Text highScoreText;
        public float roundTime = 30f;
        public TMP_Text timerText;
        public TMP_Text scoreText;
        public CircusShooter shooter;

        private void Update()
        {
            roundTime -= Time.deltaTime;
            timerText.text = $"Time: {Mathf.Ceil(roundTime)}";
            scoreText.text = $"Score: {shooter.score}";

            if (roundTime <= 0)
            {
                EndRound();
            }
        }

        private void EndRound()
        {
            Time.timeScale = 0f;
            highScoreText.text = $"High Score: {PlayerPrefs.GetInt("HighScore")}";
        }
    }
}