using UnityEngine;

namespace CoinCatcher
{
    /// <summary>
    /// Controls a falling coin, awarding score when caught or removing a life if missed.
    /// </summary>
    [RequireComponent(typeof(CircleCollider2D))]
    public class Coin : MonoBehaviour
    {
        [SerializeField] private float fallSpeed = 4.2f;
        [SerializeField] private float missY = -6f;

        private bool collected;

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
            {
                return;
            }

            transform.Translate(Vector3.down * (fallSpeed * Time.deltaTime), Space.World);

            if (transform.position.y < missY)
            {
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.LoseLife();
                }

                Destroy(gameObject);
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (collected)
            {
                return;
            }

            if (other.GetComponent<CatcherController>() == null)
            {
                return;
            }

            collected = true;

            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddScore(1);
            }

            Destroy(gameObject);
        }
    }
}
