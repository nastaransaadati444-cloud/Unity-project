using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem; 

public class Lander2 : MonoBehaviour
{
    // defining the Rigidbody2D of the object
    private Rigidbody2D landerRigidbody2D;
    
    
    private void Awake()
    {
        // assigning the the object to the Rigidbody2D
        landerRigidbody2D = GetComponent<Rigidbody2D>();
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }


    // Physics of the object regardless of frame rate
    private void FixedUpdate()
    {
        if (Keyboard.current.upArrowKey.isPressed)
        {
            landerRigidbody2D.AddForce(transform.up);
        }

        if (Keyboard.current.rightArrowKey.isPressed)
        {
            landerRigidbody2D.AddTorque( -5  * Time.deltaTime );
        }

        if (Keyboard.current.leftArrowKey.isPressed)
        {
            landerRigidbody2D.AddTorque(5 * Time.deltaTime );
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
