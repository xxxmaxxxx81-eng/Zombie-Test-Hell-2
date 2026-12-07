using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SearchTarget : MonoBehaviour
{
    private float _currentlevelAggression, _levelAggression;
    private List<GameObject> _enemyList = new List<GameObject>();
    private GameObject _selectedEnemy;
    [SerializeField] private List<GameObject> _turningPoint;
    private bool _distant;
    [SerializeField] private GameObject _rayHit;
    [SerializeField] private GameObject _attack;
    //private CircleCollider2D _circleCollider;
    private Coroutine _setSettings, _search;
    private WaitForSeconds _ws = new WaitForSeconds(0.1f);

    private void Start()
    {
        _setSettings = StartCoroutine(SetSettings());
        //_searchStart = StartCoroutine(SearchStart());      
    }


    IEnumerator SetSettings()
    {
        //_circleCollider = GetComponent<CircleCollider2D>();
        //_rayHit.GetComponent<RayHit>().SetRangeAttack(_circleCollider.radius);
        _search = StartCoroutine(Search());
        yield break;
    }
    //IEnumerator SearchStart()
    //{
    //    yield return _wsStart;
    //    if (_selectedEnemy == null)
    //    {
    //        if (_distant)
    //        {
    //            SearchDistant();
    //            if (_selectedEnemy != null)
    //                yield break;
    //        }
    //        else
    //        {
    //            SearchNearby();
    //            if (_selectedEnemy != null)
    //                yield break;
    //        }
    //    }
    //    _searchStart = StartCoroutine(SearchStart());
        
    //}

    IEnumerator Search()
    {
        yield return _ws;
        if (_enemyList.Count > 0)
        {
            if (_distant)
            {
                SearchDistant();
                if (_selectedEnemy != null)
                {
                    CurrentTurningPoint();
                    Shot(true);
                    yield break;
                }
            }
            else
            {
                SearchNearby();
                if (_selectedEnemy != null)
                {
                    CurrentTurningPoint();
                    Shot(true);
                    yield break;
                }
            }
        }
        _search = StartCoroutine(Search());
    }

    private void SearchNearby() // Поиск поблизости
    {
        _currentlevelAggression = 0f;
        for (int i = _enemyList.Count - 1; i >= 0; i--)
        {
            _levelAggression = _enemyList[i].GetComponent<GoalPriority>().ImportanceEnemy();
            if (_levelAggression == 0f)
            {
                _enemyList.RemoveAt(i);
                continue;
            }
            else
            {
                if (_levelAggression > _currentlevelAggression)
                {
                    _currentlevelAggression = _levelAggression;
                    _selectedEnemy = _enemyList[i];
                }
            }
        }   
    }

    private void SearchDistant() // Поиск далеко
    {
        _currentlevelAggression = 0f;
        for (int i = _enemyList.Count - 1; i >= 0; i--)
        {
            _levelAggression = _enemyList[i].GetComponent<GoalPriority>().ImportanceEnemy();
            if (_levelAggression == 0f)
            {
                _enemyList.RemoveAt(i);
                continue;
            }
            else
            {
                if (_levelAggression < _currentlevelAggression)
                {
                    _currentlevelAggression = _levelAggression;
                    _selectedEnemy = _enemyList[i];
                }
            }
        }
    }

    private void CurrentTurningPoint()
    {
        if (_selectedEnemy != null && _selectedEnemy.activeInHierarchy)
        {
            foreach (GameObject turningPoint in _turningPoint)
            {
                turningPoint.GetComponent<Turn>().SetCurrentTurningPoint(_selectedEnemy);
            }
        }
    }

    private void Shot(bool _shot)
    {
        _attack.GetComponent<Attack>().SetShot(_shot);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {     
        if (collision.gameObject.GetComponent<GoalPriority>() != null)
        {
            _enemyList.Add(collision.gameObject);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.GetComponent<GoalPriority>() != null)
        {
            if (_enemyList.Count > 0)
                _enemyList.Remove(collision.gameObject);
            if(_selectedEnemy == collision.gameObject)
            {
                _selectedEnemy = null;
                if (gameObject.activeInHierarchy) // ← защита
                {
                    CurrentTurningPoint();
                    Shot(false);
                    _search = StartCoroutine(Search());
                }
            }               
        }      
    }

    public void GetDistant(bool distant) //UI дальняя ближняя цель
    {
        _distant = distant;
    }

    private void OnDisable()
    {
        StopAllCoroutines();
    }
}
