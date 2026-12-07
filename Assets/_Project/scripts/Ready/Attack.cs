
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Attack : MonoBehaviour
{
    [Space(10)]
    [Header("Имя пули тем чем стреляет башня")]
    [SerializeField] protected string _projectileTag;
    [Header("Имя эффекта выстрела")]
    [SerializeField] protected string _effectShot;
    [SerializeField] GameObject _rayHit;
    private WaitForSeconds _ws = new WaitForSeconds(0.1f);
    //private WaitForSeconds _timeCurrent = new WaitForSeconds(0.0f);
    protected ObjectPooler _objectPooler;

    private WaitForSeconds _wsShotsCurrent;
    private WaitForSeconds _wsQueuesCurrent;
    private WaitForSeconds _wsShots;
    private WaitForSeconds _wsQueues;
    private WaitForSeconds _wsShotsX2;
    private WaitForSeconds _wsQueuesX2;
    private WaitForSeconds _wsRecharge;
    private WaitForSeconds _wsCurrent;
    private WaitForSeconds _wsSpeed;
    private WaitForSeconds _wsPower;
    private WaitForSeconds _wsDeSpeed;
    private WaitForSeconds _wsDePower;


    [Header("Точка стрельбы")]
    [SerializeField] protected List<Transform> _shootPoint;
    private Coroutine _setSettings, _recharge, _shot, _buffPower, _buffSpeed, _deBuffPower, _deBuffSpeed;
    [Header("Картинка с баром патронов")]
    [SerializeField] private Image _barBullets;
    [Header("LayerMask противника")]
    [SerializeField] private LayerMask _layerMask;

    private float _bulletsStore, _bulletsStoreMax, _bulletsQueue, _bulletsQueueMax, _elapsed;
    private float _timeShots, _timeQueues, _timeRecharge, _timeCurrent;
    private float _damage, _damageMin, _damageMax, _criticalChance, _criticalPower, _dmg_near, _dmg_middle, _dmg_far;
    private float _timeSpeed, _timePower;
    private bool _hitInfo, _near, _middle, _far;
    [SerializeField] private GameObject _persData;

    private void Start()
    {
        _objectPooler = ObjectPooler.Instance;
        //_bulletsStoreMax = 40;
        //_bulletsStore = 40;
        //_bulletsQueue = 10;
        //_bulletsQueueMax = 10;

        //_timeShots = 0.1f;
        //_timeQueues = 2.0f;
        //_timeRecharge = 5.0f;
     
        //_timeSpeed = 30.0f;
        //_timePower = 30.0f;
 
        //_dmg_near = 50.0f;
        //_dmg_middle = 50.0f;
        //_dmg_far = 50.0f;

        //_damageMin = 50.0f;
        //_damageMax = 70.0f;
        //_criticalChance = 50.0f;
        //_criticalPower = 70.0f;

    }

    public void SetBullet(float bulletsStoreMax, float bulletsStore, float bulletsQueue, float bulletsQueueMax)
    {
        _bulletsStoreMax = 40;
        _bulletsStore = 40;
        _bulletsQueue = 10;
        _bulletsQueueMax = 10;
    }

    public void SetTime(float timeShots, float timeQueues, float timeRecharge, float timeSpeed, float timePower)
    {
        _timeShots = 0.4f;
        _timeQueues = 2.0f;
        _timeRecharge = 5.0f;

        _timeSpeed = 30.0f;
        _timePower = 30.0f;
        _timeCurrent = 0.0f; 

        _wsShots = new WaitForSeconds(_timeShots);
        _wsQueues = new WaitForSeconds(_timeQueues);
        _wsShotsX2 = new WaitForSeconds(_timeShots / 2);   
        _wsQueuesX2 = new WaitForSeconds(_timeQueues/ 2); 
        _wsRecharge = new WaitForSeconds(_timeRecharge);
        _wsSpeed = new WaitForSeconds(_timeSpeed);
        _wsPower = new WaitForSeconds(_timePower);
        _wsDeSpeed = new WaitForSeconds(10.0f);
        _wsDePower = new WaitForSeconds(10.0f);
        _wsShotsCurrent = _wsShots;
        _wsQueuesCurrent = _wsQueues;
        _wsCurrent = _wsShots;
    }

    public void SetDmg(float dmg_near, float dmg_middle, float dmg_far, float damageMin, float damageMax, float criticalChance, float criticalPower)
    {

        _dmg_near = 50.0f;
        _dmg_middle = 50.0f;
        _dmg_far = 50.0f;

        _damageMin = 50.0f;
        _damageMax = 70.0f;
        _criticalChance = 50.0f;
        _criticalPower = 70.0f;
    }

    protected virtual void SpawnFromPool(int i)
    {
        SetLayerMask();
        _objectPooler.SpawnFromPool(_projectileTag, _shootPoint[i].position, _shootPoint[i].rotation, _layerMask);
        _objectPooler.SpawnFromPool(_effectShot, _shootPoint[i].position, _shootPoint[i].rotation);
        //_objectPooler.SpawnFromPool(_projectileTag, _shootPoint[i].position, _shootPoint[i].rotation,
        //        _damage);
    }

    private void SetLayerMask()
    {
        _near = false; _middle = false; _far = false;
        if (Random.Range(0, 100) < _dmg_near)
            _near = true;
        if (Random.Range(0, 100) < _dmg_middle)
            _middle = true;
        if (Random.Range(0, 100) < _dmg_far)
            _far = true;
        _layerMask = 12;
        if (_near)
            _layerMask = 13;
        if (_middle)
            _layerMask = 14;
        if (_far)
            _layerMask = 15;
        if (_near && _middle)
            _layerMask = 16;
        if (_middle && _far)
            _layerMask = 17;
        if (_near && _far)
            _layerMask = 18;
    }


    public void SetShot(bool setShot)  // _attack.GetComponent<Attack>().SetShot(_shot);
    {
        if (setShot) 
        {
            _shot = StartCoroutine(Shot());
        }
        else
        {
            StopCoroutine(_shot);
        }
    }

    IEnumerator Shot()
    {
        _hitInfo = _rayHit.GetComponent<RayHit>().HitInfo();
        if (_hitInfo)
        {
            SetTheDamage();
            for (int i = 0; _shootPoint.Count > i; i++)
            {
                if (_bulletsStore >= 1)
                {
                    SpawnFromPool(i);
                    _bulletsStore--;
                    _timeCurrent    = _timeShots;
                    _wsCurrent      = _wsShotsCurrent;
                }
                if (_bulletsQueueMax > 0 && _bulletsQueue >= 0)
                {
                    _bulletsQueue--;
                   
                    if (_bulletsQueue <= 0)
                    {
                        
                        _bulletsQueue    = _bulletsQueueMax;
                        _timeCurrent     = _timeQueues;
                        _wsCurrent       = _wsQueuesCurrent;
                    }
                }
                if (_bulletsStore <= 0)
                {
                    _bulletsStore = _bulletsStoreMax;
                    _timeCurrent = _timeRecharge;
                    _wsCurrent = _wsRecharge;
                }             
            }
           
            _recharge = StartCoroutine(RechargeUI(_timeCurrent));
        }

        //Debug.Log("Перезарядка завершена" + _bulletsQueue);
        yield return _wsCurrent;
        _shot = StartCoroutine(Shot());
    }

    IEnumerator RechargeUI(float waitTime)
    {
        _elapsed = 0f;
        _barBullets.fillAmount = 1f; // бар полный в начале

        while (_elapsed < waitTime)
        {
            _elapsed += Time.deltaTime;                     // каждый кадр
            _barBullets.fillAmount = 1f - (_elapsed / waitTime); // уменьшаем
            yield return null;                             // ждём следующий кадр
        }

        _barBullets.fillAmount = 0f;   // гарантированно обнуляем в конце
        _recharge = null;      // корутина завершилась — останавливаем ссылку      
    }

    private void SetTheDamage()
    {
        Debug.Log("расчитать урон + крит + возможно дебафы");
        _damage = Random.Range(_damageMin, _damageMax);
        if (Random.Range(0, 100) < _criticalChance)
        {
            _damage = _damage + ((_damage / 100) * _criticalPower);
        }
    }
    #region buff debuff 

    public void SetBuffPower() 
    {
        _buffPower = StartCoroutine(BuffPower());      
    }

    public void SetBuffSpeed()
    {
        _buffSpeed = StartCoroutine(BuffSpeed());
    }

    public void SetDeBuffPower()
    {
        _deBuffPower = StartCoroutine(DeBuffPower());
    }

    public void SetDeBuffSpeed()
    {
        _deBuffSpeed = StartCoroutine(DeBuffSpeed());
    }

    IEnumerator BuffPower()
    {
        _damageMin = _persData.GetComponent<PersData>().GetDamageMin();
        _damageMax = _persData.GetComponent<PersData>().GetDamageMax();
        _damageMin = _damageMin * 2;
        _damageMax = _damageMax * 2;
        yield return _wsPower;
        _damageMin = _persData.GetComponent<PersData>().GetDamageMin();
        _damageMax = _persData.GetComponent<PersData>().GetDamageMax();
        yield return null;     
    }

    IEnumerator BuffSpeed()
    {
        _wsShotsCurrent = _wsShots;
        _wsQueuesCurrent = _wsQueues;
        _wsShotsCurrent = _wsShotsX2;
        _wsQueuesCurrent = _wsQueuesX2;
        yield return _wsSpeed;
        _wsShotsCurrent = _wsShots;
        _wsQueuesCurrent = _wsQueues;
        yield return null;
    }

    IEnumerator DeBuffPower()
    {
        Debug.Log("!!!!! ТАк Баф Скорость Баф сила атаки  _deBuffPower, _deBuffSpeed; !!! Дебаф скорость Дебаф Сила атаки");
         
        yield return _wsDePower;
        _shot = StartCoroutine(Shot());
    }

    IEnumerator DeBuffSpeed()
    {
        Debug.Log("!!!!! ТАк Баф Скорость Баф сила атаки !!! Дебаф скорость Дебаф Сила атаки");
        yield return _wsDeSpeed;
        _shot = StartCoroutine(Shot());
    }

    #endregion

}
