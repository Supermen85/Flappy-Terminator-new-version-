using UnityEngine;

public class Test : MonoBehaviour
{
    [SerializeField] private Bullet _prefab;

    private void Start()
    {
        Bullet bullet  = Instantiate(_prefab, transform.position, Quaternion.identity);

        bullet.transform.position = Vector2.right - (Vector2)transform.position;

    }
}
