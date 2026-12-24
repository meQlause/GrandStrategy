using System;
using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.UI
{
    internal sealed class TableLine
    {
        public TableLine(string name, params TableCell[] cells)
        {
            Name = name;
            Cells = cells;
        }

        public string Name { get; }

        public IReadOnlyList<TableCell> Cells { get; }

        public string Icon { get; set; } = string.Empty;

        public Color? Flag { get; set; }

        public bool IsMine { get; set; }

        public Action Open { get; set; }
    }
}
