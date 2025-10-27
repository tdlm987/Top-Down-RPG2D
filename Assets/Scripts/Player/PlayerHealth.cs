using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;

public class PlayerHealth : Singleton<PlayerHealth>
{
    public bool isDead { get; private set; }
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private float knockBackThrustAmount = 15f;
    [SerializeField] private float damageRecoveryTime = 1f;
    private Slider healthSlider;
    private int currentHealth;
    private bool canTakeDamage = true;
    private Knockback knockBack;
    private Flash flash;

    const string HEALTH_SLIDER_NAME = "Health Slider";
    const string TOWN_TEXT = "Level1";
    readonly int DEATH_HASH = Animator.StringToHash("Death");
    protected override void Awake()
    {
        base.Awake();
        flash = GetComponent<Flash>();
        knockBack = GetComponent<Knockback>();
    }
    private void Start()
    {
        isDead=false;
        currentHealth = maxHealth;
        UpdateHealthSlider();
    }
    private void OnCollisionStay2D(Collision2D other)
    {
        EnemyAI enemyAI=other.gameObject.GetComponent<EnemyAI>();
        if (enemyAI && canTakeDamage)
        {
            TakeDamage(1,other.transform);
        }
    }
    public void HealPlayer()
    {
        if (currentHealth<maxHealth)
        {
            currentHealth += 1;
            Debug.Log("Mau: " + currentHealth);
            UpdateHealthSlider();
        }
    }
    public void TakeDamage(int damage,Transform hitTransform)
    {
        currentHealth -= damage;
        Debug.Log("Mau: " + currentHealth);
        UpdateHealthSlider();
        if (!canTakeDamage) { return; }
        knockBack.GetKnockedBack(hitTransform, knockBackThrustAmount);
        StartCoroutine(flash.FlashRoutine());
        ScreenShake.Instance.ShakeScreen();
        canTakeDamage = false;
        StartCoroutine(DamageRecoveryRoutine());
        CheckIfPlayerDeath();
    }
    private IEnumerator DamageRecoveryRoutine()
    {
        yield return new WaitForSeconds(damageRecoveryTime);
        canTakeDamage = true;
    }
    private void CheckIfPlayerDeath()
    {
        if(currentHealth<=0 && !isDead)
        {
            Destroy(ActiveWeapon.Instance.gameObject);
            isDead = true;
            GetComponent<Animator>().SetTrigger(DEATH_HASH);
            currentHealth = 0;
            StartCoroutine(DeathLoadSceneRoutine());
        }
    }
    private IEnumerator DeathLoadSceneRoutine()
    {
        yield return new WaitForSeconds(1f);
        Destroy(gameObject);
        SceneManager.LoadScene(TOWN_TEXT);
    }
    private void UpdateHealthSlider()
    {
        if (healthSlider == null)
        {
            healthSlider = GameObject.Find(HEALTH_SLIDER_NAME).GetComponent<Slider>();
        }
        healthSlider.maxValue=maxHealth;
        healthSlider.value = currentHealth;
    }
}
