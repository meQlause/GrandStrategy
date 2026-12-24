using System.Collections.Generic;
using GS.Shapes;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class ForgeMeshJob : ForgeJob
    {
        private readonly ForgeModel _model;
        private readonly int _detail;
        private readonly List<Vector3> _peaks = new List<Vector3>();
        private ForgeCast _cast;

        public ForgeMeshJob(ForgeModel model, int detail)
        {
            _model = model;
            _detail = detail;
        }

        public override void Work(ForgeTools tools)
        {
            ForgeOrder order = _model.Order;
            var request = new ShapeRequest(order.Seed, _detail, order.Book.Budget(_detail));
            ShapeMesh mesh = tools.Catalog().Build(order.Kind.Shape, order.Inputs, request);
            _cast = ForgeCast.From(mesh);
            if (!order.Kind.IsMilitary)
            {
                foreach (System.Numerics.Vector3 peak in ShapePeaks.Find(mesh))
                {
                    _peaks.Add(ForgeCast.Turned(peak));
                }
            }
        }

        public override void Finish()
        {
            if (Fault != null)
            {
                _model.Fail();
                return;
            }

            _model.Accept(_detail, _cast.Upload(_model.Order.Kind.Shape, _model.Order.Kind.Length), _peaks);
        }
    }
}
