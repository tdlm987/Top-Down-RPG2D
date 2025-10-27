using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shooter : MonoBehaviour,IEnemy
{
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private float bulletMoveSpeed;
    [SerializeField] private int burstCount;
    [SerializeField] private int projectitlesPerBurst;
    [SerializeField] [Range(0,359)] private float angleSpread;
    [SerializeField] private float startDistance = 1f;
    [SerializeField] private float timeBetweenBursts;
    [SerializeField] private float restTime = 1f;
    [SerializeField] private bool stagger;
    [Tooltip("Stagger must be enabled for oscillate to function properly.")]
    [SerializeField] private bool oscillate;
    private bool isShooting = false;

    private void OnValidate()
    {
        if (oscillate) { oscillate = true; }
        if (!oscillate) { oscillate = false; }
        if (projectitlesPerBurst < 1) { projectitlesPerBurst = 1; }
        if (burstCount<1) { burstCount = 1; }
        if (timeBetweenBursts<0.1f) { timeBetweenBursts = 0.1f; }
        if (restTime<0.1f) { restTime = 0.1f; }
        if (startDistance<0.1f) { startDistance = 0.1f; }
        if (angleSpread==0) { projectitlesPerBurst = 1; }
        if (bulletMoveSpeed <=0) { bulletMoveSpeed = 0.1f; }
    }
    public void Attack()
    {
        if (!isShooting)
        {
            StartCoroutine(ShootRoutine());
        }
    }
    private IEnumerator ShootRoutine()
    {
        isShooting = true;
        float startAngle, currentAngle, angleStep,endAngle;
        float timeBetweetProjectitle = 0f;
        TargetConeOfInfluence(out startAngle, out currentAngle, out angleStep,out endAngle);
        if(stagger) { timeBetweetProjectitle = timeBetweenBursts / projectitlesPerBurst; }
        for (int i = 0;i<burstCount; i++)
        {
            if (!oscillate)
            {
                TargetConeOfInfluence(out startAngle, out currentAngle, out angleStep, out endAngle);
            }
            if(oscillate && i % 2 != 1)
            {
                TargetConeOfInfluence(out startAngle, out currentAngle, out angleStep, out endAngle);

            }else if (oscillate)
            {
                currentAngle=endAngle;
                endAngle=startAngle;
                startAngle=currentAngle;
                angleStep *= -1;
            }
            for(int j = 0;j<projectitlesPerBurst;j++)
            {
                Vector2 pos = FindBulletSpawnPos(currentAngle);
                GameObject newBullet= Instantiate(bulletPrefab,pos,Quaternion.identity);
                newBullet.transform.right = newBullet.transform.position-transform.position;
                if (newBullet.TryGetComponent(out Projectitle projectitle))
                {
                    projectitle.UpdateMoveSpeed(bulletMoveSpeed);
                }
                currentAngle += angleStep;
                if (stagger) { yield return new WaitForSeconds(timeBetweetProjectitle); }
            }
            currentAngle = startAngle;
            if (!stagger) { yield return new WaitForSeconds(timeBetweenBursts); }
        }
        yield return new WaitForSeconds(restTime);
        isShooting=false;
    }
    private void TargetConeOfInfluence(out float startAngle, out float currentAngle, out float angleStep,out float endAngle)
    {
        Vector2 targetDirection = PlayerController1.Instance.transform.position - transform.position;
        float targetAngle = Mathf.Atan2(targetDirection.y, targetDirection.x) * Mathf.Rad2Deg;
        startAngle = targetAngle;
        endAngle = targetAngle;
        currentAngle = startAngle;
        float halfAngleSpread = 0f;
        angleStep = 0;
        if (angleSpread != 0)
        {
            angleStep = angleSpread / (projectitlesPerBurst - 1);
            halfAngleSpread = angleSpread / 2f;
            startAngle = targetAngle - halfAngleSpread;
            endAngle=targetAngle+halfAngleSpread;
            currentAngle=startAngle;
        }
    }
    private Vector2 FindBulletSpawnPos(float currentAngle)
    {
        float x= transform.position.x+startDistance*Mathf.Cos(currentAngle*Mathf.Deg2Rad);
        float y = transform.position.y + startDistance * Mathf.Sin(currentAngle * Mathf.Deg2Rad);
        Vector2 pos = new Vector2(x, y);
        return pos;
    }
}
