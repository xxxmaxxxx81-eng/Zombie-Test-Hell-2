using UnityEngine;

public class GoalPriority : MonoBehaviour
{
    [Header("Приоритет цели при старте")]
    [SerializeField] private float _levelAggressionStart = 100;
    private float _levelAggression;
    private int _point;

    private void OnEnable()
    {
        _levelAggression = _levelAggressionStart;
        _point = 0;
    }

    private void OnDisable()
    {
        _levelAggression = 0;
    }

    public float ImportanceEnemy()
    {
        return _levelAggression;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //if (collision.gameObject.GetComponent<TurnPoint>() != null)
        //{
        //    if (_point < collision.gameObject.GetComponent<TurnPoint>().PointRoad())
        //    {
        //        _point = collision.gameObject.GetComponent<TurnPoint>().PointRoad();
        //        _levelAggression = _levelAggression + 100;
        //    }

        //}

        //if (collision.gameObject.GetComponent<PointsStart>() != null)
        //{
        //    _levelAggression = _levelAggressionStart;
        //}
    }
}
