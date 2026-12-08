using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossQuickProjectileController : MonoBehaviour
{
    //My rigidbody
    public Rigidbody2D RB;
    //How fast I should fly
    public float Speed = 10;
    public GameObject Player;
    public float Timer;

    private void Start()
    {
        RB = GetComponent<Rigidbody2D>();
        Player = GameObject.FindGameObjectWithTag("Player");
        
        Vector3 Direction = Player.transform.position - transform.position;
        RB.linearVelocity = new Vector2(Direction.x, Direction.y).normalized * Speed;
        
        float Rotation = Mathf.Atan2(Direction.y, Direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, Rotation);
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
            //Tell them they got shot!
            player.GetShot();
        }
        
        //If I bump into something that isn't another hazard
        if (!other.gameObject.CompareTag("Hazard") && !other.gameObject.CompareTag("EnemyProjectile") && !other.gameObject.CompareTag("PlayerProjectile"))
        {
            //then self destruct
            Destroy(gameObject);
        }
    }
}
