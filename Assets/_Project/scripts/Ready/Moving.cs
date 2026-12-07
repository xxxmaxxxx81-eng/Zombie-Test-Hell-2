using UnityEngine;

public class Moving : MonoBehaviour
{
    [Space(10)]
    [Header("Tочка куда ехать")]
    [SerializeField] protected GameObject _pointMove;
    [Header("Максимальная скорость")]
    [SerializeField] protected float _speedMax;

    [Space(10)]
    protected float _currentSpeed;

    protected Transform _linkTransform;
    private Transform _linkPointMove;


    protected virtual void OnEnable()
    {
        _linkTransform = GetComponent<Transform>();
        _currentSpeed = _speedMax;
        _linkPointMove = _pointMove.GetComponent<Transform>();
    }

    private void Update()
    {
        Move();
    }

    private void Move()
    {
        if (gameObject.activeSelf)
        {
            _linkTransform.position = Vector2.MoveTowards(_linkTransform.position, _linkPointMove.position, _currentSpeed * Time.deltaTime);
        }
    }
}


//MovingBody