using UnityEngine;
using System.Collections;

public class Target2D : MonoBehaviour
{
    private bool isHit = false;

    public void OnHit()
    {
        if (isHit) return;
        isHit = true;

        // Disable collider immediately
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        StartCoroutine(ExplodeEffect());
    }

    private IEnumerator ExplodeEffect()
    {
        // 1. Flash color to green/yellow
        Renderer rend = GetComponent<Renderer>();
        if (rend != null)
        {
            rend.material.color = Color.green;
        }

        // 2. Pop scale up
        transform.localScale = transform.localScale * 1.5f;

        yield return new WaitForSeconds(0.12f);

        Destroy(gameObject);
    }
}