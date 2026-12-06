using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    //Just a super simple movement script
    //We've done this before, so I won't comment it
    public TextMeshPro AmmoText;
    public TextMeshPro HealthText;
    public Rigidbody2D RB;
    public float Speed = 5;
    public ProjectileController BulletPrefab;
    public int MaxAmmo = 5;
    public int CurrentAmmo;
    public float ReloadTimer = 2;
    public bool IsReloading = false;

    public int Health = 10;
    public bool IsChilled = false;
    public float ChillDuration = 2;
    public float ChilledSpeed = 2.5f;


    void Start()
    {
        CurrentAmmo = MaxAmmo;
        AmmoText.text = CurrentAmmo.ToString();
        HealthText.text = Health.ToString();
    }
    
    void Update()
    {
        HealthText.text = Health.ToString();
        
        //You've seen this movement code before
        Vector2 vel = Vector2.zero;
        if (Keyboard.current.dKey.isPressed)
            vel.x = Speed;
        else if (Keyboard.current.aKey.isPressed)
            vel.x = -Speed;
        if (Keyboard.current.wKey.isPressed)
            vel.y = Speed;
        else if (Keyboard.current.sKey.isPressed)
            vel.y = -Speed;
        RB.linearVelocity = vel;

        if (IsChilled == true)
        {
            Speed = ChilledSpeed;
        }
        else
        {
            Speed = 5;
        }
        
        
        if (Keyboard.current.rKey.wasPressedThisFrame && IsReloading == false)
        {
            StartCoroutine("ReloadAmmo");
            IsReloading = true;
        }
        
        //If I click, shoot!
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (CurrentAmmo <= 0 && IsReloading == false)
            {
                StartCoroutine("ReloadAmmo");
                IsReloading = true;
            }
            else if (CurrentAmmo >= 1 && IsReloading == false)
            {
                Shoot();
            }
            else
            {
                return;
            }
        }
    }
    

    public void Shoot()
    {
        if (CurrentAmmo > 0)
        {
            Vector3 pos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            float angle = Mathf.Atan2(pos.y - transform.position.y, pos.x - transform.position.x) * Mathf.Rad2Deg;
            Instantiate(BulletPrefab, transform.position, Quaternion.Euler(0, 0, angle));
            CurrentAmmo--;
            AmmoText.text = CurrentAmmo.ToString();
        }
    }

    IEnumerator ReloadAmmo()
    {
        AmmoText.text = ("...");
        yield return new WaitForSeconds(ReloadTimer);
        CurrentAmmo = MaxAmmo;
        AmmoText.text = CurrentAmmo.ToString();
        IsReloading = false;
    }
    
    public void GetShot()
    {
        Health -= 1;
        if (Health <= 0)
        {
            SceneManager.LoadScene("You Lose");
        }
    }


    IEnumerator GetChilled()
    {
        Health -= 1;
        IsChilled = true;
        yield return new WaitForSeconds(ChillDuration);
        IsChilled = false;
        
        if (Health <= 0)
        {
            SceneManager.LoadScene("You Lose");
        }
    }
}
