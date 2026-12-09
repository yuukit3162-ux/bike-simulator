using UnityEngine;
using UnityEngine.SceneManagement;
public static class SenceMnager
{ 
    public static void next(int delta=1)
    {
        //保護機能はナイデスww
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + delta);
    }

    public static bool itisED()
    {
        return SceneManager.GetActiveScene().buildIndex == SceneManager.sceneCountInBuildSettings - 1;
    }

}