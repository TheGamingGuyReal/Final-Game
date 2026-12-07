using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Random = UnityEngine.Random;

public class RandomController : MonoBehaviour
{
    //How fast do I move?
    public float Speed;
    public int Projectile;
    public EnemyProjectileController EnemyBulletPrefab;
    public ThinProjectileController TurretBulletPrefab;
    public BarricadeProjectileController BarricadeBulletPrefab;
    public SnowballProjectileController SnowballBulletPrefab;
    public BruiserProjectileController BruiserBulletPrefab;
    
    public float Timer;
    public GameObject Player;
    public TextMeshPro HealthText;
    
    public int Health;

    //My rigidbody
    public Rigidbody2D RB;


    public static List<RandomController> Enemies = new List<RandomController>();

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
        Speed = Random.Range(1.5f, 4.5f);
        Projectile = Random.Range(1, 6);
        Health = Random.Range(3, 7);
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

            if (Timer >= 1.25)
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
        Projectile = Random.Range(1, 6);
        if (Projectile == 1)
        {
            Instantiate(EnemyBulletPrefab, transform.position, Quaternion.identity);
            Timer = 0;
        }
        if (Projectile == 2)
        {
            Instantiate(TurretBulletPrefab, transform.position, Quaternion.identity);
            Timer = 0;
        }
        if (Projectile == 3)
        {
            Instantiate(BarricadeBulletPrefab, transform.position, Quaternion.identity);
            Timer = 0;
        }
        if (Projectile == 4)
        {
            Instantiate(SnowballBulletPrefab, transform.position, Quaternion.identity);
            Timer = 0;
        }
        if (Projectile == 5)
        {
            Instantiate(BruiserBulletPrefab, transform.position, Quaternion.identity);
            Timer = 0;
        }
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