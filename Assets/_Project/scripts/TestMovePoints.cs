using UnityEngine;

public class TestMovePoints : MonoBehaviour
{
    [Space(10)]
    [Header("точки движения")]
    [SerializeField] private Transform pointA, pointB;

    //[Header("точки движения")]
    //[SerializeField] float _speedMax;
    private float _speed = 0.5f;

    private float t = 0f;

    //private void OnEnable()
    //{
    //    _speed = _speedMax;
    //}

    void Update()
    {
        t += Time.deltaTime * _speed;
        transform.position = Vector2.Lerp(pointA.position, pointB.position, Mathf.PingPong(t, 1f));
    }

    public void SetSpeed(float speed)
    {
        _speed = speed;
    }
}
