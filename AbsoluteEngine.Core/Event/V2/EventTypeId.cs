using AbsoluteEngine.Core.Event.V1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbsoluteEngine.Core.Event.V2
{
    public record struct EventTypeId(Guid Guid);
}

public interface IEventQueue
{
    public void Enqueue(IEvent e);
}
