using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbsoluteEngine.Core.Event.V2
{
    public interface IEvent : IInternalEvent
    {
        public static abstract EventTypeId EventTypeId { get; set; }
        public static abstract string CommonName { get; set; }
    }

    public interface IEvent<TSelf> : IEvent
        where TSelf : IEvent<TSelf>
    {
        static EventTypeId IEvent.EventTypeId { get; set; } = new(Guid.NewGuid());
        static string IEvent.CommonName { get; set; } = typeof(TSelf).Name;
    }
}
