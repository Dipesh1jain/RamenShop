using UnityEngine;
using System;
using System.Collections.Generic;
using NativeWebSocket;

public class SaberController : MonoBehaviour
{
    private WebSocket wSocket;
    private PlayerProfiler playerProfiler;

    [Header("Coordinate Workspace Scaling")]
    [SerializeField] private float frustumWidth = 16.0f;
    [SerializeField] private float frustumHeight = 9.0f;
    [SerializeField] private float trackingResponsiveness = 60.0f;

    [Header("Single Saber Reference")]
    [SerializeField] private Transform playerSaber;

    [System.Serializable]
    public class HandTelemetryData
    {
        public int id;
        public float x;
        public float y;
        public float vx;
        public float vy;
        public bool slash;
    }

    [System.Serializable]
    public class HandCollectionWrapper
    {
        public List<HandTelemetryData> hands;
    }

    async void Start()
    {
        playerProfiler = GetComponent<PlayerProfiler>();
        wSocket = new WebSocket("ws://localhost:8765");

        wSocket.OnOpen += () => Debug.Log("<color=#4ade80>[NET CONNECTED]</color> Pipeline active.");
        wSocket.OnError += (errMsg) => Debug.LogError($"[NET FAULT] {errMsg}");
        wSocket.OnClose += (closeCode) => Debug.LogWarning($"[NET DISCONNECTED] {closeCode}");
        wSocket.OnMessage += ProcessIncomingTelemetry;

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

    private void ProcessIncomingTelemetry(byte[] rawBytes)
    {
        string jsonText = System.Text.Encoding.UTF8.GetString(rawBytes);
        string wrappedJson = "{\"hands\":" + jsonText + "}";

        try
        {
            HandCollectionWrapper collection = JsonUtility.FromJson<HandCollectionWrapper>(wrappedJson);
            if (collection.hands != null && collection.hands.Count > 0)
            {
                MapPhysicalCoordinatesToWorldSpace(collection.hands[0]);
            }
        }
        catch (Exception ex)
        {
            Debug.LogError($"[DESERIALIZE FAULT] {ex.Message}");
        }
    }

    private void MapPhysicalCoordinatesToWorldSpace(HandTelemetryData data)
    {
        float targetWorldX = (data.x * frustumWidth) - (frustumWidth / 2.0f);
        float targetWorldY = ((1.0f - data.y) * frustumHeight) - (frustumHeight / 2.0f);
        Vector3 freshTargetPosition = new Vector3(targetWorldX, targetWorldY, 0.0f);

        if (playerSaber != null)
        {
            playerSaber.position = Vector3.Lerp(
                playerSaber.position,
                freshTargetPosition,
                Time.deltaTime * trackingResponsiveness
            );

            BoxCollider bladeCollider = playerSaber.GetComponent<BoxCollider>();
            if (bladeCollider != null)
                bladeCollider.enabled = true;

            if (playerProfiler != null)
                playerProfiler.UpdatePlayerTelemetryProfile(data.id, freshTargetPosition, data.vx, data.vy);
        }
    }

    private async void OnApplicationQuit()
    {
        if (wSocket != null)
            await wSocket.Close();
    }
}