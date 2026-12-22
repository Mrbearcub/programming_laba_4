
using Godot;
using System;

// Позволяет добавлять MoveComponent как отдельный узел в Godot
[GlobalClass]
public partial class MoveComponent : Node
{
    // Ссылка на родительский объект, которым будем управлять
    protected CharacterBody3D parentNode;

    // Цель, к которой должен двигаться объект
    protected Node3D Target;

    // Скорость передвижения объекта
    // [Export] позволяет изменять значение через Inspector
    [Export]
    protected float speed = 10f;

    // Исходная скорость движения
    private float _normalSpeed;

    // Номер последнего эффекта замедления
    private int _slowVersion = 0;  

    // Расстояние до цели, на котором объект останавливается
    [Export]
    protected float StopRadius = 0.5f;

    // Вызывается один раз при готовности узла
    public override void _Ready()
    {
        if (GetParent() is CharacterBody3D p)
            parentNode = p;

        _normalSpeed = speed;
    }

    // Метод установки цели
    // target — объект, к которому нужно двигаться
    public void SetTarget(Node3D target)
    {   
        Target = target; // Сохраняем ссылку на цель
    }

    // Вызывается каждый физический кадр
    public override void _PhysicsProcess(double delta)
    {
        // Если родительский объект существует, вызываем метод движения и передаём ему родителя
        if (parentNode != null)
            Move(parentNode);
    }

    // Метод, отвечающий за движение объекта
    // p — физическое тело, которое необходимо переместить
    private void Move(CharacterBody3D p)
    {
        if (Target == null || !GodotObject.IsInstanceValid(Target))
        {
            p.Velocity = Vector3.Zero;
            return;
        }

        Vector3 diff = Target.GlobalPosition - p.GlobalPosition;

        diff.Y = 0;

        Vector3 direction = diff.Normalized();

        if (diff.Length() > StopRadius)
        {
            p.Velocity = direction * speed;
            p.MoveAndSlide();
        }
        else
        {
            p.Velocity = Vector3.Zero;
        }
    }

    public async void ApplySlow(
    float multiplier,
    float duration)
    {
        // Защита от неправильных параметров
        if (multiplier < 0 || multiplier > 1)
            return;

        if (duration <= 0)
            return;

        // Увеличиваем номер эффекта
        _slowVersion++;

        int version = _slowVersion;

        // Уменьшаем скорость
        speed = _normalSpeed * multiplier;

        // Ждём заданное количество секунд
        await ToSignal(
            GetTree().CreateTimer(duration),
            SceneTreeTimer.SignalName.Timeout
        );

        // Если объект уже уничтожен, выходим
        if (!GodotObject.IsInstanceValid(this))
        return;

        // Если было новое замедление,
        // старый таймер ничего не меняет
        if (version != _slowVersion)
            return;

        // Восстанавливаем обычную скорость
        speed = _normalSpeed;
    }

}
