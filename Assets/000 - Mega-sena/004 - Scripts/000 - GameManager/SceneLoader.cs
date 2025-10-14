using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    // Function to load a scene asynchronously based on its index number
    public void LoadSceneByIndex(int sceneIndex)
    {
        // Check if the scene index is valid (within the bounds of the scenes in Build Settings)
        if (sceneIndex >= 0 && sceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            // Start loading the scene asynchronously
            StartCoroutine(LoadSceneAsync(sceneIndex));
        }
        else
        {
            Debug.LogError("Invalid scene index! Make sure the scene is added to Build Settings.");
        }
    }

    // Coroutine to load the scene asynchronously
    private IEnumerator LoadSceneAsync(int sceneIndex)
    {
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneIndex);

        // While the scene is still loading, we can show a loading screen or do other things.
        while (!asyncLoad.isDone)
        {
            // Optionally, you can display a loading bar or text by using asyncLoad.progress.
            Debug.Log("Loading progress: " + asyncLoad.progress);
            yield return null; // Wait until the next frame
        }

        // Once the scene is loaded, you can execute any post-load logic here.
        Debug.Log("Scene loaded!");
    }
}
