using System;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Serialization;
using CommonClassesLib.Model;
using UtilityLibrary.Commands;

namespace FlexiWallWPF.Commands
{
    public class SaveLogCommand : BaseCommand
    {
        public SaveLogCommand()
        {
            CanBeExecuted = true;
        }

        public override void Execute(object parameter)
        {
            var ser = new XmlSerializer(typeof(List<LogEntry>));
            var fileName = "log_" + DateTime.Now.Date.ToShortDateString() + ".xml";
            var writer = XmlWriter.Create(fileName);
            ser.Serialize(writer, Log.Instance.LogEntries);
           
            Log.LogCommandSucessfullyExecuted(this, null, "Sucessfully saved log to \"" + fileName + "\".", LoggingLevel.Notification);
        }
    }
}
