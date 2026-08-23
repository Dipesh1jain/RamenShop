using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using NativeWebSocket;

public class GunController : MonoBehaviour
{
    private WebSocket wSocket;

    [Header("Scene Camera & UI")]
    [SerializeField] private Camera gameCamera;
    [SerializeField] private RectTransform canvasRect;
    [SerializeField] private RectTransform uiCrosshair;
    [SerializeField] private float raycastDistance = 100f;

    [System.Serializable]
    public class GunTelemetry
    {
        public float aimX;
        public float aimY;
        public bool isGun;
        public bool fire;
    }

    [System.Serializable]
    public class GunPayloadWrapper
    {
        public List<GunTelemetry> items;
    }

    async void Start()
    {
        if (gameCamera == null)
        {
            gameCamera = Camera.main != null ? Camera.main : FindFirstObjectByType<Camera>();
        }

        wSocket = new WebSocket("ws://localhost:8765");
        wSocket.OnOpen += () => Debug.Log("<color=#4ade80>[GUN ENGINE ONLINE]</color>");
        wSocket.OnError += (errMsg) => Debug.LogError($"[NET ERROR] {errMsg}");
        wSocket.OnClose += (code) => Debug.LogWarning($"[NET CLOSED] {code}");
        wSocket.OnMessage += HandleIncomingTelemetry;

        await wSocket.Connect();
    }

    void Update()
    {
#if !UNITY_WEBGL || UNITY_EDITOR
        if (wSocket != null && wSocket.State == WebSocketState.Open)
        {
            wSocket.DispatchMessageQueue();
        }
#endif
    }

    private void HandleIncomingTelemetry(byte[] rawBytes)
    {
        if (rawBytes == null || rawBytes.Length == 0) return;

        string jsonText = System.Text.Encoding.UTF8.GetString(rawBytes).Trim();
        if (string.IsNullOrEmpty(jsonText) || jsonText == "[]") return;

        string wrappedJson;
        if (jsonText.StartsWith("["))
        {
            wrappedJson = "{\"items\":" + jsonText + "}";
        }
        else if (jsonText.StartsWith("{") && !jsonText.Contains("\"items\""))
        {
            wrappedJson = "{\"items\":[" + jsonText + "]}";
        }
        else
        {
            wrappedJson = jsonText;
        }

        GunPayloadWrapper payload = null;

        try
        {
            payload = JsonUtility.FromJson<GunPayloadWrapper>(wrappedJson);
        }
        catch (Exception)
        {
            return;
        }

        if (payload != null && payload.items != null && payload.items.Count > 0)
        {
            if (payload.items[0] != null)
            {
                UpdateGun(payload.items[0]);
            }
        }
    }

    private void UpdateGun(GunTelemetry data)
    {
        if (uiCrosshair == null) return;

        // Position crosshair using screen pixel coordinates
        float screenX = data.aimX * Screen.width;
        float screenY = (1.0f - data.aimY) * Screen.height;
        Vector2 targetScreenPos = new Vector2(screenX, screenY);

        uiCrosshair.position = Vector2.Lerp(uiCrosshair.position, targetScreenPos, Time.deltaTime * 60f);

        Image crosshairImg = uiCrosshair.GetComponent<Image>();
        if (crosshairImg != null)
        {
            crosshairImg.color = data.fire ? Color.yellow : Color.red;
        }

        if (data.fire)
        {
            ShootUniversalRaycast(uiCrosshair.position);
        }
    }

    private void ShootUniversalRaycast(Vector3 screenPixelPos)
    {
        if (gameCamera == null) return;

        Ray ray = gameCamera.ScreenPointToRay(screenPixelPos);

        // 1. Check standard 3D Colliders (Spheres / Mesh colliders)
        RaycastHit hit;
        if (Physics.SphereCast(ray, 1.2f, out hit, raycastDistance))
        {
            TriggerHit(hit.collider.gameObject);
            return;
        }

        // 2. Fallback check for 2D colliders
        RaycastHit2D hit2D = Physics2D.GetRayIntersection(ray, Mathf.Infinity);
        if (hit2D.collider != null)
        {
            TriggerHit(hit2D.collider.gameObject);
            return;
        }

        Debug.Log("<color=#ef4444>[SHOT MISSED]</color>");
    }

    private void TriggerHit(GameObject hitObj)
    {
        Debug.Log($"<color=#22c55e>[DIRECT HIT]</color> Target: {hitObj.name}");

        Target2D target2D = hitObj.GetComponent<Target2D>();
        if (target2D != null)
        {
            target2D.OnHit();
            return;
        }

        SliceableTarget sliceable = hitObj.GetComponent<SliceableTarget>();
        if (sliceable != null)
        {
            sliceable.Slice();
            return;
        }

        Destroy(hitObj);
    }

    private async void OnApplicationQuit()
    {
        if (wSocket != null && wSocket.State == WebSocketState.Open)
        {
            try { await wSocket.Close(); } catch (Exception) { }
        }
    }
}