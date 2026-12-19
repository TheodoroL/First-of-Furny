using Godot;
using System;
using FIrstofFurny.scripts;

public partial class EnemySlot : Node2D
{
    private BasicEnemy _basicEnemy;

    public BasicEnemy Occupant => _basicEnemy;


    public bool IsFree() => _basicEnemy is null;

    public void FreeUp () => _basicEnemy =  null;

    public void Occupy(BasicEnemy enemy) => _basicEnemy = enemy;
    
}
