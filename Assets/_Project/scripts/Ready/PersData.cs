using UnityEngine;

public class PersData : MonoBehaviour
{
    [SerializeField] private GameObject _attack;
    private float _bulletsStoreMax, _bulletsStore, _bulletsQueue, _bulletsQueueMax;
    private float _timeShots, _timeQueues, _timeRecharge, _timeSpeed, _timePower;
    private float _dmg_near, _dmg_middle, _dmg_far, _damageMin, _damageMax, _criticalChance, _criticalPower;
    
 
        
    private void Start()
    {
        //_rayHit.GetComponent<RayHit>().HitInfo();
        SetBullet();
        SetTime();
        SetDmg();
    }

    private void SetBullet() 
    {
        _bulletsStoreMax = 40;
        _bulletsStore = 40;
        _bulletsQueue = 10;
        _bulletsQueueMax = 10;
        _attack.GetComponent<Attack>().SetBullet(_bulletsStoreMax, _bulletsStore, _bulletsQueue, _bulletsQueueMax);
    }

    private void SetTime()
    {
        _timeShots = 0.4f;
        _timeQueues = 2.0f;
        _timeRecharge = 5.0f;

        _timeSpeed = 30.0f;
        _timePower = 30.0f;
        _attack.GetComponent<Attack>().SetTime(_timeShots, _timeQueues, _timeRecharge, _timeSpeed, _timePower);
    }

    private void SetDmg()
    {
        _dmg_near = 50.0f;
        _dmg_middle = 50.0f;
        _dmg_far = 50.0f;

        _damageMin = 50.0f;
        _damageMax = 70.0f;
        _criticalChance = 50.0f;
        _criticalPower = 70.0f;
        _attack.GetComponent<Attack>().SetDmg(_dmg_near, _dmg_middle, _dmg_far, _damageMin, _damageMax, _criticalChance, _criticalPower);
    }

    public float GetDamageMin()
    {
        return _damageMin;
    }

    public float GetDamageMax()
    {
        return _damageMax;
    }
}
