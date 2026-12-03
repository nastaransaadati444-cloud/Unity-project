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

    private void FixedUpdate()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
