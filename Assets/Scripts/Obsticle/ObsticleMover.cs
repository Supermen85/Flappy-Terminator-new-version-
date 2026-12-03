using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(ObsticleDetector))]

public class ObsticleMover : MonoBehaviour
{
    [SerializeField] List<Obstacle> obsticles;
 
    private ObsticleDetector _obstacleDetector;
    private float _obsticleWidth = 2.56f;

    private void Awake()
    {
        _obstacleDetector = GetComponent<ObsticleDetector>();
    }

    private void OnEnable()
    {
        _obstacleDetector.Detected += Move;
    }

    private void OnDisable()
    {
        _obstacleDetector.Detected -= Move;
    }

    private void Move()
    {
        foreach (Obstacle obstacle in obsticles)
        {
            Vector2 newPosition = new Vector2(obstacle.transform.position.x + _obsticleWidth, obstacle.transform.position.y);
            obstacle.transform.position = newPosition; 
        }
    }
}
