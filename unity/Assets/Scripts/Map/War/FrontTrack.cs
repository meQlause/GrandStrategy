using System;
using GS.Sim;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class FrontTrack
    {
        private const float Edge = 0.0005f;

        private readonly FrontFieldBuilder _builder;
        private string _goalA = string.Empty;
        private string _goalB = string.Empty;
        private string _signature = string.Empty;

        public FrontTrack(string key, FrontReading reading, FrontFieldBuilder builder)
        {
            Key = key;
            Reading = reading;
            _builder = builder;
        }

        public string Key { get; }
        public FrontReading Reading { get; private set; }
        public FrontReading Ahead { get; private set; }
        public float Mix { get; private set; }
        public FrontField Field { get; private set; }
        public float Progress { get; private set; }
        public float Level { get; private set; }
        public bool IsPushedByA { get; private set; } = true;
        public bool IsStalled { get; private set; }
        public bool IsOver { get; set; }

        public FrontForce Pusher => IsPushedByA ? Reading.SideA : Reading.SideB;
        public FrontForce Holder => IsPushedByA ? Reading.SideB : Reading.SideA;

        public bool Follow(FrontReading reading, FrontReading ahead, float mix, float captured)
        {
            Reading = reading;
            Ahead = ahead ?? reading;
            Mix = mix;
            Remember(reading);
            float target = Math.Abs(captured) > 0f ? captured : (float)Ahead.Progress;
            float progress = Mathf.Lerp((float)reading.Progress, target, mix);
            IsStalled = !reading.SideA.CanPush && !reading.SideB.CanPush;
            if (Mathf.Abs(progress) > Edge)
            {
                IsPushedByA = progress > 0f;
            }
            else if (reading.SideA.CanPush != reading.SideB.CanPush)
            {
                IsPushedByA = reading.SideA.CanPush;
            }

            Progress = Mathf.Abs(progress);
            bool isChanged = Rebuild();
            Level = Field != null ? Field.LevelAt(Progress) : 0f;
            return isChanged;
        }

        public float Amount(Func<FrontForce, double> read, bool isPusher)
        {
            bool isSideA = isPusher == IsPushedByA;
            double from = read(isSideA ? Reading.SideA : Reading.SideB);
            double until = read(isSideA ? Ahead.SideA : Ahead.SideB);
            return Mathf.Lerp((float)from, (float)until, Mix);
        }

        private void Remember(FrontReading reading)
        {
            _goalA = reading.SideA.CanPush ? reading.SideA.GoalId : Kept(_goalA, reading.SideB);
            _goalB = reading.SideB.CanPush ? reading.SideB.GoalId : Kept(_goalB, reading.SideA);
        }

        private static string Kept(string goal, FrontForce enemy)
        {
            foreach (string province in enemy.Held)
            {
                if (province == goal)
                {
                    return goal;
                }
            }

            return string.Empty;
        }

        private bool Rebuild()
        {
            string goal = IsPushedByA ? _goalA : _goalB;
            string signature = goal + "|" + Pusher.Held.Count + "|" + Holder.Held.Count + "|" + IsPushedByA;
            if (signature == _signature)
            {
                return false;
            }

            _signature = signature;
            Field = goal.Length > 0 ? _builder.Build(goal, Pusher.Held, Holder.Held) : null;
            return true;
        }
    }
}
