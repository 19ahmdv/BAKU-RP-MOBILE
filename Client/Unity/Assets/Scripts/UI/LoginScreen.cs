using UnityEngine;
using UnityEngine.UI;

public class LoginScreen : MonoBehaviour
{
    [SerializeField] private InputField username;
    [SerializeField] private InputField password;
    [SerializeField] private Text status;
    [SerializeField] private AuthApi api;

    public void Register() { StartCoroutine(api.Register(username.text,password.text,OnResult)); }
    public void Login() { StartCoroutine(api.Login(username.text,password.text,OnResult)); }

    private void OnResult(bool success,string message)
    {
        status.text=success ? $"Welcome, {message}" : message;
        if (success)
        {
            gameObject.SetActive(false);
            var realtime = FindObjectOfType<RealtimeClient>();
            if (realtime == null)
            {
                realtime = new GameObject("Realtime").AddComponent<RealtimeClient>();
            }
        }
    }
}
