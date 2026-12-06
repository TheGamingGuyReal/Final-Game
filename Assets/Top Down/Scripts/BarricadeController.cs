using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class BarricadeController : MonoBehaviour
{
    public BarricadeProjectileController EnemyBulletPrefab;
    public float Timer;
    public GameObject Player;
    public TextMeshPro HealthText;
    
    public float Health = 6;

    //My rigidbody
    public Rigidbody2D RB;
    
    public static List<BarricadeController> Enemies = new List<BarricadeController>();
    
    public void OnEnable()
    {
        BarricadeController.Enemies.Add(this);
    }

    public void OnDestroy()
    {
        BarricadeController.Enemies.Remove(this);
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

            if (Timer >= 3)
            {
                Shoot();
            }
        }

        if (Range > 6)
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