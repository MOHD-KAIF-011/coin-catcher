using UnityEngine;

namespace CoinCatcher
{
    /// <summary>
    /// Periodically spawns falling coins across the top of the playfield.
    /// </summary>
    public class CoinSpawner : MonoBehaviour
    {
        [SerializeField] private GameObject coinPrefab;
        [SerializeField] private float spawnInterval = 1.0f;
        [SerializeField] private float horizontalMargin = 0.7f;

        private Camera mainCamera;
        private float spawnTimer;

        private void Awake()
        {
            mainCamera = Camera.main;
        }

        private void Update()
        {
            if (coinPrefab == null)
            {
                return;
            }

            if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
            {
                return;
            }

            spawnTimer += Time.deltaTime;
            if (spawnTimer >= spawnInterval)
            {
                spawnTimer = 0f;
                SpawnCoin();
            }
        }

        private void SpawnCoin()
        {
            float halfWidth = 7f;
            float spawnY = 5.8f;

            if (mainCamera != null && mainCamera.orthographic)
            {
                halfWidth = Mathf.Max(1f, mainCamera.orthographicSize * mainCamera.aspect - horizontalMargin);
                spawnY = mainCamera.orthographicSize + 0.8f;
            }

            float randomX = Random.Range(-halfWidth, halfWidth);
            Instantiate(coinPrefab, new Vector3(randomX, spawnY, 0f), Quaternion.identity);
        }
    }
}
