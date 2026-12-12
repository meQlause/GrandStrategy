using System.Collections.Generic;

namespace GS.Unity.Map
{
    internal sealed class PropRegistry
    {
        public List<PropMover> Movers { get; } = new List<PropMover>();
        public List<PropRotor> Rotors { get; } = new List<PropRotor>();
        public List<PropCrane> Cranes { get; } = new List<PropCrane>();
        public List<PropEmitter> Emitters { get; } = new List<PropEmitter>();
        public List<PropHub> Ports { get; } = new List<PropHub>();
        public List<PropHub> Airports { get; } = new List<PropHub>();

        public void Clear()
        {
            Movers.Clear();
            Rotors.Clear();
            Cranes.Clear();
            Emitters.Clear();
            Ports.Clear();
            Airports.Clear();
        }
    }
}
