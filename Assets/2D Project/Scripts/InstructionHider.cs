using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class InstructionHider : MonoBehaviour
{
    void Start()
    {
        StartCoroutine(WaitAndHide());
    }

    void Update()
    {
        //hide it if the player clicks the mouse
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Hide();
        }
        // OR
        // hide it if they press space to fire
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Hide();
        }
    }

    IEnumerator WaitAndHide()
    {
        yield return new WaitForSeconds(3f); // 3 seconds to start
        Hide();
    }

    void Hide()
    {
       // takes object off screen 
        gameObject.SetActive(false);
    }
}