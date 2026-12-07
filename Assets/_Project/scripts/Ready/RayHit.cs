using System.Collections.Generic;
using UnityEngine;

public class RayHit : MonoBehaviour
{
    //Скипт работает - Если мы стреляем скрипт включен. При перезарядке выключаем объект со скриптом.
    [Header("Точка Луча")]
    [SerializeField] private List<Transform> _pointRay;
    [Header("LayerMask противника")]
    [SerializeField] private LayerMask _layerMask;
    private float _rangeAttack = 50f;
    private RaycastHit2D _hitInfo;
    private bool _hit;

    //public void SetRangeAttack(float rangeAttack)
    //{
    //    _rangeAttack = rangeAttack;
    //}

    public bool HitInfo()
    {
        _hitInfo = Physics2D.Raycast(_pointRay[0].position, (_pointRay[0].up), _rangeAttack, _layerMask);
#if UNITY_EDITOR     
        Debug.DrawRay(_pointRay[0].position, _pointRay[0].up * _rangeAttack, Color.red);
#endif
        _hit = _hitInfo.collider != null;
        if (_hit)
        {
            return true;
        }
            
        return false;
    }
}
