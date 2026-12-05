
// UnitAttributes.cs
using Godot;

public partial class UnitAttributes : Node
{
    [Export] public AllianceStateEnum AllianceState { get; set; } = AllianceStateEnum.Owned;

    public ActionStateEnum ActionState { get; set; } = ActionStateEnum.Idle;
    public string UnitName { get; set; } = "Unknown";
    public RaceEnum Race { get; set; } = RaceEnum.Human;

    public float MaxHealth { get; set; } = 1f;
    public float Health { get; set; } = 1f;
    public float AttackRating { get; set; } = 0f;
    public float DefenseRating { get; set; } = 0f;
    public float AttackRange { get; set; } = 0f;
    public float MovementSpeed { get; set; } = 0f;

    public bool IsAlive
    {
        get
        {
            return Health > 0f;
        }
    }
}
