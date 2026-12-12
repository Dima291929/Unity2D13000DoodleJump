using UnityEngine;

public class DisappearPlatform : Platform
{
    protected override void OnCollisionEnter2D(Collision2D col)
    {
        base.OnCollisionEnter2D(col);
        Destroy(gameObject);
    }
}
