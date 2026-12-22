using Godot;

[GlobalClass]
public partial class Key : StaticBody3D, IInteractable, ICollectible
{
    [Export]
    public string KeyId { get; set; } = "door_key";

    private bool _collected = false;

    public void Interact()
    {
        CollectToInventory();
    }

    public void CollectToInventory()
    {
        if (_collected)
            return;

        _collected = true;
        QueueFree();
    }
}