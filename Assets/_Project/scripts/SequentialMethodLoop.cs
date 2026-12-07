using UnityEngine;
using System.Threading;

public class SequentialMethodLoop : MonoBehaviour
{
    [Header("Названия методов")]
    public string method1Name = "Метод A";
    public string method2Name = "Метод B";
    public string method3Name = "Метод C";

    [Header("Задержки между методами (секунды)")]
    public float delayAfterMethod1 = 3f;
    public float delayAfterMethod2 = 4f;
    public float delayAfterMethod3 = 10f;

    // Глобальная пауза
    private bool _isPaused = false;
    private AwaitableCompletionSource _pauseGate;
    private CancellationTokenSource _cts;

    private async void Start()
    {
        _cts = new CancellationTokenSource();
        try
        {
            while (!_cts.Token.IsCancellationRequested) //Если не запрос на отмену 
            {
                // 1. Выполняем первый метод (остальные "на паузе" — просто ещё не запущены)
                await ExecuteMethodAsync(method1Name, Method1, _cts.Token);

                // 2. Ждём 3 секунды после завершения первого метода
                await WaitWithPauseAsync(delayAfterMethod1, _cts.Token);

                // 3. Выполняем второй метод
                await ExecuteMethodAsync(method2Name, Method2, _cts.Token);

                // 4. Ждём 4 секунды после завершения второго метода
                await WaitWithPauseAsync(delayAfterMethod2, _cts.Token);

                // 5. Выполняем третий метод
                await ExecuteMethodAsync(method3Name, Method3, _cts.Token);

                // 6. Ждём 10 секунд после завершения третьего метода
                await WaitWithPauseAsync(delayAfterMethod3, _cts.Token);

                Debug.Log("=== Цикл завершён, возврат к первому методу ===");
            }
        }
        catch (System.OperationCanceledException)
        {
            Debug.Log("Выполнение отменено.");
        }
    }

    // Выполняет метод и ждёт его завершения (метод синхронный — завершается сразу после вызова)
    private async Awaitable ExecuteMethodAsync(string name, System.Action action, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        //token.ThrowIfCancellationRequested() — это метод из пространства имён System.Threading,
        //который проверяет, была ли запрошена отмена операции, и если да — немедленно выбрасывает исключение OperationCanceledException,
        //прерывая выполнение асинхронного метода.
        Debug.Log(" name нужно УДАЛИТЬ!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!");
        Debug.Log($"▶ {name} запущен");

        action?.Invoke();
        //Invoke() — это стандартный метод делегата, который выполняет метод, на который ссылается делегат.
        //    То есть action.Invoke() буквально означает «выполни тот метод, который записан в action».
        //    В нашем случае — выполни Method1, Method2 или Method3 в зависимости от того, что передали.

        Debug.Log($"✅ {name} завершён");       
        await Awaitable.NextFrameAsync(); // Даём кадр, чтобы не блокировать основной поток
    }

    // Ожидание с поддержкой паузы (для пауз между методами)
    private async Awaitable WaitWithPauseAsync(float duration, CancellationToken token)
    {
        Debug.Log($"⏳ Ожидание {duration} сек...");
        float remaining = duration;

        while (remaining > 0f)
        {
            token.ThrowIfCancellationRequested();

            if (_isPaused)
            {
                if (_pauseGate == null)
                    _pauseGate = new AwaitableCompletionSource();

                await _pauseGate.Awaitable;
                _pauseGate = null;
                continue;
            }

            remaining -= Time.unscaledDeltaTime;
            await Awaitable.NextFrameAsync();
        }

        Debug.Log($"⏱ Ожидание {duration} сек завершено");
    }

    // --- Три разных метода ---

    private void Method1()
    {
        Debug.Log("   [Метод 1] Выполняется логика первого метода...");
        // Здесь может быть спавн, анимация, расчёт и т.п.
    }

    private void Method2()
    {
        Debug.Log("   [Метод 2] Выполняется логика второго метода...");
    }

    private void Method3()
    {
        Debug.Log("   [Метод 3] Выполняется логика третьего метода...");
    }

    // --- Управление паузой ---

    public void PauseAll()
    {
        if (_isPaused) return;
        _isPaused = true;
        Debug.Log("⏸ Все методы приостановлены");
    }

    public void ResumeAll()
    {
        if (!_isPaused) return;
        _isPaused = false;

        _pauseGate?.SetResult();
        Debug.Log("▶ Все методы возобновлены");
    }

    private void OnDestroy()
    {
        _cts?.Cancel();
        _cts?.Dispose();
        if (_pauseGate != null && !_pauseGate.Awaitable.IsCompleted)
        {
            try { _pauseGate.SetResult(); } catch { }
        }
    }
}