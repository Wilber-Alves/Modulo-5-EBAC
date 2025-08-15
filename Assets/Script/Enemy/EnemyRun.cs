using UnityEngine;

public class EnemyRun : EnemyBase
{
    [Header("Enemy Run Settings")]
    
    public float speed = 5f;

    private void Awake()
    {
        Attack();
    }

    public override void Attack()
    {
        base.Attack();
    }
}
