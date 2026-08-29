using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    private InputAction restartAction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        restartAction = InputSystem.actions.FindAction("Restart");
    }

    // Update is called once per frame
    void Update()
    {
        if (restartAction.triggered)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

    }
}
