using System;




    public class MainScreenMessageEvent : AppEvent
    {

        public string Message;

        public MainScreenMessageEvent(string message)
        {
            Message = message;
        }
    }

    public class PasswordReferenceScreenMessageEvent : AppEvent
    {

        public string Message;

        public PasswordReferenceScreenMessageEvent(string message)
        {
            Message = message;
        }
    }

    public class SettingsScreenMessageEvent : AppEvent
    {

        public string Message;

        public SettingsScreenMessageEvent(string message)
        {
            Message = message;
        }
    }

    public class PasswordInputCompleteEvent : AppEvent { }
    public class NewLogsEvent : AppEvent
    {

        public string Time;
        public string ParticipantName;

        public NewLogsEvent(string participantName)
        {
            this.Time = DateTime.Now.ToString("h-mm-ss");
            ParticipantName = participantName;
        }
    }

    public class LogEntryEvent : AppEvent
    {

        public LogEntry LogEntry;

        public LogEntryEvent(LogEntry entry)
        {
            this.LogEntry = entry;
        }
    }

    public class EndLogsEvent : AppEvent
    {
        public EndLogsEvent()
        {

        }
    }

