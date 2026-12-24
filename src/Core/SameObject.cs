using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace GS.Core
{
    internal sealed class SameObject : IEqualityComparer<object>
    {
        bool IEqualityComparer<object>.Equals(object x, object y) => ReferenceEquals(x, y);

        int IEqualityComparer<object>.GetHashCode(object obj) => RuntimeHelpers.GetHashCode(obj);
    }
}
