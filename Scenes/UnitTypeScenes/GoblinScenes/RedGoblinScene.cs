// RedGoblinScene.cs
using Godot;

public partial class RedGoblinScene : Node3D
{
    public override void _Ready()
    {
        UnitAttributes unitAttributes = GetNode<UnitAttributes>("UnitAttributes");

        unitAttributes.UnitName = "Red Goblin";
        unitAttributes.Race = RaceEnum.Goblin;
        unitAttributes.MaxHealth = 100f;
        unitAttributes.Health = 100f;
        unitAttributes.AttackRating = 8f;
        unitAttributes.DefenseRating = 3f;
        unitAttributes.AttackRange = 1.5f;
        unitAttributes.MovementSpeed = 4.5f;
    }
}