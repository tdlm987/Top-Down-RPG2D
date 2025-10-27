using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectitle : MonoBehaviour
{
    [SerializeField] private float moveSpeed;
    [SerializeField] private GameObject particleOnHitPrefabVFX;
    [SerializeField] private bool isEnemyProjectile = false;
    [SerializeField] private float projectileRange = 10f;
    private Vector3 startPosition;
    private void Start()
    {
        startPosition = transform.position;
    }
    private void Update()
    {
        MoveProjectitle();
        DetectFireDistance();
    }
    public void UpdateProjectitleRange(float projectileRange)
    {
        this.projectileRange = projectileRange;
    }
    public void UpdateMoveSpeed(float moveSpeed)
    {
        this.moveSpeed = moveSpeed;
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        EnemyHealth enemyHealth=other.gameObject.GetComponent<EnemyHealth>();
        Indestructable indestructible=other.gameObject.GetComponent<Indestructable>();
        PlayerHealth playerHealth=other.gameObject.GetComponent<PlayerHealth>();
        if(!other.isTrigger && (enemyHealth || indestructible || playerHealth))
        {
            if(playerHealth && isEnemyProjectile || (enemyHealth && !isEnemyProjectile))
            {
                playerHealth?.TakeDamage(1, transform);
                enemyHealth?.TakeDamage(1);
                Instantiate(particleOnHitPrefabVFX, transform.position, transform.rotation);
                Destroy(gameObject);
            }
            else if(!other.isTrigger && indestructible)
            {
                Instantiate(particleOnHitPrefabVFX, transform.position, transform.rotation);
                Destroy(gameObject);
            }
        }
    }
    public void DetectFireDistance()
    {
        if(Vector3.Distance(transform.position,startPosition) > projectileRange)
        {
            Destroy(gameObject);
        }
    }
    private void MoveProjectitle()
    {
        transform.Translate(Vector3.right * Time.deltaTime * moveSpeed);
    }
}
