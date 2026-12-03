using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bird : MonoBehaviour
{

    private bool isDead = false;


    // Start is called before the first frame update
    void Start()
    { 
        
    }

    // Update is called once per frame
    void Update()
    {
        if (isDead == false)
        {
            if (Input.GetMouseButtonDown (0)) 
            {
                rb2d.velocity =vector2.vero; 
                rb2d.AddForce(new vector2(0, upForce));
            }
        }        
    }
}
