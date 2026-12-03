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
            float force = 700f;
            landerRigidbody2D.AddForce(force * transform.up * Time.deltaTime);
        }

        if (Keyboard.current.rightArrowKey.isPressed)
        {
            float turnRight = -100f; 
            landerRigidbody2D.AddTorque( turnRight  * Time.deltaTime );
        }

        if (Keyboard.current.leftArrowKey.isPressed)
        {
            float turnLeft = 100f;
            landerRigidbody2D.AddTorque( turnLeft * Time.deltaTime );
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
