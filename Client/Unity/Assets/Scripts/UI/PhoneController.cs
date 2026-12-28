using UnityEngine;

public class PhoneController : MonoBehaviour
{
    [SerializeField] private GameObject phonePanel;

    public void TogglePhone()
    {
        if (phonePanel != null) phonePanel.SetActive(!phonePanel.activeSelf);
    }

    public void OpenContacts() { Debug.Log("Contacts system ready for server contact integration"); }
    public void OpenJobs() { Debug.Log("Job system endpoint ready for server integration"); }
    public void OpenBank() { Debug.Log("Bank API integration: POST /api/bank/transfer"); }
}
