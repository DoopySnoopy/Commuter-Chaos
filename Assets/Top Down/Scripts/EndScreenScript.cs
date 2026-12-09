using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class EndScreenScript : MonoBehaviour
{
    {
    void Update()
    {
        if (Keyboard.current.zKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene("Title");

        }
    }
}