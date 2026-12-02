using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ExitScript : MonoBehaviour
{
    public TextMeshPro ExitText;
    public int EnemyCount = ChaserController.Enemies.Count;
    public int TurretCount = TurretController.Enemies.Count;
    
    void Start()
    {

        EnemyCount = ChaserController.Enemies.Count + TurretController.Enemies.Count;
        ExitText.text = "Enemies Left: " + EnemyCount;
    }
    
    void Update()
    {
        EnemyCount = ChaserController.Enemies.Count + TurretController.Enemies.Count;
        ExitText.text = "Enemies Left: " + EnemyCount;

    }
}
