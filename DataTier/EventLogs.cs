using System;
using System.Diagnostics;
using System.Runtime.Versioning;

namespace DataTier
{
    public static class clsEventLog
    {
        private const string SourceName = "Dental Lab Event Logs";
        private const string LogName = "Application";
        public static void LogError(Exception ex,string LogState)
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
                Console.WriteLine("Failed to write to event log: "+ LogState + exLog.Message);
            }
        }
    }
}