using Godot;
using FIrstofFurny.scripts;

public partial class Player : Character
{
    public override void HandleInput()
    {
        var direction = Input.GetVector(
            "ui_left",
            "ui_right",
            "ui_up",
            "ui_down"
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
}
