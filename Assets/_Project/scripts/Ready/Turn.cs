using System.Collections;
using UnityEngine;


public class Turn : MonoBehaviour
{
    private Vector3 _deltaPosition, _target;
    private Transform _transform;
    private GameObject _currentTurningPoint;                    //currentTurningPoint текущая точка поворота  TestTurn
    private Quaternion _angle;                                  //Угол 
    private float _angleZ;
    private Coroutine _turning;

    [Header("Не помню надо проверить Cдвиг поворота Player 270 Enemy 90")]
    [SerializeField] private float _angleOffset = 270;
    [Header("Cкорость поворота ")]
    [SerializeField] private float _rotationSpeed = 1.0f;

    public void SetCurrentTurningPoint(GameObject currentTurningPoint)
    {
        if(currentTurningPoint != null)
        {
            _currentTurningPoint = currentTurningPoint;
            _transform = _currentTurningPoint.transform;
            if (_turning != null)
                StopCoroutine(_turning);
            _turning = StartCoroutine(Turning());
        }
        else
        {
            StopCoroutine(_turning);
        }
           
    }

    IEnumerator Turning()
    {
        while (_currentTurningPoint.activeInHierarchy)
        {
            _target = _transform.position;
            _deltaPosition = _target - transform.position;
            _angleZ = Mathf.Atan2(_deltaPosition.y, _deltaPosition.x) * Mathf.Rad2Deg;
            _angle = Quaternion.Euler(0f, 0f, _angleZ + _angleOffset);
            transform.rotation = Quaternion.Lerp(transform.rotation, _angle, Time.deltaTime * _rotationSpeed);
            yield return null;
        }
        yield break;
    }
    private void OnDisable()
    {
        // Останавливаем корутину при выключении объекта
        if (_turning != null)
        {
            StopCoroutine(_turning);
                _turning = null;
        }
    }

}
