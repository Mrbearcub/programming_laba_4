using Godot;
using System;

[GlobalClass]
public partial class Diary : Book, ILockable
{
    [Export]
    private bool _isLocked = true;

    [Export]
    private string _requiredKeyId = "diary_key";

    public bool IsLocked => _isLocked;

    public bool TryUnlock(string keyId)
    {
        if (!_isLocked)
            return true;

        if (keyId != _requiredKeyId)
            return false;

        _isLocked = false;
        return true;
    }

    public override void Interact()
    {
        if (IsLocked)
            return;

        base.Interact();
    }
}