using Godot;

public partial class BasicEnemy : Character
{
    [Export]
    public Player Player { get; set; }
    
    public override void HandleInput()
    {
        if (Player != null && CanMove())
        {
            var direction =  (Player.Position - Position).Normalized();
            Velocity = direction * Speed;
        };

    }
}
