using UnityEngine;

namespace CoinCatcher
{
    /// <summary>
    /// Moves the player's catcher horizontally within the camera view using keyboard or pointer input.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class CatcherController : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 10f;

        private Camera mainCamera;
        private float halfWidth = 0.8f;

        private void Awake()
        {
            mainCamera = Camera.main;

            SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer != null && spriteRenderer.sprite != null)
            {
                halfWidth = spriteRenderer.bounds.extents.x;
            }
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
            {
                return;
            }

            Vector3 position = transform.position;
            float horizontalInput = Input.GetAxisRaw("Horizontal");

            if (Mathf.Abs(horizontalInput) > 0.01f)
            {
                position.x += horizontalInput * moveSpeed * Time.deltaTime;
            }
            else if (Input.GetMouseButton(0) && mainCamera != null)
            {
                Vector3 mouseWorld = mainCamera.ScreenToWorldPoint(Input.mousePosition);
                position.x = Mathf.MoveTowards(position.x, mouseWorld.x, moveSpeed * 1.5f * Time.deltaTime);
            }

            position.x = ClampToScreen(position.x);
            transform.position = position;
        }

        private float ClampToScreen(float x)
        {
            if (mainCamera == null || !mainCamera.orthographic)
            {
                return Mathf.Clamp(x, -7.5f, 7.5f);
            }

            float screenHalfWidth = mainCamera.orthographicSize * mainCamera.aspect;
            float limit = Mathf.Max(0.5f, screenHalfWidth - halfWidth);
            return Mathf.Clamp(x, -limit, limit);
        }
    }
}
