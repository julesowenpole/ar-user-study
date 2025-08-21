using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;

public class ParticipantIDManager : MonoBehaviour
{
    public static ParticipantIDManager Instance { get; private set; }

    private string participantID = "000";

    public string ParticipantID => participantID;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        LoadParticipantID();
    }

    private void LoadParticipantID()
    {
        string idFilePath = Path.Combine(Application.persistentDataPath, "participant.txt");

        if (File.Exists(idFilePath))
        {
            string idFromFile = File.ReadAllText(idFilePath).Trim();

            if (Regex.IsMatch(idFromFile, @"^0[0-3][0-9]$"))
            {
                participantID = idFromFile;
                Debug.Log("Loaded participant ID: " + participantID);
            }
            else
            {
                Debug.LogWarning("Invalid participant ID format. Using default.");
            }
        }
        else
        {
            Debug.Log("participant.txt not found. Using default ID.");
        }
    }
}
