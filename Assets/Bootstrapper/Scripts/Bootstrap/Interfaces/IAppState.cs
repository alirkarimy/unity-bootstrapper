public interface IAppState
{
    bool IsNetworkInitialized { get; set; }
    bool TutorialCompleted { get; set; }

    // Lightweight selections (context)
    string SelectedGameId { get; set; }
    string SelectedGameTypeId { get; set; }
    string SelectedGameTypeTableId { get; set; }
}