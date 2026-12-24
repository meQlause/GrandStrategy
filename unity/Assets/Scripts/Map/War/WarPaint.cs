using System.Collections.Generic;
using GS.Sim;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class WarPaint
    {
        public const int SlotCount = 16;
        private const byte Quiet = 32;
        private const byte Settled = 254;
        private const byte Occupied = 255;
        private const int GhostReach = 2;
        private const float Untouched = 0.999f;

        private readonly WarGrid _grid;
        private readonly ProvinceLayout _layout;
        private readonly WorldIdTable _table;
        private readonly Color32[] _codes;
        private readonly ushort[] _values;
        private readonly List<int> _painted = new List<int>();
        private readonly HashSet<string> _covered = new HashSet<string>();
        private readonly Texture2D _codeTexture;
        private readonly Texture2D _fieldTexture;

        public WarPaint(WarGrid grid, ProvinceLayout layout, WorldIdTable table)
        {
            _grid = grid;
            _layout = layout;
            _table = table;
            _codes = new Color32[grid.Width * grid.Height];
            _values = new ushort[_codes.Length];
            _codeTexture = Create(TextureFormat.RGBA32, FilterMode.Point);
            _fieldTexture = Create(TextureFormat.RHalf, FilterMode.Bilinear);
            Shader.SetGlobalTexture("_WarCodeTex", _codeTexture);
            Shader.SetGlobalTexture("_WarFieldTex", _fieldTexture);
        }

        public bool HasGround => _painted.Count > 0;

        public void Repaint(IReadOnlyList<FrontTrack> tracks, WarFrame frame)
        {
            Wipe();
            for (int slot = 1; slot <= tracks.Count && slot < SlotCount; slot++)
            {
                PaintFront(tracks[slot - 1], (byte)slot);
            }

            foreach (GroundReading ground in frame.Moved)
            {
                PaintMoved(ground);
            }

            for (int slot = 1; slot <= tracks.Count && slot < SlotCount; slot++)
            {
                PaintField(tracks[slot - 1].Field, (byte)slot);
            }

            _codeTexture.SetPixels32(_codes);
            _codeTexture.Apply(false);
            _fieldTexture.SetPixelData(_values, 0);
            _fieldTexture.Apply(false);
        }

        private void PaintFront(FrontTrack track, byte slot)
        {
            byte pusher = IndexOf(track.Pusher.CountryId);
            byte holder = IndexOf(track.Holder.CountryId);
            foreach (string province in track.Pusher.Held)
            {
                PaintProvince(province, new Color32(pusher, holder, 0, (byte)(slot + Quiet)), 0f);
            }

            foreach (string province in track.Holder.Held)
            {
                PaintProvince(province, new Color32(pusher, holder, 0, (byte)(slot + Quiet)), 1f);
            }
        }

        private void PaintMoved(GroundReading ground)
        {
            if (!_covered.Contains(ground.ProvinceId) && ground.ControllerId != ground.HomeId)
            {
                byte kind = ground.IsOccupied ? Occupied : Settled;
                byte owner = IndexOf(ground.ControllerId);
                PaintProvince(ground.ProvinceId, new Color32(owner, owner, 0, kind), 0f);
            }
        }

        private void PaintProvince(string provinceId, Color32 code, float value)
        {
            _covered.Add(provinceId);
            code.b = (byte)_layout.CountryOf(provinceId);
            ushort half = Mathf.FloatToHalf(value);
            foreach (int cell in _layout.CellsOf(provinceId))
            {
                Put(cell, code, half);
                if (IsEdge(cell))
                {
                    PaintGhosts(cell, code, half);
                }
            }
        }

        private void PaintGhosts(int cell, Color32 code, ushort half)
        {
            for (int row = -GhostReach; row <= GhostReach; row++)
            {
                for (int col = -GhostReach; col <= GhostReach; col++)
                {
                    int next = _grid.Shift(cell, col, row);
                    if (next >= 0 && _codes[next].a == 0 && _grid.CountryAt(next) != code.b)
                    {
                        Put(next, code, half);
                    }
                }
            }
        }

        private bool IsEdge(int cell)
        {
            int own = _grid.CountryAt(cell);
            for (int side = 1; side < 9; side += 2)
            {
                int next = _grid.Shift(cell, side % 3 - 1, side / 3 - 1);
                if (next >= 0 && _grid.CountryAt(next) != own)
                {
                    return true;
                }
            }

            return false;
        }

        private void PaintField(FrontField field, byte slot)
        {
            if (field == null)
            {
                return;
            }

            FrontWindow window = field.Window;
            for (int index = 0; index < window.Cols * window.Rows; index++)
            {
                int cell = window.CellAt(index);
                if (_codes[cell].a == slot + Quiet)
                {
                    _codes[cell].a = window.Value(index) < Untouched ? slot : _codes[cell].a;
                    _values[cell] = Mathf.FloatToHalf(window.Value(index));
                }
            }
        }

        private void Put(int cell, Color32 code, ushort half)
        {
            _codes[cell] = code;
            _values[cell] = half;
            _painted.Add(cell);
        }

        private void Wipe()
        {
            foreach (int cell in _painted)
            {
                _codes[cell] = default;
                _values[cell] = 0;
            }

            _painted.Clear();
            _covered.Clear();
        }

        private byte IndexOf(string countryId) =>
            _table.TryById(countryId, out WorldCountryEntry entry) ? (byte)entry.index : (byte)0;

        private Texture2D Create(TextureFormat format, FilterMode filter)
        {
            return new Texture2D(_grid.Width, _grid.Height, format, false, true)
            {
                filterMode = filter,
                wrapMode = TextureWrapMode.Clamp,
            };
        }
    }
}
