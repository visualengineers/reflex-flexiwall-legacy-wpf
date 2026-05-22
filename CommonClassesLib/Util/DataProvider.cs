using Microsoft.Practices.Prism.PubSubEvents;

namespace CommonClassesLib.Util
{
    public class DataProvider
    {
        private readonly static IEventAggregator EventAgg = new EventAggregator();

        public static DataProvider Instance { get; } = new DataProvider();

        public IEventAggregator EventAggregatorInstance { get { return EventAgg; } }
    }
}