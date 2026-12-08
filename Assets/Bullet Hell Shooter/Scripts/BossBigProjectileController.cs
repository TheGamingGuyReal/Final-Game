using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossBigProjectileController : MonoBehaviour
{
    //My rigidbody
    public Rigidbody2D RB;
    //How fast I should fly
    public float Speed = 6;
    public GameObject Player;
    public float Timer;

    private void Start()
    {
        RB = GetComponent<Rigidbody2D>();
        Player = GameObject.FindGameObjectWithTag("Player");
        RB.linearVelocity = transform.right * Speed;
    }

    private void Update()
    {
        Timer += Time.deltaTime;

        if (Timer >= 3)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        //Did what I hit have a player script on it?
        PlayerMovement player = other.gameObject.GetComponent<PlayerMovement>();
        //If so. . .
        if (player != null)
        {
            //Tell them they got shot twice!
            player.GetShot();
            player.GetShot();
        }
        
        //If I bump into something that isn't another hazard
        if (!other.gameObject.CompareTag("Hazard") && !other.gameObject.CompareTag("EnemyProjectile") && !other.gameObject.CompareTag("PlayerProjectile") && !other.gameObject.CompareTag("PlayerProjectile"))
        {
            //then self destruct
            Destroy(gameObject);
        }
    }
}
