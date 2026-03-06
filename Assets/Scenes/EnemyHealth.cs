using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : Health
{
    public static int LivingEnemyCount;

    private void Awake()
    {
        LivingEnemyCount++;
    }

    protected override void Die()
    {
        LivingEnemyCount--;

        Debug.Log("Enemy died");   // thêm dòng này để kiểm tra enemy chết

        base.Die();
    }
}