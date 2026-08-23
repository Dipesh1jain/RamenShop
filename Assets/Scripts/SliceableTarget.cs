using UnityEngine;

public class SliceableTarget : MonoBehaviour
{
    private bool isSliced = false;
    private float aliveTimer = 0.0f;

    public void Slice()
    {
        if (isSliced) return;
        isSliced = true;

        // 1. Disable own 2D collider immediately so no further hits register
        Collider2D mainCol = GetComponent<Collider2D>();
        if (mainCol != null) mainCol.enabled = false;

        // 2. Fetch original material safely
        Material parentMat = null;
        Renderer parentRend = GetComponent<Renderer>();
        if (parentRend != null)
        {
            parentMat = parentRend.sharedMaterial;
        }

        Vector3 spawnCenter = transform.position;

        // 3. Spawn 2D flying split pieces
        for (int i = -1; i <= 1; i += 2)
        {
            GameObject half = GameObject.CreatePrimitive(PrimitiveType.Quad);
            half.transform.position = spawnCenter + (Vector3.right * i * 0.25f);
            half.transform.localScale = Vector3.one * 0.5f;

            // Immediately destroy 3D collider before adding 2D physics
            Collider col3D = half.GetComponent<Collider>();
            if (col3D != null)
            {
                DestroyImmediate(col3D);
            }

            // Assign material visual
            if (parentMat != null)
            {
                Renderer halfRend = half.GetComponent<Renderer>();
                if (halfRend != null)
                {
                    halfRend.sharedMaterial = parentMat;
                }
            }

            // Attach and configure 2D Rigidbody safely
            Rigidbody2D rb = half.AddComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.gravityScale = 2f;
                rb.linearVelocity = new Vector2(i * 4f, 5f);
                rb.AddTorque(-i * 20f);
            }

            Destroy(half, 1.2f);
        }

        // 4. Destroy parent target object
        Destroy(gameObject);
    }

    private void Update()
    {
        aliveTimer += Time.deltaTime;

        if (aliveTimer > 1.5f && transform.position.y < -8f)
        {
            Destroy(gameObject);
        }
    }
}