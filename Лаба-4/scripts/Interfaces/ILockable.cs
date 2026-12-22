using Godot;
using System;

public interface ILockable
{
    bool IsLocked { get; }
    bool TryUnlock(string keyId);
}