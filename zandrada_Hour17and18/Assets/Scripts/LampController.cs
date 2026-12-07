using UnityEngine;

public class LampController : MonoBehaviour
{
    Animator anim;
    void Start()
    {
        anim = GetComponent<Animator>();
    }


    void Update()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            anim.SetTrigger("ColourChange");
        }

        if (Input.GetKeyDown(KeyCode.A))
        {
            anim.SetTrigger("Scaling");
        }

        if (Input.GetKeyDown(KeyCode.S))
        {
            anim.SetTrigger("Spinning");
        }

        if (Input.GetKeyDown(KeyCode.D))
        {
            anim.SetTrigger("Hovering");
        }
    }
}
