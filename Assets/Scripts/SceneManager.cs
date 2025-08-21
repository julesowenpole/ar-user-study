using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using TMPro;

public class SceneLoader : MonoBehaviour
{
    public static string[] sceneToLoad = new string[3];
    Dictionary<int, string[]> sceneDict = new Dictionary<int, string[]>();
    public TMP_Dropdown dropdown;
    public static bool dropdownSafety = false;
    public static int n = 0;

    void Awake()
    {
        sceneDict[1] = new string[] { "Blackout", "Boundaries", "Boundaries and Landmarks", "Ending" };
        sceneDict[2] = new string[] { "Blackout", "Boundaries and Landmarks", "Boundaries", "Ending" };
        sceneDict[3] = new string[] { "Boundaries", "Blackout", "Boundaries and Landmarks", "Ending" };
        sceneDict[4] = new string[] { "Boundaries", "Boundaries and Landmarks", "Blackout", "Ending" };
        sceneDict[5] = new string[] { "Boundaries and Landmarks", "Blackout", "Boundaries", "Ending" };
        sceneDict[6] = new string[] { "Boundaries and Landmarks", "Boundaries", "Blackout", "Ending" };
    }

    public void dropdownFunction(int index)
    {
        switch (index - 1)
        {
            case -1:
                Debug.Log("Oops!");
                break;
            case 0:
                sceneToLoad = sceneDict[1];
                dropdownSafety = true;
                Debug.Log("Option 1 Selected!");
                break;
            case 1:
                sceneToLoad = sceneDict[2];
                dropdownSafety = true;
                Debug.Log("Option 2 Selected!");
                break;

            case 2:
                sceneToLoad = sceneDict[3];
                dropdownSafety = true;
                Debug.Log("Option 3 Selected!");
                break;

            case 3:
                sceneToLoad = sceneDict[4];
                dropdownSafety = true;
                Debug.Log("Option 4 Selected!");
                break;

            case 4:
                sceneToLoad = sceneDict[5];
                dropdownSafety = true;
                Debug.Log("Option 5 Selected!");
                break;

            case 5:
                sceneToLoad = sceneDict[6];
                dropdownSafety = true;
                Debug.Log("Option 6 Selected!");
                break;
        }


    }

    public void LoadNextScene()
    {
        if (dropdownSafety)
        {
            SceneManager.LoadScene(sceneToLoad[n]);
            n++;
        }
        else
        {
            Debug.Log("!! Wrong");
        }

    }
}