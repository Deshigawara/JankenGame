using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.UI;

public class Difficulty_Select : MonoBehaviour
{
    public static Difficulty selectedDifficulty;
    const float delayTimer = 1.0f;

    public void GoToEasy()
    {
        StartCoroutine(GoToEasyRunTime());
    }

    public void GoToNormal()
    {
        StartCoroutine(GoToNormalRunTime());
    }

    public void GoToHard()
    {
        StartCoroutine(GoToHardRunTime());
    }

    public IEnumerator GoToEasyRunTime()
    {
        selectedDifficulty = Difficulty.Easy;
        yield return new WaitForSeconds(delayTimer);
        SceneManager.LoadScene("GameScene");
        Debug.Log("イージーが選択されました");
    }

    public IEnumerator GoToNormalRunTime()
    {
        selectedDifficulty = Difficulty.Normal;
        yield return new WaitForSeconds(delayTimer);
        SceneManager.LoadScene("GameScene");
        Debug.Log("ノーマルが選択されました");
    }

    public IEnumerator GoToHardRunTime()
    {
        selectedDifficulty = Difficulty.Hard;
        yield return new WaitForSeconds(delayTimer);
        SceneManager.LoadScene("GameScene");
        Debug.Log("ハードが選択されました");
    }
}
