using System;
using System.Collections.Generic;
using System.Linq;
using GS.Sim;
using GS.Unity.Sim;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class CrisisBook
    {
        private const string DebtScene = "krisis_utang";
        private const string RefugeeScene = "pengungsi";
        private const string RebelScene = "wilayah_pemberontak";
        private const string CapitalScene = "perang_ibu_kota";
        private const string BorderPlace = "border";
        private const float LeastPower = 0.35f;

        private readonly GameSession _session;
        private readonly CrisisStageConfig _config;
        private readonly List<CrisisCase> _cases = new List<CrisisCase>();
        private readonly CrisisProvinces _provinces = new CrisisProvinces();

        public CrisisBook(GameSession session, CrisisStageConfig config)
        {
            _session = session;
            _config = config;
            Read();
        }

        public IReadOnlyList<CrisisCase> Cases => _cases;
        public int Era { get; private set; }
        public long Week { get; private set; }
        public int Version { get; private set; }

        public void Read()
        {
            Simulation sim = _session.Sim;
            Era += sim.CurrentWeek < Week ? 1 : 0;
            Week = sim.CurrentWeek;
            _provinces.Begin(Era);
            Version++;
            _cases.Clear();
            foreach (TroubleReading trouble in sim.ReadTroubles())
            {
                AddTrouble(sim, trouble);
            }

            foreach (string countryId in sim.ReadDebtCrises())
            {
                Spread(sim, new Spreading(DebtScene, countryId, 1f));
            }

            foreach (CollapseReading reading in sim.ReadUnrest())
            {
                AddUnrest(sim, reading);
            }

            foreach (IGrouping<string, MigrationFlow> flows in sim.ReadRefugees().GroupBy(flow => flow.Origin))
            {
                AddRefugees(flows);
            }
        }

        private void AddTrouble(Simulation sim, TroubleReading trouble)
        {
            if (!_config.TryScene(trouble.EventId, trouble.Label, out CrisisSceneConfig scene))
            {
                return;
            }

            if (trouble.CountryIds.Count > 1)
            {
                CrisisCase shared = Put(trouble.InstanceId, scene, trouble.CountryIds[0], (float)trouble.Severity);
                shared.OtherId = trouble.CountryIds[1];
                shared.Trouble = trouble;
                return;
            }

            string countryId = trouble.CountryIds.Count > 0 ? trouble.CountryIds[0] : trouble.CountryId;
            Spread(sim, new Spreading(scene.id, countryId, (float)trouble.Severity) { Trouble = trouble });
        }

        private void Spread(Simulation sim, Spreading spreading)
        {
            if (!_config.TryScene(spreading.SceneId, string.Empty, out CrisisSceneConfig scene))
            {
                return;
            }

            Enum.TryParse(scene.pull, out TroublePull pull);
            string root = spreading.Trouble != null ? spreading.Trouble.InstanceId : scene.id + spreading.CountryId;
            if (scene.place == BorderPlace)
            {
                Put(root, scene, spreading.CountryId, spreading.Severity).Trouble = spreading.Trouble;
                return;
            }

            (TroublePull, float) reach = (pull, spreading.Severity);
            foreach (string provinceId in _provinces.Pick(sim, root, spreading.CountryId, reach))
            {
                CrisisCase item = Put(root + provinceId, scene, spreading.CountryId, spreading.Severity);
                item.ProvinceId = provinceId;
                item.Trouble = spreading.Trouble;
            }
        }

        private void AddUnrest(Simulation sim, CollapseReading reading)
        {
            float power = Mathf.Lerp(LeastPower, 1f, 1f - (float)reading.Hold);
            if (reading.Rebels.Count > 0)
            {
                AddRebels(sim, reading);
            }

            if (reading.IsCapitalFight)
            {
                Capital(reading, CapitalScene, 1f).Tilt = (float)reading.CapitalTilt;
            }
            else if (reading.Stage < CollapseStage.InternalWar)
            {
                Capital(reading, nameof(CollapseStage.UnpaidArmy), power);
            }

            string stage = reading.Stage.ToString();
            bool isSpread = reading.Stage == CollapseStage.RestlessRegions || reading.Stage == CollapseStage.Breaking;
            if (isSpread && _config.TryScene(stage, string.Empty, out CrisisSceneConfig scene))
            {
                foreach (string provinceId in reading.AtRisk)
                {
                    Put(stage + provinceId, scene, reading.CountryId, power).ProvinceId = provinceId;
                }
            }
        }

        private CrisisCase Capital(CollapseReading reading, string sceneId, float power)
        {
            _config.TryScene(sceneId, string.Empty, out CrisisSceneConfig scene);
            CrisisCase item = Put(sceneId + reading.CountryId, scene, reading.CountryId, power);
            item.OtherId = reading.Rebels.Count > 0 ? reading.Rebels[0] : string.Empty;
            return item;
        }

        private void AddRebels(Simulation sim, CollapseReading reading)
        {
            _config.TryScene(RebelScene, string.Empty, out CrisisSceneConfig scene);
            foreach (GroundReading ground in sim.ReadMovedGround())
            {
                foreach (string rebel in reading.Rebels)
                {
                    if (ground.ControllerId == rebel)
                    {
                        CrisisCase item = Put(RebelScene + ground.ProvinceId, scene, reading.CountryId, 1f);
                        item.ProvinceId = ground.ProvinceId;
                        item.OtherId = rebel;
                    }
                }
            }
        }

        private void AddRefugees(IGrouping<string, MigrationFlow> flows)
        {
            if (_config.TryScene(RefugeeScene, string.Empty, out CrisisSceneConfig scene))
            {
                float power = (float)flows.Sum(flow => flow.People) / _config.scale.refugeeCrowd;
                MigrationFlow widest = flows.OrderByDescending(flow => flow.People).First();
                Put(RefugeeScene + flows.Key, scene, flows.Key, power).OtherId = widest.Target;
            }
        }

        private CrisisCase Put(string key, CrisisSceneConfig scene, string countryId, float severity)
        {
            var item = new CrisisCase(key, scene) { CountryId = countryId };
            item.Severity = Mathf.Lerp(LeastPower, 1f, Mathf.Clamp01(severity));
            _cases.Add(item);
            return item;
        }

        private struct Spreading
        {
            public Spreading(string sceneId, string countryId, float severity)
            {
                SceneId = sceneId;
                CountryId = countryId;
                Severity = severity;
                Trouble = null;
            }

            public string SceneId { get; }
            public string CountryId { get; }
            public float Severity { get; }
            public TroubleReading Trouble { get; set; }
        }
    }
}
