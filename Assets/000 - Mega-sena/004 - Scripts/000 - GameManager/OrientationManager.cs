//using UnityEngine;

//public class OrientationManager : MonoBehaviour
//{
//    public GameObject contactUsPanel; // Reference to your "Contact Us" panel

//    void Update()
//    {
//        if (contactUsPanel.activeSelf)
//        {
//            // If the "Contact Us" panel is open, set orientation to Portrait
//            Screen.orientation = ScreenOrientation.Portrait;
//        }
//        else
//        {
//            // Otherwise, set orientation back to Landscape
//            Screen.orientation = ScreenOrientation.LandscapeRight;
//        }
//    }
//}


using UnityEngine;
using UnityEngine.SceneManagement;  // For accessing scene management

public class OrientationManager : MonoBehaviour
{
    public GameObject contactUsPanel; // Reference to your "Contact Us" panel

    void Update()
    {
        // Get the current active scene's index
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;

        if (currentSceneIndex == 1)
        {
            // If scene index 1 is active, set orientation to Portrait
            Screen.orientation = ScreenOrientation.Portrait;
        }
        else if (currentSceneIndex == 2)
        {
            // If scene index 2 is active, set orientation to LandscapeRight
            Screen.orientation = ScreenOrientation.LandscapeRight;
        }
        else if (contactUsPanel.activeSelf)
        {
            // If the "Contact Us" panel is open in any scene, set orientation to Portrait
            Screen.orientation = ScreenOrientation.Portrait;
        }
        else
        {
            // Default to LandscapeRight if neither of the conditions above are met
            Screen.orientation = ScreenOrientation.LandscapeRight;
        }
    }
}
