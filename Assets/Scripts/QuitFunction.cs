using UnityEngine;
using UnityEngine.VFX;

public static class QuitFunction
{
    
    public static void QuitGame()
    {

        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
