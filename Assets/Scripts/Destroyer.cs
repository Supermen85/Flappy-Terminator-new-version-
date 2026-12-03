using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]

public class Destroyer : MonoBehaviour
{
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Bullet bullet))
            bullet.Deactivate();

        if (collision.TryGetComponent(out RammingEnemy enemy))
            enemy.Die();
    }
}
