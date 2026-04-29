namespace Alec.App.AppBootstrap
{
    public class AppState : IAppState
    {
        public bool IsNetworkInitialized { get; set; }
        public bool TutorialCompleted { get; set; }
        public string SelectedGameId { get; set; } = string.Empty;
        public string SelectedGameTypeId { get; set; } = string.Empty;
        public string SelectedGameTypeTableId { get; set; } = string.Empty;
        public bool IsMatchComplete { get;  set; }
    }
}