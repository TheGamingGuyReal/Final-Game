using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TurretController : MonoBehaviour
{
    public ThinProjectileController EnemyBulletPrefab;
    public float Timer;
    public GameObject Player;
    public TextMeshPro HealthText;
    
    public float Health = 5;

    //My rigidbody
    public Rigidbody2D RB;
    
    public static List<TurretController> Enemies = new List<TurretController>();
    
    public void OnEnable()
    {
        TurretController.Enemies.Add(this);
    }

    public void OnDestroy()
    {
        TurretController.Enemies.Remove(this);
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
        
        if (Range <= 10)
        {
            Timer += Time.deltaTime;

            if (Timer >= 0.5)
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