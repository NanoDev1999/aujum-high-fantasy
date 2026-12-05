// UnitMovement.cs
using Godot;

public partial class UnitMovement : Node
{
    private float _turnSpeed = 12f;
    // Set to Mathf.Pi if the model walks backwards.
    private float _facingOffsetRadians = 0f;

    private Node3D _body;
    private UnitAttributes _unitAttributes;
    private Vector3 _moveTarget = Vector3.Zero;
    private bool _isMoving = false;

    public override void _Ready()
    {
        _body = GetParent<Node3D>();
        _unitAttributes = GetNodeOrNull<UnitAttributes>("../UnitAttributes");

        if (_body == null || _unitAttributes == null)
        {
            GD.PushError("UnitMovement needs a Node3D parent with a UnitAttributes sibling.");
            SetPhysicsProcess(false);
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        if (!_isMoving)
        {
            return;
        }

        float deltaSeconds = (float)delta;
        Vector3 toTarget = _moveTarget - _body.GlobalPosition;
        Vector3 flatToTarget = new Vector3(toTarget.X, 0f, toTarget.Z);
        float flatDistance = flatToTarget.Length();
        float stepDistance = _unitAttributes.MovementSpeed * deltaSeconds;

        if (flatDistance <= stepDistance)
        {
            _body.GlobalPosition = _moveTarget;
            _isMoving = false;
            _unitAttributes.ActionState = ActionStateEnum.Idle;
            return;
        }

        float targetYaw = Mathf.Atan2(flatToTarget.X, flatToTarget.Z) + _facingOffsetRadians;
        float turnWeight = 1f - Mathf.Exp(-_turnSpeed * deltaSeconds);
        float newYaw = Mathf.LerpAngle(_body.Rotation.Y, targetYaw, turnWeight);

        _body.Rotation = new Vector3(_body.Rotation.X, newYaw, _body.Rotation.Z);
        _body.GlobalPosition += toTarget * (stepDistance / flatDistance);
    }

    public void MoveTo(Vector3 targetPosition)
    {
        _moveTarget = targetPosition;
        _isMoving = true;
        _unitAttributes.ActionState = ActionStateEnum.Moving;
    }
}