using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class BossController : MonoBehaviour
{
    //How fast do I move?
    public float Speed = 1.5f;
    public BossCircleProjectileController CircleBulletPrefab;
    public BossQuickProjectileController QuickBulletPrefab;
    public BossBigProjectileController BigBulletPrefab;
    public float BigBulletSpread = 15;
    public float AngleOffset = -15;

    public ChaserController Chaser;
    public TurretController Turret;
    public BarricadeController Barricade;
    public SnowballController Snowball;
    public BruiserController Bruiser;
    public RandomController Random;
    public bool IsSpawning = false;
    
    public float Timer;
    public float TimeUntilNextPattern = 3;
    public float QuickReloadTimer = 0.125f;
    public GameObject Player;
    public TextMeshPro HealthText;
    
    public float Health = 60;
    public int Phase1 = 45;
    public int Phase2 = 30;
    public int Phase3 = 15;
    public int CurrentPattern = 1;

    //My rigidbody
    public Rigidbody2D RB;


    public static List<BossController> Enemies = new List<BossController>();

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
        QuickReloadTimer = 0.125f;
        BigBulletSpread = 15;
        AngleOffset = -15;
    }

    void Update()
    {
        HealthText.text = Health.ToString();
        float Range = Vector2.Distance(transform.position, Player.transform.position);
        
        RB = GetComponent<Rigidbody2D>();
        Player = GameObject.FindGameObjectWithTag("Player");
        
        Vector3 Direction = Player.transform.position - transform.position;
        
        float Rotation = Mathf.Atan2(Direction.y, Direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, Rotation + 90);
        
        
        if (Range <= 99)
        {
            //Calculate what direction the player is in 
            Vector3 offset = Player.transform.position - transform.position;
            //Normalize the direction to make it always add up to 1, then multiply it by my speed
            RB.linearVelocity = offset.normalized * Speed;
            
            Timer += Time.deltaTime;

            if (Timer >= TimeUntilNextPattern)
            {
                PerformNextPattern();
            }
        }

        if (Range <= 5)
        {
            Speed = 0;
        }

        if (Range > 5)
        {
            Speed = 1.5f;
        }

        if (Range > 99)
        {
            Vector2 vel = new Vector2(0, 0);
            RB.linearVelocity = vel;
        }
    }

    public void PerformNextPattern()
    {
        if (CurrentPattern == 1)
        {
            for (int x = 45; x < 405; x += 45)
            {
                Instantiate(CircleBulletPrefab, transform.position, Quaternion.Euler(0, 0, x));
            }
            CurrentPattern = 2;
            TimeUntilNextPattern = 5;
            Timer = 0;
        }
        else if (CurrentPattern == 2)
        {
            StartCoroutine("QuickFire");
            CurrentPattern = 3;
            TimeUntilNextPattern = 7;
            Timer = 0;
        }
        else if (CurrentPattern == 3)
        {
            Vector2 Direction = transform.right;
            float BaseAngle = Mathf.Atan2(Direction.y, Direction.x) * Mathf.Rad2Deg;
            
            for (int x = 0;x < 3;x++)
            {
                Instantiate(BigBulletPrefab, transform.position, Quaternion.Euler(0, 0, BaseAngle + AngleOffset - 90));
                AngleOffset += BigBulletSpread;
            }

            AngleOffset = -15;
            CurrentPattern = 1;
            TimeUntilNextPattern = 4;
            Timer = 0;
        }
    }

    IEnumerator QuickFire()
    {
        for (int x = 0; x < 10; x++)
        {
            yield return new WaitForSeconds(QuickReloadTimer);
            Instantiate(QuickBulletPrefab, transform.position, Quaternion.identity);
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
        else if (Health == Phase1 && IsSpawning == false)
        {
            IsSpawning = true;
            Instantiate(Chaser, new Vector3(6, 0, 0), Quaternion.identity);
            Instantiate(Chaser, new Vector3(-6, 0, 0), Quaternion.identity);
            Instantiate(Chaser, new Vector3(0, 6, 0), Quaternion.identity);
            Instantiate(Chaser, new Vector3(0, -6, 0), Quaternion.identity);
        }
        else if (Health == Phase2 && IsSpawning == false)
        {
            IsSpawning = true;
            Instantiate(Turret, new Vector3(6, 6, 0), Quaternion.identity);
            Instantiate(Turret, new Vector3(-6, -6, 0), Quaternion.identity);
            Instantiate(Snowball, new Vector3(-6, 6, 0), Quaternion.identity);
            Instantiate(Snowball, new Vector3(6, -6, 0), Quaternion.identity);
        }
        else if (Health == Phase3 && IsSpawning == false)
        {
            IsSpawning = true; 
            Instantiate(Bruiser, new Vector3(-6, 6, 0), Quaternion.identity);
            Instantiate(Bruiser, new Vector3(6, -6, 0), Quaternion.identity); 
            Instantiate(Barricade, new Vector3(6, 6, 0), Quaternion.identity);
            Instantiate(Barricade, new Vector3(-6, -6, 0), Quaternion.identity);
        }
        IsSpawning = false;
    }
}