using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActiveWeapon : Singleton<ActiveWeapon>
{
    public MonoBehaviour CurrentActiveWeapon { get; private set; }
    private PlayerController playerController;
    private float timeBetweenAttacks;
    private bool attackButtonDown,isAttacking=false;
    protected override void Awake()
    {
        playerController = new PlayerController();
        base.Awake();
    }
    private void OnEnable()
    {
        playerController.Combat.Attack.Enable();
    }
    private void OnDisable()
    {
        playerController.Combat.Attack.Disable();
    }
    private void Start()
    {
        playerController.Combat.Attack.started += _ => StartAttacking();
        playerController.Combat.Attack.canceled += _ => StopAttacking();
        AttackCooldown();
    }
    private void Update()
    {
        Attack();
    }
    public void NewWeapon(MonoBehaviour newWeapon)
    {
        CurrentActiveWeapon= newWeapon;
        AttackCooldown();
        timeBetweenAttacks = (CurrentActiveWeapon as IWeapon).GetWeaponInfo().weaponCooldown;
    }
    public void WeaponNull()
    {
        CurrentActiveWeapon = null;
    }
    private void AttackCooldown()
    {
        isAttacking = true;
        StopAllCoroutines();
        StartCoroutine(TimeBetweenAttackRoutine());
    }
    private IEnumerator TimeBetweenAttackRoutine()
    {
        yield return new WaitForSeconds(timeBetweenAttacks);
        isAttacking= false;
    }
    private void StartAttacking()
    {
        attackButtonDown = true;
    }
    private void StopAttacking()
    {
        attackButtonDown = false;
    }
    public void Attack()
    {
        if(attackButtonDown && !isAttacking && CurrentActiveWeapon)
        {
            AttackCooldown();
            (CurrentActiveWeapon as IWeapon).Attack();
        }
    }
}
