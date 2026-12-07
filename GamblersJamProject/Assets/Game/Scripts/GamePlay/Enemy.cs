using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] 
    private EnemyCharacterController enemyCharacterController;
    
    [SerializeField]
    private BasicCharacterController player;


    public void Initialize(BasicCharacterController player)
    {
        this.player = player;
    }

    public void Update()
    {
        enemyCharacterController.UpdateEnemyMovement(player.transform.position);
    }

 
}
