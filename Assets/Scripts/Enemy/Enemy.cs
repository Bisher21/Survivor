using System;
using Unity.Mathematics.Geometry;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

public class Enemy : MonoBehaviour
{

    [SerializeField]
    private SpriteRenderer sr;
    [SerializeField]
    private Rigidbody2D rb;
    [SerializeField]
    private float speed;
    [SerializeField]
    private float damage;
    [SerializeField]
    private float health;
    [SerializeField]
    private GameObject destroyEffect;
    [SerializeField]
    private int experienceToGive;
    [SerializeField]
    private float pushTime;


    private float pushCounter;
    private Vector3 direction;
    
    void FixedUpdate()
    {
        if (PlayerController.instance.gameObject.activeSelf)
        {
            //facing the player
            if (PlayerController.instance.transform.position.x > transform.position.x)
            {
                sr.flipX = true;

            }
            else
            {
                sr.flipX = false;
            }
            //pushing enemy pack
            if (pushCounter > 0)
            {
                pushCounter-=Time.deltaTime;
                if (speed > 0)
                {
                    speed = -speed;
                }
                if(pushCounter < 0)
                {
                    speed=MathF.Abs(speed); 
                }
            }


            //moving to player pos
            direction = (PlayerController.instance.transform.position - transform.position).normalized;
            rb.linearVelocity = new Vector2(direction.x * speed, direction.y * speed);


        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }




    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {

            PlayerController.instance.TakeDamage(damage);
           
        }
    }

    public void TakeDamage(float damage)
    {
        health -= damage;
        DamageNumberController.instance.CreateNumber(damage,transform.position);
        pushCounter = pushTime;
        if (health <= 0)
        {
            PlayerController.instance.GetExperience(experienceToGive);
            Destroy(gameObject);
            Instantiate(destroyEffect, transform.position, transform.rotation);
            AudioManager.Instance.playModifiedSound(AudioManager.Instance.enemyDie);
        }
    }

}
