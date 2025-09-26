using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private List<Point> _points;

    private void Awake()
    {
        _points = new List<Point>();
    }

    private void Start()
    {
        _points = FindObjectsOfType<Point>().ToList();
    }

    private void OnEnable()
    {
        Point.onPointCollected += GameOver;
    }
    private void OnDisable()
    {
        Point.onPointCollected -= GameOver;
    }

    private void GameOver()
    {
        if (_points.All(x => x.CollectedBy != null))
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
