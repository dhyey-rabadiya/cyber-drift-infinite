using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class InputHandler : MonoBehaviour
{
    [SerializeField]
    CarHandler carHandler;

    void Update()
    {
        Vector2 input = Vector2.zero;

        // New Input System - reads keyboard (WASD / Arrow Keys) automatically
        Keyboard keyboard = Keyboard.current;

        if (keyboard != null)
        {
            // Horizontal: A/D or Left/Right arrows
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
                input.x = 1f;
            else if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
                input.x = -1f;

            // Vertical: W/S or Up/Down arrows
            if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed)
                input.y = 1f;
            else if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed)
                input.y = -1f;

            // Restart
            if (keyboard.rKey.wasPressedThisFrame)
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        carHandler.SetInput(input);
    }
}