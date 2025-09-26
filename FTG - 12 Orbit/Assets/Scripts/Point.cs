using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Point : MonoBehaviour
{
    public delegate void OnPointCollected();
    public static event OnPointCollected onPointCollected;

    public Player CollectedBy { get; private set; }
    private SpriteRenderer _renderer;
    private Movable _movable;

    private void Awake()
    {
        _renderer = GetComponent<SpriteRenderer>();
        _movable = GetComponent<Movable>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && !CollectedBy)
        {
            CollectedBy = collision.gameObject.GetComponent<Player>();
            _renderer.color = CollectedBy.Color;
            Vector2 normal = collision.GetContact(0).normal;
            Vector2 velocity = Vector2.Reflect(collision.gameObject.GetComponent<Movable>().Rigidbody.velocity, normal);

            _movable.SetVelocity(-velocity);
            onPointCollected?.Invoke();
        }
    }
}
