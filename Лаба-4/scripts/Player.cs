using Godot;
using System.Collections.Generic;
using System;

[GlobalClass]
public partial class Player : CharacterBody3D
{
    private float gravity = ProjectSettings.GetSetting("physics/3d/default_gravity").AsSingle();
    [Export]
    private float Speed = 5.0f;
    [Export]
    private float damage = 5.0f;
    [Export]
    private float MouseSensitivity = 0.002f;
    private readonly HashSet<string> Keys = new();
    //private Godot.Collections.Array<Node> Inventory = new Godot.Collections.Array<Node>();

    [Export]
    private int requiredNotes = 1;
    private int collectedNotes = 0;
    private bool gameEnded = false;
    private Label label;
    private Label notesLabel;
    private RayCast3D rayCast;
    private bool isLocked = false;




    public override void _Ready()
    {
        Input.MouseMode = Input.MouseModeEnum.Captured;
        label = GetNode<Label>("CanvasLayer/CameraLabel");
        rayCast = GetNode<RayCast3D>("Camera3D/RayCast3D");
        notesLabel = GetNode<Label>("CanvasLayer/LabelItemsNumber");

        GetNode<HealthComponent>("HealthComponent")
        .Died += OnPlayerDied;

        UpdateNotesUI();
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector3 velocity = Velocity;
        velocity.Y -= gravity * (float)delta;

        Vector2 input = Input.GetVector("left", "right", "forward", "backward");
        Vector3 movementDirection = Transform.Basis * new Vector3(input.X, 0, input.Y);
        velocity.X = movementDirection.X * Speed;
        velocity.Z = movementDirection.Z * Speed;
        
        if (isLocked) velocity = Vector3.Zero;

        Velocity = velocity;
        MoveAndSlide();
    }

    private IInteractable interactable;
    private Node collider;

    public override void _Process(double delta)
    {
        if (gameEnded)
            return;
        if (isLocked)
            return;

        interactable = null;
        label.Text = "";

        rayCast.ForceRaycastUpdate();
        collider = rayCast.GetCollider() as Node;

        if (collider == null)
            return;

        interactable = collider switch
        {
            IInteractable a => a,
            _ => collider.GetParentOfType<IInteractable>()
        };

        switch (interactable)
        {
            case ILockable lockable when lockable.IsLocked:
                label.Text = "Locked - Press E to try a key";
                break;

            case IInteractable:
                label.Text = "Press 'E' to interact";
                break;

            default:
                label.Text = "";
                break;
        }
    }

    public override void _Input(InputEvent @event)
    {

        if (@event.IsActionPressed("quit"))
        {
            GetTree().Quit();
            return;
        }

        if (gameEnded)
            return;

        if (@event is InputEventMouseMotion mouseMotion && !isLocked)
        {
            RotateY(-mouseMotion.Relative.X * MouseSensitivity);

            Camera3D camera = GetNode<Camera3D>("Camera3D");
            camera.RotateX(-mouseMotion.Relative.Y * MouseSensitivity);
            Vector3 cameraRotation = camera.Rotation;
            cameraRotation.X = Mathf.Clamp(cameraRotation.X, Mathf.DegToRad(-70), Mathf.DegToRad(70));
            camera.Rotation = cameraRotation;
        }

        if (interactable != null)
        {
            if (@event.IsActionPressed("interact"))
            {
                if (interactable is ILockable lockable)
                {
                    if (!TryUnlockObject(lockable))
                    {
                        label.Text = "Object is locked!";
                        return;
                    }
                }

                if (interactable is Key key)
                {
                    Keys.Add(key.KeyId);

                    key.Interact();

                    interactable = null;
                    collider = null;

                    return;
                }

                bool collectNote = interactable is Note && isLocked;

                interactable.Interact();

                if (interactable is IReadable)
                {
                    isLocked = !isLocked;
                }

                if (collectNote)
                {
                    interactable = null;
                    collider = null;

                    RegisterNote();
                }
            }
            if (@event.IsActionPressed("attack") && !isLocked)
            {
                GD.Print("Trying to attack");
                if (interactable is IDamageable d)
                {
                    GD.Print("Can be damaged");
                    d.ReceiveDamage(damage);
                }
            }
        }
    }
    private bool TryUnlockObject(ILockable target)
    {
        if (!target.IsLocked)
            return true;

        foreach (string keyId in Keys)
        {
            if (target.TryUnlock(keyId))
                return true;
        }

        return false;
    }
    private void UpdateNotesUI()
    {
        notesLabel.Text = $"{collectedNotes}/{requiredNotes}";
    }
    private void RegisterNote()
    {
        collectedNotes++;
        UpdateNotesUI();

        if (collectedNotes >= requiredNotes)
        {
            WinGame();
        }
    }
    private void WinGame()
    {
        gameEnded = true;
        isLocked = true;

        Velocity = Vector3.Zero;

        label.Text = "YOU WIN! All notes collected!";

        Input.MouseMode = Input.MouseModeEnum.Visible;
    }

    private void OnPlayerDied()
    {
        if (gameEnded)
            return;

        gameEnded = true;
        isLocked = true;

        Velocity = Vector3.Zero;

        label.Text = "YOU DIED";

        Input.MouseMode = Input.MouseModeEnum.Visible;
    }
}
