using Godot;
using System;

[GlobalClass]
public partial class Chair : StaticBody3D, IDamageable
{
	[Export]
	private float Health = 10f;
	[Export]
	private AnimationPlayer animationPlayer;
	
	private bool _isDestroyed = false;
	public bool IsDestroyed => _isDestroyed;

	public void Interact()
	{
	}

	public void ReceiveDamage(float damage)
	{
		if (_isDestroyed || damage <= 0)
			return;

		Health -= damage;

		if (Health <= 0)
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
		if (_isDestroyed)
			return;

		_isDestroyed = true;

		animationPlayer.Play("Destroy");
	}
}
