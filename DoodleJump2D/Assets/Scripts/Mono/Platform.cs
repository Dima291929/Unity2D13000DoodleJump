using UnityEngine;

public class Platform : MonoBehaviour
{
    [Header("Variables:")]
    [Range(5f,20f)]
    [SerializeField]
    private float jumpForse = 10f;

    private void OnCollisionEnter2D(Collision2D col)
    {
        if (col.relativeVelocity.y < 0.0f)
        {
            if (col.gameObject.TryGetComponent(out Rigidbody2D rb))
            {
                rb.linearVelocityY = jumpForse;
            }
        }
    }

    private void OnBecameInvisible()
    {
        if (Camera.main == null) return;
        if (transform.position.y < Camera.main.transform.position.y - 5)
        {
            Destroy(gameObject);
        }
    }
}
