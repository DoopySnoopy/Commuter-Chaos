using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class StartScreenScript : MonoBehaviour
{
    void Update()
    {
        if (Keyboard.current.zKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene("Start");

        }
    }
}
