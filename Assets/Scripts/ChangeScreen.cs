using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeScreen : MonoBehaviour
{
    public void Change()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Game");
    }
}
