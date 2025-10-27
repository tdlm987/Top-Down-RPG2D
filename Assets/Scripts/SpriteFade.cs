using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpriteFade : MonoBehaviour
{
    [SerializeField] private float fadeTime = .4f;
    private SpriteRenderer spriteRenderer;
    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    public IEnumerator SlowFadeRoutine()
    {
        float elapedTime = 0;
        float startValue = spriteRenderer.color.a;
        while(elapedTime < fadeTime)
        {
            elapedTime += Time.deltaTime;
            float newAlpha = Mathf.Lerp(startValue,0f,elapedTime/fadeTime);
            spriteRenderer.color=new Color(spriteRenderer.color.r, spriteRenderer.color.g, spriteRenderer.color.b,newAlpha);
            yield return null;
        }
        Destroy(gameObject);
    }
}
