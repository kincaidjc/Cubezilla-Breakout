using UnityEngine;
using UnityEngine.InputSystem;

public class Cubezilla : MonoBehaviour
{
    [SerializeField] private float launchForce = 5f;
    [SerializeField] private float minimumSpeed = 3f;
    [SerializeField] private float launchTorque = 2f;
    [SerializeField] private Transform paddle;

    private Rigidbody cubezillaRb;
    private bool isAttached = true;
    
    void Start()
    {
        cubezillaRb = GetComponent<Rigidbody>();
        cubezillaRb.isKinematic = true;

    }

    void Update()
    {
        if (isAttached)
        {
            transform.position = new Vector3(paddle.position.x, paddle.position.y + .25f, transform.position.z);
        }

        if (isAttached && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Launch();
        }
    }

    private void FixedUpdate()
    {
        MaintainSpeed();
    }

    private void Launch()
    {
        isAttached = false;
        cubezillaRb.isKinematic = false;

        Vector3 launchDirection = new Vector3(0.5f, 1f, 0f).normalized;

        cubezillaRb.AddForce(launchDirection * launchForce, ForceMode.Impulse);
        cubezillaRb.AddTorque(Vector3.forward * launchTorque, ForceMode.Impulse);
    }
    private void MaintainSpeed()
    {
        if (isAttached)
        {
            return;
        }

        if (cubezillaRb.linearVelocity.magnitude < minimumSpeed)
        {
            cubezillaRb.linearVelocity = cubezillaRb.linearVelocity * minimumSpeed;
        }
    }

}