using UnityEngine;

public class VictoryUI : MonoBehaviour
{

    [SerializeField] private SFXManager sfxManager;

    public void Enable()
    {
        Time.timeScale = 0f;
        gameObject.SetActive(true);
    }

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
