using System;
using System.Diagnostics;
using System.Runtime.Versioning;

namespace EnterEventLog
{
    public static class clsEventLog
    {
        private const string SourceName = "Dental Lab Event Logs";
        private const string LogName = "Application";
        public static void LogError(Exception ex)
        {
            try
            {
                if (!EventLog.SourceExists(SourceName))
                {
                    EventLog.CreateEventSource(SourceName, LogName);
                }

                EventLog.WriteEntry(SourceName, ex.ToString(), EventLogEntryType.Error);
            }
            catch (Exception exLog)
            {
                Console.WriteLine("Failed to write to event log: " + exLog.Message);
            }
        }
    }
}