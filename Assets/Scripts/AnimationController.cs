using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationController : MonoBehaviour
{
    public Animator playerAnimator;


    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.D))
        {
            playerAnimator.SetBool("Run", true);

        }
        else if (Input.GetKey(KeyCode.A))
        {
            playerAnimator.SetBool("Run", true);
        }

      
        
    }
}
