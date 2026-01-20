using UnityEngine;

namespace Script
{
    public class CircusShooter : MonoBehaviour
    {
        public Camera gameCamera;
        public float maxDistance = 100f;
        public int score;
        public static int HighScore;

        private void Start()
        {
            HighScore = PlayerPrefs.GetInt("HighScore", 0);
        }

        private void Update()
        {
            if (Input.GetMouseButtonDown(0))
            {
                Shoot();
            }
        }

        private void Shoot()
        {
            Ray ray = gameCamera.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, maxDistance))
            {
                if (hit.collider.CompareTag("Target"))
                {
                    float distance = Vector3.Distance(transform.position, hit.point);
                    int points = Mathf.RoundToInt(distance);
                    score += points;

                    Destroy(hit.collider.gameObject);
                }
            }
        }

        private void OnDestroy()
        {
            if (score > HighScore)
            {
                PlayerPrefs.SetInt("HighScore", score);
            }
        }
    }
}