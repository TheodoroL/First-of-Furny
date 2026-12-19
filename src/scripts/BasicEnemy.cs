using Godot;

namespace FIrstofFurny.scripts;

public partial class BasicEnemy : Character
{
    [Export]
    public Player Player { get; set; }

    private EnemySlot _enemySlot;
    public override void HandleInput()
    {
        if (Player != null && CanMove())
        {
            if (_enemySlot is null)
                _enemySlot = Player.ReserveSlot(this);

            if (_enemySlot != null)
            {
                var direction = _enemySlot.GlobalPosition - GlobalPosition;
                var distance  = (Player.GlobalPosition - GlobalPosition).Length();
                
                if (distance < 1f)
                 Velocity = Vector2.Zero;

                else Velocity = direction/distance * Speed;
            }
        }

    }
    public override void OnReceiverDamage(int damage, Vector2 direction, EnumHItType  hitType)
    {
        base.OnReceiverDamage(damage, direction, hitType);
        if (CurrentHealth <= 0)
            Player.FreeSlot(this);
    }
}