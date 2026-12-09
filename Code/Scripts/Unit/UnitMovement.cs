// UnitMovement.cs
using Godot;

public partial class UnitMovement : Node
{
    private const string TerrainNodeName = "Terrain3D";
    private const string TerrainDataProperty = "data";
    private const string TerrainGetHeightMethod = "get_height";

    private float _turnSpeed = 12f;
    // Set to Mathf.Pi if the model walks backwards.
    private float _facingOffsetRadians = 0f;

    private Node3D _body;
    private UnitAttributes _unitAttributes;
    private Node _terrain;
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
            return;
        }

        Node currentScene = GetTree().CurrentScene;

        if (currentScene != null)
        {
            _terrain = currentScene.GetNodeOrNull<Node>(TerrainNodeName);
        }

        if (_terrain == null)
        {
            GD.PushWarning("UnitMovement could not find Terrain3D; units will keep a constant height.");
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        if (!_isMoving)
        {
            return;
        }

        float deltaSeconds = (float)delta;
        Vector3 currentPosition = _body.GlobalPosition;
        Vector3 flatToTarget = new Vector3(_moveTarget.X - currentPosition.X, 0f, _moveTarget.Z - currentPosition.Z);
        float flatDistance = flatToTarget.Length();
        float stepDistance = _unitAttributes.MovementSpeed * deltaSeconds;

        if (flatDistance <= stepDistance)
        {
            Vector3 arrivalPosition = new Vector3(_moveTarget.X, currentPosition.Y, _moveTarget.Z);
            arrivalPosition.Y = GetGroundHeight(arrivalPosition, currentPosition.Y);

            _body.GlobalPosition = arrivalPosition;
            _isMoving = false;
            _unitAttributes.ActionState = ActionStateEnum.Idle;
            return;
        }

        float targetYaw = Mathf.Atan2(flatToTarget.X, flatToTarget.Z) + _facingOffsetRadians;
        float turnWeight = 1f - Mathf.Exp(-_turnSpeed * deltaSeconds);
        float newYaw = Mathf.LerpAngle(_body.Rotation.Y, targetYaw, turnWeight);

        Vector3 nextPosition = currentPosition + (flatToTarget * (stepDistance / flatDistance));
        nextPosition.Y = GetGroundHeight(nextPosition, currentPosition.Y);

        _body.Rotation = new Vector3(_body.Rotation.X, newYaw, _body.Rotation.Z);
        _body.GlobalPosition = nextPosition;
    }

    public void MoveTo(Vector3 targetPosition)
    {
        _moveTarget = targetPosition;
        _isMoving = true;
        _unitAttributes.ActionState = ActionStateEnum.Moving;
    }

    private float GetGroundHeight(Vector3 position, float fallbackHeight)
    {
        if (_terrain == null)
        {
            return fallbackHeight;
        }

        GodotObject terrainData = _terrain.Get(TerrainDataProperty).AsGodotObject();

        if (terrainData == null)
        {
            return fallbackHeight;
        }

        float height = terrainData.Call(TerrainGetHeightMethod, position).AsSingle();

        if (float.IsNaN(height))
        {
            return fallbackHeight;
        }

        return height;
    }
}