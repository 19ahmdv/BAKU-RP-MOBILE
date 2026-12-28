using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class AuthApi : MonoBehaviour
{
    public static string BaseUrl = "http://localhost:8080";
    public static string Token;

    [Serializable]
    private class Credentials { public string username; public string password; }
    [Serializable]
    private class AuthResult { public string token; public AuthUser user; }
    [Serializable]
    private class AuthUser { public string id; public string username; public string role; }
    [Serializable]
    private class ErrorResult { public string error; }

    public IEnumerator Register(string username, string password, Action<bool,string> callback)
    {
        yield return Request("api/auth/register", username, password, callback);
    }

    public IEnumerator Login(string username, string password, Action<bool,string> callback)
    {
        yield return Request("api/auth/login", username, password, callback);
    }

    private IEnumerator Request(string path, string username, string password, Action<bool,string> callback)
    {
        var body = JsonUtility.ToJson(new Credentials { username = username, password = password });
        using var request = new UnityWebRequest($"{BaseUrl}/{path}", "POST");
        request.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(body));
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");
        yield return request.SendWebRequest();
        if (request.result != UnityWebRequest.Result.Success)
        {
            var error = "Server unavailable";
            if (!string.IsNullOrEmpty(request.downloadHandler.text))
            {
                try { error = JsonUtility.FromJson<ErrorResult>(request.downloadHandler.text).error; } catch {}
            }
            callback(false, error);
            yield break;
        }
        var result = JsonUtility.FromJson<AuthResult>(request.downloadHandler.text);
        Token = result.token;
        PlayerPrefs.SetString("baku.token", Token);
        PlayerPrefs.SetString("baku.username", result.user.username);
        PlayerPrefs.Save();
        callback(true, result.user.username);
    }
}
