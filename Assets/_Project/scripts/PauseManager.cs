using UnityEngine;

public class PauseManager : MonoBehaviour
{
    private bool isPaused = false;

    public void Paus()
    {
        // Нажми ESC для переключения паузы
        
        //if (Input.GetKeyDown(KeyCode.Space))
        //{
            Debug.Log("Input.GetKeyDown(KeyCode.Backspace)");
            if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        //}
    }

    public void PauseGame()
    {
        Time.timeScale = 0f; // Время останавливается
        isPaused = true;
        // Здесь можешь добавить код для отображения меню паузы: pauseMenu.SetActive(true);
        // AudioListener.pause = true; // Если хочешь остановить и звук
    }

    public void ResumeGame()
    {
        Time.timeScale = 1f; // Время возобновляется
        isPaused = false;
        // pauseMenu.SetActive(false);
        // AudioListener.pause = false;
    }
}