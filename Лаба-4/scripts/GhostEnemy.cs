using Godot;
using System;

public partial class GhostEnemy : CharacterBody3D, IDamageable
{
    [Export]
    private float _speed = 2.5f;

    [Export]
    private float _slowMultiplier = 0.4f;

    [Export]
    private float _slowDuration = 3.0f;

    private float _slowTimeRemaining = 0f;

	private StandardMaterial3D _material;

	private MoveComponent _moveComponent;
	private Area3D _contactArea;

	[Export]
	private Godot.Collections.Array<Marker3D> _patrolPoints = new();

	[Export]
	private float _arrivalDistance = 0.3f;

	private Marker3D _currentPatrolPoint;

	private VisibilityComponent _visibilityComponent;

	[Export]
	private float _alwaysVisibleDuration = 30f;



	[Export]
	private float _attackDamage = 5f;

	[Export]
	private float _attackRange = 1.0f;

	[Export]
	private float _attackCooldown = 1.0f;

	private float _attackTimer = 0f;



    public float CurrentSpeed =>
        _slowTimeRemaining > 0
            ? _speed * _slowMultiplier
            : _speed;


	public override void _Ready()
	{

		_visibilityComponent = GetNode<VisibilityComponent>("VisibilityComponent");
		
		MeshInstance3D mesh = GetNode<MeshInstance3D>("MeshInstance3D");

		_material = (StandardMaterial3D)
    	
		mesh.GetActiveMaterial(0).Duplicate();

		mesh.MaterialOverride = _material;
		
		_moveComponent = GetNodeOrNull<MoveComponent>("MoveComponent");

        _contactArea = GetNodeOrNull<Area3D>("ContactArea");

        if (_moveComponent == null)
            GD.PushError("Ghost: MoveComponent not found!");

        if (_contactArea == null)
        {
            GD.PushError("Ghost: ContactArea not found!");
            return;
        }

        // Подключаем обработку контакта с игроком
        _contactArea.BodyEntered += OnContactBodyEntered;

		StartVisibilityTimer();
	}

	private async void StartVisibilityTimer()
	{
		SetAlwaysVisible();

		await ToSignal(
			GetTree().CreateTimer(_alwaysVisibleDuration),
			SceneTreeTimer.SignalName.Timeout
		);

		if (GodotObject.IsInstanceValid(this))
		{
			SetHidden();
		}
	}

	public void SetAlwaysVisible()
	{
		_material.NoDepthTest = true;
	}

	public void SetHidden()
	{
		_material.NoDepthTest = false;
	}



    public void Interact()
    {
    }

    public void ReceiveDamage(float damage)
	{
		if (damage > 0 && _moveComponent != null)
		{
			_moveComponent.ApplySlow(
				_slowMultiplier,
				_slowDuration
			);
		}
	}

    public void Die()
    {
        // Призрак не может умереть. Страдайте. ХАХАХАХАХАХ
    }

    public override void _PhysicsProcess(double delta)
	{
		_attackTimer = Mathf.Max(
			0f,
			_attackTimer - (float)delta
		);

		// Приоритет 1: игрок
		if (_visibilityComponent.Target != null)
		{
			_moveComponent.SetTarget(
				_visibilityComponent.Target
			);

			return;
		}

		// Приоритет 2: мебель
		if (_visibilityComponent.FurnitureTarget != null)
		{
			AttackFurniture(
				_visibilityComponent.FurnitureTarget
			);

			return;
		}

		// Приоритет 3: патрулирование
		if (_currentPatrolPoint == null || HasReachedPatrolPoint())
		{
			SelectPatrolPoint();
		}

		_moveComponent.SetTarget(_currentPatrolPoint);
	}

	private void SelectPatrolPoint()
	{
		if (_patrolPoints.Count == 0)
		{
			_currentPatrolPoint = null;
			return;
		}

		int index = GD.RandRange(0, _patrolPoints.Count - 1);

		_currentPatrolPoint = _patrolPoints[index];
	}



	// Контакт с игроком вызывает поражение
    private void OnContactBodyEntered(Node3D body)
    {
        if (!body.IsInGroup("Player"))
            return;

        HealthComponent health = body.GetNodeOrNull<HealthComponent>("HealthComponent");

        if (health == null)
        {
            GD.PushError("Player HealthComponent not found!");
            return;
        }

        // Наносим смертельный урон
        health.TakeDamage(health.MaxHealth);
    }


	private bool HasReachedPatrolPoint()
	{
		if (_currentPatrolPoint == null)
			return false;

		Vector3 diff = _currentPatrolPoint.GlobalPosition - GlobalPosition;

		diff.Y = 0;

		return diff.Length() <= _arrivalDistance;
	}



	private void AttackFurniture(Node3D furniture)
	{
		Vector3 diff = furniture.GlobalPosition - GlobalPosition;

		diff.Y = 0;

		if (diff.Length() > _attackRange)
		{
			_moveComponent.SetTarget(furniture);
			return;
		}

		_moveComponent.SetTarget(null);

		if (_attackTimer <= 0)
		{
			if (furniture is IDamageable damageable)
			{
				damageable.ReceiveDamage(_attackDamage);

				_attackTimer = _attackCooldown;

				GD.Print("Ghost attacks furniture");
			}
		}
	}
}