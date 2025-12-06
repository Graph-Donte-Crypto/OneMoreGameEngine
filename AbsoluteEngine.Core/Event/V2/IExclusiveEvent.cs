using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbsoluteEngine.Core.Event.V2
{
    public interface IExclusiveEvent : IBaseEvent { }
    public interface IExclusiveEvent<TSelf> : IExclusiveEvent, IBaseEvent<TSelf>
        where TSelf : IExclusiveEvent<TSelf>
    { }
}
