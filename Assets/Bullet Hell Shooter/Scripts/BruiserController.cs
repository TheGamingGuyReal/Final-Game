using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class BruiserController : MonoBehaviour
{
    public BruiserProjectileController EnemyBulletPrefab;
    public float Timer;
    public GameObject Player;
    public TextMeshPro HealthText;
    
    public float Health = 8;

    //My rigidbody
    public Rigidbody2D RB;
    
    public static List<BruiserController> Enemies = new List<BruiserController>();
    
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
            Timer += Time.deltaTime;

            if (Timer >= 1)
            {
                Shoot();
            }
        }

        if (Range >= 0)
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