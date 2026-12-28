using System;
using System.Collections.Generic;
using NativeWebSocket;
using UnityEngine;

public class RealtimeClient : MonoBehaviour
{
    public static RealtimeClient Instance { get; private set; }
    public Action<string,Vector3,float> OnRemoteMove;
    public Action<string,string,string> OnChat;
    public Action<string,Vector3,Vector3> OnVehicleSync;

    private WebSocket socket;
    private bool authenticated;

    [Serializable] private class AuthMessage { public string type = "auth"; public string token; }
    [Serializable] private class MoveMessage { public string type = "move"; public float x; public float y; public float z; public float yaw; }
    [Serializable] private class ChatMessage { public string type = "chat"; public string text; }

    [Serializable] private class VectorDto { public float x; public float y; public float z; }
    [Serializable] private class PlayerDto { public string id; public string username; public VectorDto position; public float yaw; }
    [Serializable] private class SnapshotDto { public PlayerDto[] players; }
    [Serializable] private class MoveDto { public string id; public VectorDto position; public float yaw; }
    [Serializable] private class ChatDto { public string id; public string username; public string text; }

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private async void Start()
    {
        var wsUrl = AuthApi.BaseUrl.Replace("http://","ws://").Replace("https://","wss://") + "/ws";
        socket = new WebSocket(wsUrl);
        socket.OnOpen += () =>
        {
            var token = string.IsNullOrEmpty(AuthApi.Token) ? PlayerPrefs.GetString("baku.token") : AuthApi.Token;
            _ = socket.SendText(JsonUtility.ToJson(new AuthMessage { token = token }));
        };
        socket.OnMessage += bytes =>
        {
            var json = System.Text.Encoding.UTF8.GetString(bytes);
            HandleMessage(json);
        };
        socket.OnError += error => Debug.LogWarning($"Realtime error: {error}");
        await socket.Connect();
    }

    private void Update() { socket?.DispatchMessageQueue(); }

    private void HandleMessage(string json)
    {
        if (json.Contains("\"type\":\"snapshot\""))
        {
            var snapshot = JsonUtility.FromJson<SnapshotDto>(json);
            if (snapshot?.players == null) return;
            foreach (var player in snapshot.players)
            {
                if (player != null) OnRemoteMove?.Invoke(player.id, Dto(player.position), player.yaw);
            }
        }
        else if (json.Contains("\"type\":\"move\""))
        {
            var move = JsonUtility.FromJson<MoveDto>(json);
            OnRemoteMove?.Invoke(move.id, Dto(move.position), move.yaw);
        }
        else if (json.Contains("\"type\":\"chat\""))
        {
            var chat = JsonUtility.FromJson<ChatDto>(json);
            OnChat?.Invoke(chat.id, chat.username, chat.text);
        }
    }

    public async void SendMove(Vector3 position, float yaw)
    {
        if (socket?.State != WebSocketState.Open) return;
        await socket.SendText(JsonUtility.ToJson(new MoveMessage { x=position.x,y=position.y,z=position.z,yaw=yaw }));
    }

    public async void SendChat(string text)
    {
        if (socket?.State != WebSocketState.Open) return;
        await socket.SendText(JsonUtility.ToJson(new ChatMessage { text=text }));
    }

    private Vector3 Dto(VectorDto dto) { return dto == null ? Vector3.zero : new Vector3(dto.x,dto.y,dto.z); }

    private async void OnDestroy()
    {
        if (socket != null) await socket.Close();
    }
}
