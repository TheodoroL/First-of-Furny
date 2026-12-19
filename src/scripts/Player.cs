using System.Linq;
using Godot;
using FIrstofFurny.scripts;
using Godot.Collections;

public partial class Player : Character
{
    private Array<EnemySlot> _enemySlots = new();

    public override void _Ready()
    {
        base._Ready();
        
        var container = GetNode<Node>("EnemySlots");

        foreach (var child in container.GetChildren())
        {
            if (child is EnemySlot slot)
                _enemySlots.Add(slot);
        }

    }
    
    public override void HandleInput()
    {
        var direction = Input.GetVector(
            "left",
            "right",
            "up",
            "down"
        ).Normalized();

        if (Input.IsActionJustPressed("attack") && CanAttack())
            State = EnumState.ATTACK;
        
        if(CanJump() && Input.IsActionJustPressed("jump"))
            State = EnumState.TAKEOFF;

        if(CanJumpKick() && Input.IsActionJustPressed("attack"))
            State = EnumState.JUMPKICK;
        
        if (CanMove())
            Velocity = direction * Speed;
    }

    public EnemySlot ReserveSlot(BasicEnemy enemy)
    {
        var availableSlots = _enemySlots
            .Where(slot => slot.IsFree())
            .OrderBy(slot => enemy.GlobalPosition.DistanceSquaredTo(slot.GlobalPosition))
            .ToList();

        if (availableSlots.Count == 0)
            return null;

        var nearestSlot = availableSlots[0];
        nearestSlot.Occupy(enemy);

        return nearestSlot;
    }

    public void FreeSlot(BasicEnemy enemy)
    {
        var targetSlot = _enemySlots.FirstOrDefault(slot => slot.Occupant == enemy);

        if (targetSlot != null)
            targetSlot.FreeUp();
    }
}
