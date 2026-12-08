using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ChaserController : MonoBehaviour
{
    //How fast do I move?
    public float Speed = 2;
    public EnemyProjectileController EnemyBulletPrefab;
    public float Timer;
    public GameObject Player;
    public TextMeshPro HealthText;
    
    public float Health = 3;

    //My rigidbody
    public Rigidbody2D RB;


    public static List<ChaserController> Enemies = new List<ChaserController>();

    public void OnEnable()
    {
        Enemies.Add(this);
    }

    public void OnDestroy()
    {
        Enemies.Remove(this);
    }
    
    void Start()
    {
        Player = GameObject.FindGameObjectWithTag("Player");
        HealthText.text = Health.ToString();
    }

    void Update()
    {
        HealthText.text = Health.ToString();
        float Range = Vector2.Distance(transform.position, Player.transform.position);
        
        if (Range <= 12)
        {
            //Calculate what direction the player is in 
            Vector3 offset = Player.transform.position - transform.position;
            //Normalize the direction to make it always add up to 1, then multiply it by my speed
            RB.linearVelocity = offset.normalized * Speed;
            
            Timer += Time.deltaTime;

            if (Timer >= 1.5)
            {
                Shoot();
            }
        }

        if (Range > 12)
        {
            Vector2 vel = new Vector2(0, 0);
            RB.linearVelocity = vel;
        }
    }
    
    public void Shoot()
    {
        Instantiate(EnemyBulletPrefab, transform.position, Quaternion.identity);
        Timer = 0;
    }
    
    //If I get hit by a bullet. . .
    public void GetShot()
    {
        Health -= 1;
            if (Health <= 0)
            {
                Destroy(gameObject);
            }
    }
}