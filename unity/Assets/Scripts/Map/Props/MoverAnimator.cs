using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class MoverAnimator
    {
        private const float ArcPower = 0.6f;

        private readonly PropMaterials _materials;
        private readonly PropBatch _batch;
        private readonly MapAnimConfig _anim;
        private readonly UnitDrawer _units;
        private PropRegistry _registry;

        public MoverAnimator(PropMaterials materials, PropBatch batch, MapAnimConfig anim, UnitDrawer units)
        {
            _units = units;
            _materials = materials;
            _batch = batch;
            _anim = anim;
        }

        public void Animate(PropRegistry registry, float time)
        {
            _registry = registry;
            foreach (PropMover mover in registry.Movers)
            {
                AddMover(mover, time);
            }

            foreach (PropMover mover in registry.Traffic)
            {
                AddTraveller(mover, time);
            }

            foreach (PropRotor rotor in registry.Rotors)
            {
                if (!_batch.IsSeen(rotor.Hub))
                {
                    continue;
                }

                Quaternion spin =
                    Quaternion.Euler(0f, rotor.Yaw, 0f)
                    * Quaternion.Euler(time * _anim.rotorSpin + rotor.Phase * Mathf.Rad2Deg, 0f, 0f);
                _batch.Add(rotor.Mesh, _materials.Free, Matrix4x4.TRS(rotor.Hub, spin, Vector3.one * rotor.Scale));
            }

            foreach (PropCrane crane in registry.Cranes)
            {
                AddCrane(crane, time);
            }
        }

        private void AddCrane(PropCrane crane, float time)
        {
            if (!_batch.IsSeen(crane.Origin))
            {
                return;
            }

            float pace = _registry.Quiet(crane.Origin, crane.Phase) > 0f ? time * crane.Speed : 0f;
            float slide = Mathf.Sin((pace + crane.Phase) * Mathf.PI * 2f) * crane.Span * 0.5f;
            Quaternion turn = Quaternion.Euler(0f, crane.Yaw, 0f);
            Vector3 position = crane.Origin + turn * new Vector3(slide, 0f, 0f);
            position.y = crane.Origin.y;
            _batch.Add(crane.Mesh, _materials.Pad, Matrix4x4.TRS(position, turn, Vector3.one * crane.Scale));
        }

        private void AddMover(PropMover mover, float time)
        {
            Vector3 span = mover.End - mover.From;
            float length = Mathf.Max(span.magnitude, 0.0001f);
            float progress = time * mover.Speed / length + mover.Phase;
            bool isForward = Mathf.FloorToInt(progress) % 2 == 0;
            float fraction = progress - Mathf.Floor(progress);
            float along = isForward ? fraction : 1f - fraction;
            Vector3 heading = (isForward ? span : -span) / length;
            Vector3 right = new Vector3(heading.z, 0f, -heading.x);
            Vector3 position = mover.From + span * along + right * mover.Lateral;
            position.y = mover.Base + Height(mover, along);
            float quiet = _registry.Quiet(position, mover.Phase);
            if (quiet <= 0f || !_batch.IsSeen(position))
            {
                return;
            }

            float yaw = Mathf.Atan2(-heading.z, heading.x) * Mathf.Rad2Deg;
            if (mover.Look != null)
            {
                _units.Draw(mover, position, yaw);
                return;
            }

            Vector3 size = Vector3.one * (mover.Scale * quiet);
            Matrix4x4 world = Matrix4x4.TRS(position, Quaternion.Euler(0f, yaw, 0f), size);
            _batch.Add(mover.Mesh, mover.IsFree ? _materials.Free : _materials.Net, world);
        }

        private void AddTraveller(PropMover mover, float time)
        {
            int spans = mover.Path.Length - 1;
            float length = Mathf.Max((mover.Path[1] - mover.Path[0]).magnitude * spans, 0.0001f);
            float place = Mathf.PingPong((time * mover.Speed / length) + mover.Phase, 1f) * spans;
            int index = Mathf.Min((int)place, spans - 1);
            Vector3 heading = (mover.Path[index + 1] - mover.Path[index]).normalized;
            float turn = Mathf.Repeat((time * mover.Speed / length) + mover.Phase, 2f) < 1f ? 1f : -1f;
            Vector3 right = new Vector3(heading.z, 0f, -heading.x) * turn;
            Vector3 position = Vector3.Lerp(mover.Path[index], mover.Path[index + 1], place - index);
            position += right * mover.Lateral;
            float quiet = _registry.Quiet(position, mover.Phase);
            if (quiet > 0f && _batch.IsSeen(position))
            {
                Quaternion facing = Quaternion.LookRotation(heading * turn) * Quaternion.Euler(0f, -90f, 0f);
                Vector3 size = Vector3.one * (mover.Scale * quiet);
                _batch.Add(mover.Mesh, _materials.Free, Matrix4x4.TRS(position, facing, size));
            }
        }

        private float Height(PropMover mover, float along)
        {
            if (!mover.IsFree)
            {
                return 0f;
            }

            float arc = mover.Altitude > 0f ? Mathf.Pow(Mathf.Sin(Mathf.PI * along), ArcPower) * mover.Altitude : 0f;
            return _anim.waterLift + arc;
        }
    }
}
