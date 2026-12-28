using System.Collections.Generic;
using UnityEngine;

public class RemotePlayerManager : MonoBehaviour
{
    private readonly Dictionary<string,Transform> players = new Dictionary<string,Transform>();

    private void OnEnable()
    {
        Invoke(nameof(Subscribe),0.1f);
    }

    private void Subscribe()
    {
        if (RealtimeClient.Instance == null) return;
        RealtimeClient.Instance.OnRemoteMove = (id,position,yaw) =>
        {
            if (!players.TryGetValue(id,out var player) || player == null)
            {
                var remote = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                remote.name="Remote_"+id;
                remote.AddComponent<RemotePlayerInterpolator>();
                players[id]=remote.transform;
            }
            players[id].GetComponent<RemotePlayerInterpolator>().SetTarget(position,Quaternion.Euler(0,yaw,0));
        };
    }
}

public class RemotePlayerInterpolator : MonoBehaviour
{
    private Vector3 targetPosition;
    private Quaternion targetRotation;
    private void Update()
    {
        transform.position=Vector3.Lerp(transform.position,targetPosition,12f*Time.deltaTime);
        transform.rotation=Quaternion.Slerp(transform.rotation,targetRotation,12f*Time.deltaTime);
    }
    public void SetTarget(Vector3 position,Quaternion rotation) { targetPosition=position;targetRotation=rotation; }
}
