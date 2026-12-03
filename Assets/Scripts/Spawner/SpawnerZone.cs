using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]

public class SpawnerZone : MonoBehaviour
{
    private BoxCollider2D _spawnZone;

    private void Awake()
    {
        _spawnZone = GetComponent<BoxCollider2D>();
    }

    public Vector2 GetRandomPosition()
    {
        return new Vector2(
            Random.Range(_spawnZone.bounds.min.x, _spawnZone.bounds.max.x),
            Random.Range(_spawnZone.bounds.min.y, _spawnZone.bounds.max.y)
        );
    }
}
