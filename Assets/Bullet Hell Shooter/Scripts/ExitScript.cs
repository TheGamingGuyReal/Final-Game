using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitScript : MonoBehaviour
{
    public TextMeshPro ExitText;
    public int EnemyCount = ChaserController.Enemies.Count;
    public int TurretCount = TurretController.Enemies.Count;
    public int BarricadeCount = BarricadeController.Enemies.Count;
    public int SnowballCount = SnowballController.Enemies.Count;
    public int BruiserCount = BruiserController.Enemies.Count;
    public int RandomCount = RandomController.Enemies.Count;
    public int BossCount = BossController.Enemies.Count;
    public float Timer;
    
    void Start()
    {

        EnemyCount = ChaserController.Enemies.Count + TurretController.Enemies.Count + BarricadeController.Enemies.Count + SnowballController.Enemies.Count + BruiserController.Enemies.Count + RandomController.Enemies.Count + BossController.Enemies.Count;
        ExitText.text = "Enemies Left: " + EnemyCount;
    }
    
    void Update()
    {
        EnemyCount = ChaserController.Enemies.Count + TurretController.Enemies.Count + BarricadeController.Enemies.Count + SnowballController.Enemies.Count + BruiserController.Enemies.Count + RandomController.Enemies.Count + BossController.Enemies.Count;
        ExitText.text = "Enemies Left: " + EnemyCount;
        if (EnemyCount <= 0)
        {
            Timer += Time.deltaTime;

            if (Timer >= 2)
            {
                Victory();
            }
        }
    }


    public void Victory()
    {
        SceneManager.LoadScene("You Win");
    }
}
