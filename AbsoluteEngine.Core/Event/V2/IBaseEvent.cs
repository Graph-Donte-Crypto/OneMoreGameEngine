using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbsoluteEngine.Core.Event.V2
{
    public interface IBaseEvent
    {
        public static abstract EventTypeId EventTypeId { get; set; }
        public static abstract string CommonName { get; set; }
    }

    public interface IBaseEvent<TSelf> : IBaseEvent
        where TSelf : IBaseEvent<TSelf>
    {
        static EventTypeId IBaseEvent.EventTypeId { get; set; } = new(Guid.NewGuid());
        static string IBaseEvent.CommonName { get; set; } = typeof(TSelf).Name;
    }
}
