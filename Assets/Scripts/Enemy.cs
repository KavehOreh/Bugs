using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class Enemy : MonoBehaviour
{
    public float speed = 0.1f;
    public Vector3[] positions;
    public Slider slider;
    private int indexPosition;
    private SpriteRenderer sprite;
    public Transform enemyBase;
    private int currentLevel = 0;

   

    void Update()
    {

        if (slider.value == 0)
        {
            Destroy(gameObject);
            currentLevel = SceneManager.GetActiveScene().buildIndex + 1;
            SceneManager.LoadScene(currentLevel);
        }
        else if (slider.value == 1)
        {
            transform.position = Vector3.MoveTowards(transform.position, enemyBase.position, speed);
        }
        else if (slider.value > 1)
        {
            transform.position = Vector3.MoveTowards(transform.position, positions[indexPosition], speed);

            if (transform.position == positions[indexPosition])
            {
                if (indexPosition < positions.Length - 1)
                {
                    indexPosition++;
                    sprite.flipX = false;
                }
                else
                {
                    indexPosition = 0;
                    sprite.flipX = true;
                }
            }
        }

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            slider.value -= 1;
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("EnemyBase"))
        {
            slider.value = 3;
        }
    }

}
