using TMPro;
using UnityEngine;

namespace Script
{
    public class ScoreUI : MonoBehaviour
    {
        public CircusShooter shooter;
        public TMP_Text scoreText;

        void Update()
        {
            scoreText.text = $"Score: {shooter.score}";
        }
    }
}
