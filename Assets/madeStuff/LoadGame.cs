// This will need to be in a file called LoadGame.cs
// if your scrips has a different name
// change 
// public class LoadGame : MonoBehavior
// to be
// public class YOURSCRIPTNAME : MonoBehavior
//========================

using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadGame : MonoBehaviour
{

    public void LoadGameScene()
    {
        // replace GameScene with the name of your Scene file 
        SceneManager.LoadScene("mainGame");
    }


}