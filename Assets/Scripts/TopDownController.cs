using UnityEngine;

public class TopDownController : MonoBehaviour
{
    public float speed = 4f;
    Rigidbody2D rb;

    void Awake() => rb = GetComponent<Rigidbody2D>();

    void FixedUpdate()
    {
        Vector2 input = InputManager.Instance.MoveInput;
        Debug.Log("Input: " + input);
        rb.MovePosition(rb.position + input.normalized * speed * Time.fixedDeltaTime);
    }
}