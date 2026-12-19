
using System;
using System.Collections.Generic;
using FIrstofFurny.scripts;
using Godot;

[GlobalClass]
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
    
    [Export]
    public float KnockBackIntensity { get; set; }
    
    [Export]
    public float HeightSpeed { get; set; }
    
    [Export]
    public float DurationGrounded  { get; set; }

    private float _height = 0;
    private float _heightSpeed = 0;
    private EnumState _state = EnumState.IDLE;
    private int _currentHealth = 0;
    private float _timeSinceGrounded = Time.GetTicksMsec();
    
    public int CurrentHealth =>  _currentHealth;

    protected EnumState State
    {
        get => _state; 
        set => _state = value;
    }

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
        [EnumState.HURT] = "hurt",
        [EnumState.FALL] = "fall",
        [EnumState.GROUNDED] = "grounded"
    };

    private AnimationPlayer _animationPlayer;
    private Sprite2D _characterSprite;
    private Area2D _damageEmitter;
    private Area2D _damageReceiver;
    // Guarda a direção para a qual o personagem está olhando.
    private Vector2 _facingDirection = Vector2.Right;
    private CollisionShape2D _collisionShape2D;
    
    
    public override void _Ready()
    {
        _animationPlayer = GetNode<AnimationPlayer>("AnimationPlayer");
        _characterSprite = GetNode<Sprite2D>("CharacterSprite");
        _damageEmitter = GetNode<Area2D>("DamageEmitter");
        _damageReceiver = GetNode<Area2D>("DamageReceiver");
        _collisionShape2D = GetNode<CollisionShape2D>("CollisionShape2D");
        _currentHealth = Health;
    }

    public override void _PhysicsProcess(double delta)
    {
        HandleInput();
        HandleMoviment();
        HandleAirTIme(delta);
        HandleGrounded();
        HandleAnimations();
        _characterSprite.Position = Vector2.Up * _height;
        _collisionShape2D.Disabled = State  == EnumState.GROUNDED;
        FlipSprites();
        MoveAndSlide();
    }

    // Verifica o estado de movimentação.
    public void HandleMoviment()
    {
        if (CanMove())
        {
            if (Velocity.Length() <= 0)
                State = EnumState.IDLE;
            else
                State = EnumState.WALK;
        }
    }

    // Captura os inputs do jogador.
    public virtual void HandleInput()
    {
    }

    public void HandleGrounded()
    {
        if (State == EnumState.GROUNDED && (Time.GetTicksMsec() - _timeSinceGrounded) > DurationGrounded)
            State = EnumState.LAND;
    }

    // Controla as animações.
    public void HandleAnimations()
    {
        if(_animationPlayer.HasAnimation(_animMap[State]))
            _animationPlayer.Play(_animMap[State]);
    }

    public void HandleAirTIme(double delta)
    {
        if (State == EnumState.JUMP || State == EnumState.JUMPKICK || State == EnumState.FALL) 
        {
            _height += _heightSpeed * (float)delta;
            if (_height < 0)
            {
                _height = 0;
                if (State == EnumState.FALL)
                {
                    State = EnumState.GROUNDED;
                    _timeSinceGrounded = Time.GetTicksMsec();
                }
                
                else State = EnumState.LAND;
                Velocity =  Vector2.Zero;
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
    public bool CanMove() =>
        State == EnumState.WALK ||
        State == EnumState.IDLE;

    // Verifica se pode atacar.
    public bool CanAttack() =>
        State == EnumState.IDLE ||
        State == EnumState.WALK;
   
    public bool CanJump() =>
        State == EnumState.IDLE ||
        State == EnumState.WALK;

    public bool CanJumpKick() => State == EnumState.JUMP;
    
    // Retorna para IDLE após terminar uma ação.
    public void OnCompletedAction()=>  State = EnumState.IDLE;

    public void OnTakeOffActionCompleted()
    {
        _heightSpeed = JumpIntensity;
        
        State = EnumState.JUMP;
        
    }

    public void OnLandActionCompleted() =>  State = EnumState.IDLE;
    
    public virtual void OnReceiverDamage(int damage, Vector2 direction, EnumHItType hitType)
    {
        _currentHealth = Math.Clamp(_currentHealth - Damage, 0, Health);

        if (_currentHealth == 0 || hitType.Equals(EnumHItType.KNOCKDOWN))
        {
            State = EnumState.FALL;
            HeightSpeed = KnockBackIntensity;
        }

        else
            State = EnumState.HURT;
        
        Velocity = direction * KnockBackIntensity;
    }
    
    // Emite o dano e a direção do ataque.
    public void OnDamageEmitterAreaEntered(DamageReceiver damageEmitter)
    {
        var hitType = EnumHItType.NORMAL;

        if (State == EnumState.JUMPKICK)
            hitType = EnumHItType.KNOCKDOWN;
        
        damageEmitter.EmitSignal(
            DamageReceiver.SignalName.DamageRecivedEmmiter,
            Damage,
            _facingDirection,
            (int)hitType
        );
    }
}
