using Godot;
using System;
using System.Linq.Expressions;

[GlobalClass]
public partial class Door : Node3D, IDamageable, ILockable
{
	[Export]
	private float Health = 50f;
	[Export]
	private AnimationPlayer animationPlayer;

	private bool isOpen = false;

	[Export]
	private bool isLocked = false;

	[Export]
	private string requiredKeyId = "door_key";

	public bool IsLocked
	{
		get
		{
			return isLocked;
		}
	}

	public void Interact()
	{
		if (IsLocked)
        	return;

		if(isOpen)
		{
			animationPlayer.PlayBackwards("Open");
			isOpen = false;
			GD.Print("Door close");
		}
		else
		{
			animationPlayer.Play("Open");
			isOpen = true;
			GD.Print("Door open");
		}
	}
	
	public bool TryUnlock(string keyId)
	{
		if (!isLocked)
			return true;

		if (keyId != requiredKeyId)
			return false;

		isLocked = false;
		return true;
	}
	public void ReceiveDamage(float damage)
	{
		if (IsLocked)
    		return;
		
		Health -= damage;
		if (Health<=0)
		{
			Die();
		}
		else
		{
			animationPlayer.Play("Hit");
		}
	}

	public void Die()
	{
		animationPlayer.Play("Destroy");
	}
}
