using UnityEngine;
using UnityEngine.VFX;

public class PauseUI : MonoBehaviour
{

    [SerializeField] private SFXManager sfxManager;
    [SerializeField] private GameObject pauseMenu;

    private bool isPaused = false;

    private void Update()
    {
        
        if (Input.GetKeyDown(KeyCode.Escape))
        {

            if (isPaused)
            {
                Resume();
            }
            else
            {
                Enable();
            }
            
        }
    }

    public void Enable()
    {
        Time.timeScale = 0f;
        pauseMenu.SetActive(true);
        isPaused = true;
    }

    public void Resume()
    {
        Time.timeScale = 1f;
        pauseMenu.SetActive(false);
        isPaused = false;
    }

    // Retry
    public void PlayAgain()
    {
        sfxManager.PlayVolcanoSelectSFX();
        Time.timeScale = 1f;
        SceneLoader.LoadScene("Gameplay");
    }

    public void BackToMainMenu()
    {
        sfxManager.PlayVolcanoSelectSFX();
        Time.timeScale = 1f;
        SceneLoader.LoadScene("MainMenu");
    }

    public void Exit()
    {
        sfxManager.PlayVolcanoSelectSFX();

        #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
        #else
                    Application.Quit();
        #endif
    }
}
