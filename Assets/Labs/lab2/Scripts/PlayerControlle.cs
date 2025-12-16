using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;    // вперед/назад
    public float turnSpeed = 120f;  // поворот
    public float strafeSpeed = 4f;  // вправо/вліво (через Shift)
    public float verticalSpeed = 4f; // вверх/вниз (Space/Ctrl)

    Rigidbody rb;
    float h, v;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        // щоб не завалювало набік
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    }

    void Update()
    {
        h = Input.GetAxis("Horizontal"); // A/D
        v = Input.GetAxis("Vertical");   // W/S
    }

    void FixedUpdate()
    {
        bool shift = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);


        float turn = shift ? 0f : h;
        float yawDelta = turn * turnSpeed * Time.fixedDeltaTime;
        Quaternion deltaRot = Quaternion.Euler(0f, yawDelta, 0f);
        rb.MoveRotation(rb.rotation * deltaRot);

        // Рух вперед/назад
        Vector3 forward = transform.forward * (v * moveSpeed);

        // Якщо Shift натиснутий — A/D стає страфом вправо/вліво
        float strafeInput = shift ? h : 0f;
        Vector3 strafe = transform.right * (strafeInput * strafeSpeed);

        Vector3 planar = forward + strafe;

        // Вверх/вниз 
        float yVel = rb.linearVelocity.y;
        if (Input.GetKey(KeyCode.Space)) yVel = verticalSpeed;
        else if (Input.GetKey(KeyCode.LeftControl)) yVel = -verticalSpeed;

        rb.linearVelocity = new Vector3(planar.x, yVel, planar.z);
    }
}
