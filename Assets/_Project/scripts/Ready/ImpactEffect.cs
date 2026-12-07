using UnityEngine;
using System.Collections;

public class ImpactEffect : MonoBehaviour
{
    [Space(10)]
    [Header("Время действия")]
    [SerializeField] protected float _waitTimeMax = 1f;

    private Coroutine _disableCoroutine;

    protected virtual void OnEnable()
    {
        // Защита от повторного запуска, если объект уже активен
        if (_disableCoroutine != null)
            StopCoroutine(_disableCoroutine);

        _disableCoroutine = StartCoroutine(DisableAfterDelay());
    }

    protected virtual void OnDisable()
    {
        if (_disableCoroutine != null)
        {
            StopCoroutine(_disableCoroutine);
            _disableCoroutine = null;
        }
    }

    private IEnumerator DisableAfterDelay()
    {
        yield return new WaitForSeconds(_waitTimeMax);
        gameObject.SetActive(false);
    }
}