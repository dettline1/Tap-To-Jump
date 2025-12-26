using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LoadingManager : MonoBehaviour
{
    public Slider loadingBar;

    void Start()
    {
       
        StartCoroutine(LoadSceneAsync(1));
    }

    System.Collections.IEnumerator LoadSceneAsync(int sceneIndex)
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneIndex);
        while (!operation.isDone)
        {
            float progress = Mathf.Clamp01(operation.progress / 0.9f); 
            if (loadingBar != null)
            {
                loadingBar.value = progress;
            }
            yield return null;
        }
    }
}