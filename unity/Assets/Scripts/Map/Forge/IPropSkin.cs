using UnityEngine;

namespace GS.Unity.Map
{
    internal interface IPropSkin
    {
        bool HasCranes { get; }

        int LodAt(Matrix4x4 world, LodView view);

        PropBody Body(int lod, Material kit);
    }
}
