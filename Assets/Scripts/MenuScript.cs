
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class MenuScript : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip buttonClick;

    private bool isLoading = false;

    public void StartGame()
    {
        StartCoroutine(ChangeScene("CharacterCreator"));
    }

    public void BackToMenu()
    {
        StartCoroutine(ChangeScene("MainMenu"));
    }

    public void ExitGame()
    {
        StartCoroutine(QuitGame());
    }

    IEnumerator ChangeScene(string sceneName)
    {
        if (isLoading) yield break;
        isLoading = true;

        audioSource.PlayOneShot(buttonClick);
        yield return new WaitForSeconds(buttonClick.length);

        SceneManager.LoadScene(sceneName);
    }

    IEnumerator QuitGame()
    {
        if (isLoading) yield break;
        isLoading = true;

        audioSource.PlayOneShot(buttonClick);
        yield return new WaitForSeconds(buttonClick.length);

        Application.Quit();
    }
}
