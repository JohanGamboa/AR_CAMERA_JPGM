using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField]
    private float speed;
    public FixedJoystick fixedJoystick;
    [SerializeField]
    private Rigidbody rb;

    // FU: Siempre con fisicas
    public void FixedUpdate()
    {
        Vector3 newPosition = rb.position + new Vector3(fixedJoystick.Horizontal, 0.0f, fixedJoystick.Vertical) * speed * Time.fixedDeltaTime;
        rb.MovePosition(newPosition);
    }
}
