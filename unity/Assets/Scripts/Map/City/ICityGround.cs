using UnityEngine;

namespace GS.Unity.Map
{
    internal interface ICityGround
    {
        float HeightAt(Vector2 spot);

        float CoastAt(Vector2 spot);

        float CostAt(Vector2 spot);

        int SeatAt(Vector2 spot);

        Vector2 CoverAt(Vector2 spot);
    }
}
