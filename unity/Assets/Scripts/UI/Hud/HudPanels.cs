namespace GS.Unity.UI
{
    internal sealed class HudPanels
    {
        public WorldPanelsController World { get; set; }

        public CampaignPanelsController Campaign { get; set; }

        public ChroniclePanelController Chronicle { get; set; }

        public System.Action MapMode { get; set; }

        public bool IsAnyOpen => World.IsOpen || Campaign.IsOpen || Chronicle.IsOpen;

        public void HideAll()
        {
            World.Hide();
            Campaign.Hide();
            Chronicle.Hide();
        }
    }
}
