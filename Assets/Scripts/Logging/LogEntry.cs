using System;

public class LogEntry
{

    public string Time;
    public string ParticipantName;
    public int Round;
    public int Progress;
    public string Shape;
    public LogType Type;
    public string Value;

    public LogEntry(string participantName, int round, int progress, string shape, LogType type, string value)
    {
        this.Time = DateTime.Now.ToString("h-mm-ss");
        this.ParticipantName = participantName;
        this.Round = round;
        this.Progress = progress;
        this.Shape = shape;
        this.Type = type;
        this.Value = value;

    }
}

public enum LogType
{
    PasswordSubmit,
    VoxelSelect,
    RoundComplete,
    ExperimentComplete,
    Pose,
    ThumbstickPose
}