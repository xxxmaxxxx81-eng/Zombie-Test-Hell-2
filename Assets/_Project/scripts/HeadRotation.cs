
using System.Collections.Generic;
using UnityEngine;


public class Enemy : MonoBehaviour
{
    private Vector3 _deltaPosition;
    public GameObject _selectedEnemy;
    private Quaternion _angle;
    private RaycastHit2D _hitInfo;
    [Header("Точка Луча")]
    [SerializeField] protected List<Transform> _pointRay;
    [Header("Player 1 Enemy -1 это для рейкаста")]
    [SerializeField] protected int _gunpointUpDown = 1;
    private float _rangeAttack = 7f;
    [Header("LayerMask противника")]
    [SerializeField] protected LayerMask _layerMask;
    private float _angleZ;
    [Header("Cдвиг поворота Player 270 Enemy 90")]
    [SerializeField] private float _angleOffset = 270;
    [Header("Cкорость поворота ")]
    [SerializeField] private float _rotationSpeed = 1.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        TurningObject();
    }
    private void TurningObject()  //Целься во врага
    {
        //if (_enemyIsAlive)
        //{
        //_hitInfo = Physics2D.Raycast(_shootPoint[0].position, (_gunpointUpDown * _shootPoint[0].up), _rangeAttack, _layerMask);
        _hitInfo = Physics2D.Raycast(_pointRay[0].position, (_gunpointUpDown * _pointRay[0].up), _rangeAttack);
        Debug.DrawRay(_pointRay[0].position, (_gunpointUpDown * _pointRay[0].up * 7), Color.red);
        SetAngle(_selectedEnemy.transform.position);
        // _enemyIsAlive = _selectedEnemy.activeSelf;
        /*if (_trueShoot && _hitInfo)
        {
            Shoot();
            _trueShoot = false;
        }
        else
        {
            Recharge();  //Перезаряжать
        }
    }
    else
    {
        SearchTarget();
        Recharge(); //Перезаряжать
    */

    }
    protected void SetAngle(Vector3 target)
    {
        _deltaPosition = target - transform.position;
        _angleZ = Mathf.Atan2(_deltaPosition.y, _deltaPosition.x) * Mathf.Rad2Deg;
        _angle = Quaternion.Euler(0f, 0f, _angleZ + _angleOffset);
        transform.rotation = Quaternion.Lerp(transform.rotation, _angle, Time.deltaTime * _rotationSpeed);
    }
}






