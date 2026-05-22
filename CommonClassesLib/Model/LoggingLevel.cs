using UtilityLibrary.EnumUtilities;

namespace CommonClassesLib.Model
{
    public enum LoggingLevel : uint
    {
        [StringValue("Debug")]
        Debug = 0,

        [StringValue("Trace")]
        Trace = 1,

        [StringValue("Notification")]
        Notification = 2,

        [StringValue("Warning")]
        Warning = 3,

        [StringValue("Error")]
        Error = 4,

        [StringValue("Exception")]
        Exception = 5
    };
}
