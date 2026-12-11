namespace DeICEer.Interaction
{
    public interface IInteractable
    {
        string Prompt { get; }
        bool CanInteract { get; }
        void Interact(Player.PlayerInteractor interactor);
    }
}
