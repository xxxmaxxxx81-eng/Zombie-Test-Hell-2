using UnityEngine;
using System.Collections;

public class Dmg : MonoBehaviour
{
    private int _damageHP;
    [Space(10)]
    //[Header("Время деактивации объекта")]
    //[SerializeField] private float _waitTime = 3f;
    //[Header("Скрость объекта")]
    //[SerializeField] private float _speed = 4f;

    [Header("Имя эффекта поподания")]
    [SerializeField] private string _impactEffect;
    [SerializeField] private string _effectBeside; //Effect_03

    //protected int _whichDamage;
    private ObjectPooler _objectPooler;
    [Space(10)]
    [Header("Время действия")]
    [SerializeField] private float _waitTimeMin;
    [SerializeField] private float _waitTimeMax;
    private float _waitTimeCurrent;
    private Coroutine _disableCoroutine;

    private void Start()
    {
        _objectPooler = ObjectPooler.Instance;
    }

    //private void OnEnable()
    //{
    //    _waitTime = 3f;
    //}

    //private void Update()
    //{
    //    transform.Translate(Vector2.up * _speed * Time.deltaTime);

    //    if (_waitTime > 0)
    //        _waitTime = _waitTime - Time.deltaTime;
    //    else
    //        gameObject.SetActive(false);
    //}


    //public void SetWhichDamage(int whichDamage)
    //{
    //    _whichDamage = whichDamage;
    //}


    private void OnEnable()
    {
        // Защита от повторного запуска, если объект уже активен
        if (_disableCoroutine != null)
            StopCoroutine(_disableCoroutine);

        _waitTimeCurrent = Random.Range(_waitTimeMin, _waitTimeMax);
        _disableCoroutine = StartCoroutine(DisableAfterDelay());
    }

    private void OnDisable()
    {
        if (_disableCoroutine != null)
        {
            StopCoroutine(_disableCoroutine);
            _disableCoroutine = null;
        }
    }

    private IEnumerator DisableAfterDelay()
    {
        yield return new WaitForSeconds(_waitTimeCurrent);
        _objectPooler.SpawnFromPool(_effectBeside, transform.position, transform.rotation);
        gameObject.SetActive(false);
    }


    public void SetDamageHP(int damageHP)
    {
        _damageHP = damageHP;
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.GetComponent<TakingDamage> () != null)
        {
            collision.gameObject.transform.GetComponent<TakingDamage>().TakeDamage(_damageHP);
            _objectPooler.SpawnFromPool(_impactEffect, transform.position, transform.rotation);
            gameObject.SetActive(false);
        }
    }

}
