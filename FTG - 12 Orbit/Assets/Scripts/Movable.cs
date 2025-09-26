using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Movable : MonoBehaviour
{
    public Rigidbody2D Rigidbody { get; private set; }
    [SerializeField] private float _speed;
    private Vector2 _velocity;

    private void Awake()
    {
        Rigidbody = GetComponent<Rigidbody2D>();
    }

    public void SetVelocity(Vector2 velocity)
    {
        _velocity = velocity.normalized;
        Rigidbody.velocity = _velocity * _speed;
    }

    public void ResetVelocity()
    {
        SetVelocity(Rigidbody.velocity);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Vector2 normal = collision.GetContact(0).normal;
        _velocity = Vector2.Reflect(_velocity, normal);
        SetVelocity(_velocity);
    }
}
