using System.Collections;
using Unity.Profiling;
using UnityEngine;

namespace GS.Unity.Map
{
    internal static class MapCapturePerf
    {
        private const int SampleFrames = 90;
        private const float NanosPerMilli = 1000000f;

        public static IEnumerator Sample(string shotName)
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = -1;
            using ProfilerRecorder batches = Start("Batches Count");
            using ProfilerRecorder calls = Start("Draw Calls Count");
            using ProfilerRecorder triangles = Start("Triangles Count");
            float start = Time.realtimeSinceStartup;
            for (int frame = 0; frame < SampleFrames; frame++)
            {
                yield return null;
            }

            float millis = (Time.realtimeSinceStartup - start) * 1000f / SampleFrames;
            Debug.Log(
                $"PERF {shotName} frame_ms={millis:F2} batches={batches.LastValue} "
                    + $"draw_calls={calls.LastValue} triangles={triangles.LastValue}"
            );
        }

        private static ProfilerRecorder Start(string counter)
        {
            return ProfilerRecorder.StartNew(ProfilerCategory.Render, counter);
        }
    }
}
