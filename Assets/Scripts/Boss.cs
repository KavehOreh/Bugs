using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Boss : MonoBehaviour
{
    public float speed = 0.1f;
    public Vector3[] positions;
    public Slider slider;
    private int indexPosition;
    private SpriteRenderer sprite;

    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
    }


    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        sprite.flipX = horizontal < 0;

        transform.position = Vector3.MoveTowards(transform.position, positions[indexPosition], speed);

        if (transform.position == positions[indexPosition])
        {
            if (indexPosition < positions.Length - 1)
            {
                indexPosition++;
            }
            else
            {
                indexPosition = 0;
            }

        }

        if (slider.value == 0)
        {
            Destroy(gameObject);
        }

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player")) ;
        {
            slider.value -= 1;
           

        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player")) ;
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        }

    }
}
