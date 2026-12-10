using UnityEngine;

public class CreditsButton : MonoBehaviour
{

    [SerializeField] private SFXManager sfxManager;

    public void ChangeScenes()
    {
        sfxManager.PlayVolcanoSelectSFX();
        SceneLoader.LoadScene("Credits");
    }
}
