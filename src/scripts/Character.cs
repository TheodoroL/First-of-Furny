
using System.Collections.Generic;
using FIrstofFurny.scripts;
using Godot;

public partial class Character : CharacterBody2D
{
    [Export]
    public int Health { get; set; }

    [Export]
    public int Damage { get; set; }

    [Export]
    public float Speed { get; set; }
    
    [Export]
    public float JumpIntensity { get; set; }

    private float _height = 0;
    private float _heightSpeed = 0;
    private EnumState _state = EnumState.IDLE;

    private const float GRAVITY = 600;
    private readonly Dictionary<EnumState, string> _animMap = new()
    {
        [EnumState.ATTACK]   = "punch",
        [EnumState.WALK]   = "walk",
        [EnumState.IDLE]    = "idle",
        [EnumState.JUMP]    = "jump",
        [EnumState.JUMPKICK] = "jumpkick",
        [EnumState.TAKEOFF] =  "takeoff",
        [EnumState.LAND]    = "land",
    };

    private AnimationPlayer _animationPlayer;
    private Sprite2D _characterSprite;
    private Area2D _damageEmitter;

    // Guarda a direção para a qual o personagem está olhando.
    private Vector2 _facingDirection = Vector2.Right;

    public override void _Ready()
    {
        _animationPlayer = GetNode<AnimationPlayer>("AnimationPlayer");
        _characterSprite = GetNode<Sprite2D>("CharacterSprite");
        _damageEmitter = GetNode<Area2D>("DamageEmitter");
    }

    public override void _Process(double delta)
    {
        HandleInput();
        HandleMoviment();
        HandleAirTIme(delta);
        HandleAnimations();
        _characterSprite.Position = Vector2.Up * _height;
        FlipSprites();
    }

    public override void _PhysicsProcess(double delta)
    {
        MoveAndSlide();
    }

    // Verifica o estado de movimentação.
    public void HandleMoviment()
    {
        if (_canMove())
        {
            if (Velocity.Length() <= 0)
                _state = EnumState.IDLE;
            else
                _state = EnumState.WALK;
        }
    }

    // Captura os inputs do jogador.
    public void HandleInput()
    {
        var direction = Input.GetVector(
            "ui_left",
            "ui_right",
            "ui_up",
            "ui_down"
        ).Normalized();

        if (Input.IsActionJustPressed("attack") && _canAttack())
            _state = EnumState.ATTACK;
        
        if(_canJump() && Input.IsActionJustPressed("jump"))
            _state = EnumState.TAKEOFF;

        if(_canJumpKick() && Input.IsActionJustPressed("attack"))
            _state = EnumState.JUMPKICK;
        
        if (_canMove())
            Velocity = direction * Speed;
    }

    // Controla as animações.
    public void HandleAnimations()
    {
        if(_animationPlayer.HasAnimation(_animMap[_state]))
            _animationPlayer.Play(_animMap[_state]);
    }

    public void HandleAirTIme(double delta)
    {
        if (_state == EnumState.JUMP || _state == EnumState.JUMPKICK) 
        {
            _height += _heightSpeed * (float)delta;
            if (_height < 0)
            {
                _height = 0;
                _state = EnumState.LAND;
            }
            else 
                _heightSpeed-= GRAVITY*(float)delta;
        }
    }
    
    // Atualiza a direção do personagem.
    public void FlipSprites()
    {
        Vector2 scaleCollision = _damageEmitter.Scale;

        if (Velocity.X > 0)
        {
            _facingDirection = Vector2.Right;
            _characterSprite.FlipH = false;
            scaleCollision.X = 1;
        }
        else if (Velocity.X < 0)
        {
            _facingDirection = Vector2.Left;
            _characterSprite.FlipH = true;
            scaleCollision.X = -1;
        }

        _damageEmitter.Scale = scaleCollision;
    }

    // Verifica se pode movimentar.
    private bool _canMove() =>
        _state == EnumState.WALK ||
        _state == EnumState.IDLE;

    // Verifica se pode atacar.
    private bool _canAttack() =>
        _state == EnumState.IDLE ||
        _state == EnumState.WALK;
   
    private bool _canJump() =>
        _state == EnumState.IDLE ||
        _state == EnumState.WALK;

    private bool _canJumpKick() => _state == EnumState.JUMP;
    
    // Retorna para IDLE após terminar uma ação.
    public void OnCompletedAction()=>  _state = EnumState.IDLE;

    public void OnTakeOffActionCompleted()
    {
        _heightSpeed = JumpIntensity;
        
        _state = EnumState.JUMP;
        
    }

    public void OnLandActionCompleted() =>  _state = EnumState.IDLE;
    
    // Emite o dano e a direção do ataque.
    public void OnDamageEmitterAreaEntered(DamageReceiver damageEmitter)
    {
        damageEmitter.EmitSignal(
            DamageReceiver.SignalName.DamageRecivedEmmiter,
            Damage,
            _facingDirection
        );
    }
}
