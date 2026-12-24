namespace GS.Shapes
{
    internal sealed class UseOp : IShapeOp
    {
        private readonly ShapeCatalog _catalog;
        private readonly string _name;

        public UseOp(ShapeCatalog catalog, string name)
        {
            _catalog = catalog;
            _name = name;
        }

        public void Build(ShapeBrush brush)
        {
            _catalog.Find(_name).Build(brush);
        }
    }
}
