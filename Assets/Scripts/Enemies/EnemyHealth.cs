using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int startingHealth = 3;
    [SerializeField] private GameObject deathVFXPrefab;
    [SerializeField] private float knockBackThrust = 15f;
    private int currentHealth;
    private Knockback knockback;
    private Flash flash;
    private void Awake()
    {
        flash=GetComponent<Flash>();
        knockback= GetComponent<Knockback>();
    }
    private void Start()
    {
        currentHealth = startingHealth;
    }
    //Quái bị trừ máu do dính damage
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        knockback.GetKnockedBack(PlayerController1.Instance.transform, knockBackThrust);
        Debug.Log("Máu quái còn: " + currentHealth);
        StartCoroutine(flash.FlashRoutine());
        StartCoroutine(CheckDetectDeathRoutine());
    }
    private IEnumerator CheckDetectDeathRoutine()
    {
        yield return new WaitForSeconds(flash.GetRestoreMatTime());
        DetectDeath();
    }
    //Xóa quái
    public void DetectDeath()
    {
        if (currentHealth <= 0)
        {
            Instantiate(deathVFXPrefab,transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }
}
