using UnityEngine;

public class PlayButton : MonoBehaviour
{

    [SerializeField] private SFXManager sfxManager;
    public void PlayGame()
    {
        sfxManager.PlayVolcanoSelectSFX();
        SceneLoader.LoadScene("Gameplay");
    }
}
