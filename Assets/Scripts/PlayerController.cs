
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public Camera playerCamera;
    public float moveSpeed = 4f;
    public float lookSpeed = 0.15f;
    public float gravity = -9.81f;

    private CharacterController controller;
    private Vector3 velocity;
    private float rotationX;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x +
                       transform.forward * z;

        controller.Move(move * moveSpeed * Time.deltaTime);

        if (Input.touchCount > 0)
        {
            foreach (Touch touch in Input.touches)
            {
                if (touch.position.x > Screen.width / 2)
                {
                    if (touch.phase == TouchPhase.Moved)
                    {
                        transform.Rotate(
                            0,
                            touch.deltaPosition.x * lookSpeed,
                            0
                        );

                        rotationX -=
                            touch.deltaPosition.y * lookSpeed;

                        rotationX = Mathf.Clamp(
                            rotationX, -80, 80
                        );

                        playerCamera.transform.localRotation =
                            Quaternion.Euler(rotationX, 0, 0);
                    }
                }
            }
        }

        if (controller.isGrounded && velocity.y < 0)
            velocity.y = -2f;

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}
