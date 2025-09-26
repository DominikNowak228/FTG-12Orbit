using UnityEngine;

public class Player : MonoBehaviour
{
    [field: SerializeField] public Color Color { get; private set; }
    private Movable _movable;
    private GameObject _hookedArea;
    private TrailRenderer _trail;
    private SpriteRenderer _renderer;
    private DistanceJoint2D _join;

    private void Awake()
    {
        _movable = GetComponent<Movable>();
        _trail = GetComponent<TrailRenderer>();
        _renderer = GetComponent<SpriteRenderer>();
        _join = GetComponent<DistanceJoint2D>();
    }

    private void Start()
    {
        _renderer.color = Color;
        _trail.startColor = _trail.endColor = Color;
        _movable.SetVelocity(GenerateInitialVeleocity());

    }
    private void Update()
    {
        HandleOrbiting();
    }

    private void HandleOrbiting()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (_hookedArea != null && !_join.enabled)
            {
                _join.connectedAnchor = _hookedArea.transform.position;
                _join.enabled = true;
            }else if (_join.enabled)
            {
                _join.enabled = false;
                _movable.ResetVelocity();
            }
        }
    }

    private Vector2 GenerateInitialVeleocity()
    {
        return UnityEngine.Random.insideUnitCircle;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Area"))
        {
            _hookedArea = collision.gameObject;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Area"))
        {
            _hookedArea = null;
        }
    }
}
