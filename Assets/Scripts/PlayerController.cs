using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    // This variable, set in global scope, will hold the Player's Rigid Body, which is needed for physics
    private Rigidbody rb;

    // These variables receive horizontal movement values
    private float movementX;
    private float movementY;

    // Start is called once before the first execution of Update after the Game Object is created
    void Start()
    {
        // Assigning the player's Rigid Body to the global scope variable
        rb = GetComponent<Rigidbody>();
    }

    // This method is triggered by the Player Input component when the WASD keys are pressed
    void OnMove(InputValue movementValue)
    {
        // This variable captures the two dimensions of x and y movements in the horizontal plane
        Vector2 movementVector = movementValue.Get<Vector2>();

        // Assigning the x and y components of movementVector to the global scope
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    // This lifecycle method is similar to Update method, which is triggered on every rendering frame
    // However, Fixed Update is invoked more frequently to handle physics simulations
    private void FixedUpdate()
    {
        // This variable forms a 3-dimensional force vector
        Vector3 movement = new Vector3(movementX, 0.0f, movementY);

        // The rigid body receives a force in the direction and with the magnitude the movement vector specifies
        // Unity handles the involved physics (collisions, gravity, etc) 
        rb.AddForce(movement);
    }

}
