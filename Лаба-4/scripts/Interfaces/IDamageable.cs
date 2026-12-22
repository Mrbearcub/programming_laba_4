using Godot;
using System;

public interface IDamageable : IInteractable
{
	void ReceiveDamage(float damage);
	void Die();

}
