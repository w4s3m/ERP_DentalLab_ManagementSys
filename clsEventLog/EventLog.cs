using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnterEventLog
{
    public static class clsEventLog
    {

        private const string SourceName = "Dental Lab Exception History";

        public static void LogError(Exception ex)
        {
            if (!System.Diagnostics.EventLog.SourceExists(SourceName))
                System.Diagnostics.EventLog.CreateEventSource(SourceName, "Application");
            try
            {
                EventLog.WriteEntry(SourceName, ex.ToString(), EventLogEntryType.Error);
            }
            catch
            {
                Console.WriteLine("Failed to write to event log.");
            }
        }

    }
}
