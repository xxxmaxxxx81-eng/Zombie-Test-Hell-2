using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class MovingBody : Moving
{
    [Header("Tочка куда ехать")]
    [SerializeField] private List<GameObject> _legs = new List<GameObject>();
    [Header("Время замедления")]
    [SerializeField] private float _time;
    private WaitForSeconds _wsTime; //

    private float _percentSpeedReduction;
    //private WaitForSeconds _ws = new WaitForSeconds(0.1f);
    private Coroutine _ordinarySpeed;


    protected override void OnEnable()
    {
        base.OnEnable();
        _percentSpeedReduction = 0.00f;
        _wsTime = new WaitForSeconds(_time);
        foreach (GameObject leg in _legs)
        {
            leg.GetComponent<MovePointsTwo>().SetSpeed(_currentSpeed);
        }

    }

    //public void SetTimeSpeed(float time, float speed)
    //{
    //    //_ws(time);
    //    if (time >= 0)
    //    {
    //        SetSpeed();
    //        _ws = new WaitForSeconds(time);
    //        _corTimeSpeed = StartCoroutine(CorTimeSpeed());

    //    }
    //}

    public void SetSpeed(float percentSpeedReduction)
    {
        Debug.Log("percentSpeedReduction " + percentSpeedReduction);
        Debug.Log("_percentSpeedReduction " + _percentSpeedReduction);
        if (_percentSpeedReduction < percentSpeedReduction)        
        {
            _currentSpeed = _speedMax / 100 * (100 - percentSpeedReduction);
            foreach (GameObject leg in _legs) 
            {
                leg.GetComponent<MovePointsTwo>().SetSpeed(_currentSpeed);
            }

            _ordinarySpeed = StartCoroutine(OrdinarySpeed());
        }
        
    }



    IEnumerator OrdinarySpeed()
    {
        yield return _wsTime;
        _currentSpeed = _speedMax;
        foreach (GameObject leg in _legs)
        {
            leg.GetComponent<MovePointsTwo>().SetSpeed(_currentSpeed);
        }
        yield break;
        
    }

}
