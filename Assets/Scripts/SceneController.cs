using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneController : MonoBehaviour
{
    const float delayTimer = 1.0f;

    public void GoToDifficultySelection()
    {
        StartCoroutine(GoToDifficultySelectionRunTime());
    }

    public IEnumerator GoToDifficultySelectionRunTime()
    {
        yield return new WaitForSeconds(delayTimer);
        SceneManager.LoadScene("Difficulty_Selection");
    }

    public void GoToEnd()
    {
        StartCoroutine (GoToEndRunTime());
    }

    public IEnumerator GoToEndRunTime()
    {
        yield return new WaitForSeconds(delayTimer);
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
    Application.Quit();
#endif
    }
}
