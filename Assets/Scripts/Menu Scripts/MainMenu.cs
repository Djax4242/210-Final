using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    /// <summary>
    ///
    ///     Handles the main menu buttons
    ///
    /// </summary>



    [Tooltip("Scene loaded when play is pressed. It has to be in the build scene list")]
    [SerializeField] private string gameSceneName;



    private void Start()
    {
        // The player locks the cursor in game, so make sure it's usable here
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void PlayGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
