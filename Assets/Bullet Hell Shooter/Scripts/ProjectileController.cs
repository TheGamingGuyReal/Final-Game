using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileController : MonoBehaviour
{
    //My rigidbody
    public Rigidbody2D RB;
    //How fast I should fly
    public float Speed = 10;
    public float Timer;

    private void Update()
    {
        //Just go flying in the direction I'm facing!
        //It's up to the gun to rotate me so that I'm facing the correct direction
        RB.linearVelocity = transform.right * Speed;
        
        Timer += Time.deltaTime;
        
        if (Timer >= 1)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        //Did what I hit have any monster script on it?
        ChaserController Chaser = other.gameObject.GetComponent<ChaserController>();
        //If so. . .
        if (Chaser != null)
        {
            //Tell them they got shot!
            Chaser.GetShot();
        }
        TurretController Turret = other.gameObject.GetComponent<TurretController>();
        //If so. . .
        if (Turret != null)
        {
            //Tell them they got shot!
            Turret.GetShot();
        }
        BarricadeController Barricade = other.gameObject.GetComponent<BarricadeController>();
        //If so. . .
        if (Barricade != null)
        {
            //Tell them they got shot!
            Barricade.GetShot();
        }
        
        SnowballController Snowball = other.gameObject.GetComponent<SnowballController>();
        //If so. . .
        if (Snowball != null)
        {
            //Tell them they got shot!
            Snowball.GetShot();
        }

        BruiserController Bruiser = other.gameObject.GetComponent<BruiserController>();
        //If so. . .
        if (Bruiser != null)
        {
            //Tell them they got shot!
            Bruiser.GetShot();
        }
        
        RandomController Random = other.gameObject.GetComponent<RandomController>();
        //If so. . .
        if (Random != null)
        {
            //Tell them they got shot!
            Random.GetShot();
        }
        
        BossController Boss = other.gameObject.GetComponent<BossController>();
        //If so. . .
        if (Boss != null)
        {
            //Tell them they got shot!
            Boss.GetShot();
        }
        
        //If I bump into something that isn't the player
        if (!other.gameObject.CompareTag("Player"))
        {
            //then self destruct
            Destroy(gameObject);
        }
    }
}
