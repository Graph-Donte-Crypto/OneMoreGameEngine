using AbsoluteEngine.Core.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbsoluteEngine.Core.Event.V2
{
    public interface IReadEvent : IBaseEvent { }
    public interface IReadEvent<TSelf> : IReadEvent, IBaseEvent<TSelf>
        where TSelf : IReadEvent<TSelf>
    { }
}
