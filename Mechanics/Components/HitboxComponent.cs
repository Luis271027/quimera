using Godot;

public partial class HitboxComponent : Area2D
{
    [Export] public int Damage { get; set; } = 10;

    public override void _Ready()
    {
        if (CollisionLayer == 1 && CollisionMask == 1)
        {
            CollisionLayer = 16;
            CollisionMask = 0;
        }
    }
}