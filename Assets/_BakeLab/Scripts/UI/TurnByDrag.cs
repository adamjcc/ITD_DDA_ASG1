using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// on the AR viewers ball/tart, it spins slowly by itself and dragging a finger turns it so you can see all sides
/// </summary>
public class TurnByDrag : MonoBehaviour
{
    [SerializeField] private float idleSpeed = 20f;   // degrees per sec when nobody touches it
    [SerializeField] private float dragSpeed = 0.3f;   // degrees per pixel dragged

    private void Update()
    {
        Pointer pointer = Pointer.current;   // finger on a phone, mouse in the editor
        if (pointer != null && pointer.press.isPressed)
        {
            float dx = pointer.delta.ReadValue().x;
            transform.Rotate(0f, -dx * dragSpeed, 0f, Space.World);
        }
        else
        {
            transform.Rotate(0f, idleSpeed * Time.deltaTime, 0f, Space.World);
        }
    }
}
