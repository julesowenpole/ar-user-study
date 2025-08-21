using UnityEngine;
using System.IO;
using System.Xml;
using System;
using System.Collections;


public class CsvLogger : MonoBehaviour
{

    private string directory;
    private string logFilePath;

    void Awake()
    {

        directory = Application.persistentDataPath + "/Study1Logs" + logFilePath;
        if (!Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        EventManager.Instance.AddListener<NewLogsEvent>(CreateNewLogFile);
        EventManager.Instance.AddListener<LogEntryEvent>(CreateLogEntry);
        EventManager.Instance.AddListener<EndLogsEvent>(EndLog);
    }

    private void CreateNewLogFile(NewLogsEvent e)
    {
        //create xml file
        XmlWriterSettings wrapperSettings = new XmlWriterSettings();
        wrapperSettings.Indent = true;

        logFilePath = Path.Combine(directory, "log_" + e.ParticipantName + e.Time + ".txt");

        string message = "Time; Participant; Mode; Round; Progress; Shape; Type; Value";

        try
        {
            using (StreamWriter sw = File.AppendText(logFilePath))
            {
                sw.WriteLine(message);
            }
        }
        catch (Exception ex)
        {
            // Debug.LogException(ex, this);
        }

    }

    private void CreateLogEntry(LogEntryEvent e)
    {
        LogEntry entry = e.LogEntry;
        float time = Time.time;
        string message = time + ";" +
                         entry.ParticipantName + ";" +
                         entry.Round + ";" +
                         entry.Progress + ";" +
                         entry.Shape + ";" +
                         entry.Type + ";" +
                         entry.Value;

        try
        {
            using (StreamWriter sw = File.AppendText(logFilePath))
            {
                sw.WriteLine(message);
            }
        }
        catch (Exception ex)
        {
            // Debug.LogException(ex, this);
        }
    }

    private void EndLog(EndLogsEvent e)
    {
        // GlobalVars.Instance.logFile.Close();
    }


}
