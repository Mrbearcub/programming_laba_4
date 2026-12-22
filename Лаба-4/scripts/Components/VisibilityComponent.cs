
using Godot;
using System;
using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;

[GlobalClass]
public partial class VisibilityComponent : Area3D
{
    [Export]
    public MoveComponent moveComponent;

    private Node3D _parentNode;
    private RayCast3D _ray;
    private Node3D _target;

    public Node3D Target => _target;
    public Node3D FurnitureTarget { get; private set; }

    public override void _Ready()
    {
        _parentNode = GetParent<Node3D>();

        _ray = GetNode<RayCast3D>("RayCast3D");

        _ray.AddException((CollisionObject3D)_parentNode);
    }

    public override void _PhysicsProcess(double delta)
    {
        _target = null;
        FurnitureTarget = null;

        float closestDistance = float.MaxValue;

        foreach (Node3D body in GetOverlappingBodies())
        {
            if (body is Player)
            {
                if (HasLineOfSight(body))
                    _target = body;

                continue;
            }

            if (body is Chair chair && !chair.IsDestroyed)
            {
                if (!HasLineOfSight(body))
                    continue;

                float distance =
                    GlobalPosition.DistanceTo(body.GlobalPosition);

                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    FurnitureTarget = body;
                }
            }
        }
    }

    private bool HasLineOfSight(Node3D body)
    {
        CollisionShape3D shape =
            body.GetNodeOrNull<CollisionShape3D>("CollisionShape3D");

        Vector3 targetPosition = shape != null
            ? shape.GlobalPosition
            : body.GlobalPosition;

        _ray.TargetPosition = _ray.ToLocal(targetPosition);

        _ray.ForceRaycastUpdate();

        return _ray.IsColliding() &&
            _ray.GetCollider() == body;
    }
}