using UnityEngine;

public class CloseButton : MonoBehaviour
{

    [SerializeField] private SFXManager sfxManager;

    public void ChangeScenes()
    {
        sfxManager.PlayVolcanoSelectSFX();
        SceneLoader.LoadScene("MainMenu");
    }
}
