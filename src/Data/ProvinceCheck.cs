using System.Collections.Generic;
using System.IO;
using GS.Core;

namespace GS.Data
{
    internal static class ProvinceCheck
    {
        public static void Validate(IReadOnlyList<Country> countries)
        {
            var ids = new HashSet<string>();
            foreach (Country country in countries)
            {
                foreach (Province province in country.Provinces)
                {
                    ContentCheck.Unique(ids, province.ProvinceId, "province");
                }
            }

            foreach (Country country in countries)
            {
                foreach (Province province in country.Provinces)
                {
                    CheckNeighbours(province, ids);
                }
            }
        }

        private static void CheckNeighbours(Province province, ISet<string> ids)
        {
            string owner = "province '" + province.ProvinceId + "'";
            foreach (string neighbour in province.NeighbourIds)
            {
                ContentCheck.Known(ids, neighbour, owner);
                if (neighbour == province.ProvinceId)
                {
                    throw new InvalidDataException(owner + " cannot neighbour itself");
                }
            }
        }
    }
}
