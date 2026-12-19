using Godot;
using System;
using FIrstofFurny.scripts;

public partial class DamageReceiver : Area2D
{
	[Signal]
	public delegate void DamageRecivedEmmiterEventHandler(int damage, Vector2 direction, EnumHItType  hitType);
}
