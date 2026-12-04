// RTSCameraScript.cs
using Godot;

public partial class RTSCameraScript : Node3D
{
    private const string PanAction = "camera_pan";

    private const string ModifierAction = "camera_modifier";
    private const string ResetModifierAction = "camera_reset_modifier";

    private const string ZoomInAction = "camera_zoom_in";
    private const string ZoomOutAction = "camera_zoom_out";

    private float _baseMoveSpeed = 40f;
    private float _pitchDegrees = 60f;
    private float _defaultYawDegrees = 35f;
    private float _rotateStepDegrees = 15f;
    private float _zoomDistance = 30f;
    private float _defaultZoomDistance = 40f;
    private float _minZoomDistance = 5f;
    private float _maxZoomDistance = 100f;
    private float _zoomStep = 5f;
    private float _edgeScrollMargin = 12f;
    private float _resetSpeed = 10f;
    private bool _isEdgeScrollEnabled = true;
    private bool _isPanning = false;
    private bool _isResetting = false;
    private float _yawRadians = 0f;

    private Camera3D _camera;

    public override void _Ready()
    {
        _camera = GetNode<Camera3D>("Camera3D");

        _yawRadians = Mathf.DegToRad(_defaultYawDegrees);
        _zoomDistance = _defaultZoomDistance;
        _camera.RotationDegrees = new Vector3(-_pitchDegrees, 0f, 0f);
        ApplyYaw();
        ApplyZoom();
    }

    public override void _UnhandledInput(InputEvent inputEvent)
    {
        bool isModifierHeld = Input.IsActionPressed(ModifierAction);

        if (inputEvent.IsActionPressed(PanAction))
        {
            if (Input.IsActionPressed(ResetModifierAction))
            {
                StartReset();
            }
            else
            {
                _isResetting = false;
                _isPanning = true;
            }

            GetViewport().SetInputAsHandled();
            return;
        }

        if (inputEvent.IsActionReleased(PanAction))
        {
            _isPanning = false;
            GetViewport().SetInputAsHandled();
            return;
        }

        if (inputEvent.IsActionPressed(ZoomInAction))
        {
            _isResetting = false;

            if (isModifierHeld)
            {
                _yawRadians += Mathf.DegToRad(_rotateStepDegrees);
                ApplyYaw();
            }
            else
            {
                _zoomDistance = Mathf.Clamp(_zoomDistance - _zoomStep, _minZoomDistance, _maxZoomDistance);
                ApplyZoom();
            }

            GetViewport().SetInputAsHandled();
            return;
        }

        if (inputEvent.IsActionPressed(ZoomOutAction))
        {
            _isResetting = false;

            if (isModifierHeld)
            {
                _yawRadians -= Mathf.DegToRad(_rotateStepDegrees);
                ApplyYaw();
            }
            else
            {
                _zoomDistance = Mathf.Clamp(_zoomDistance + _zoomStep, _minZoomDistance, _maxZoomDistance);
                ApplyZoom();
            }

            GetViewport().SetInputAsHandled();
            return;
        }

        InputEventMouseMotion mouseMotion = inputEvent as InputEventMouseMotion;

        if (_isPanning && mouseMotion != null)
        {
            PanByMouseMotion(mouseMotion.Relative);
        }
    }

    public override void _Process(double delta)
    {
        float deltaSeconds = (float)delta;

        // Recover if the middle-mouse release was never received (focus loss, Alt-Tab).
        if (_isPanning && !Input.IsActionPressed(PanAction))
        {
            _isPanning = false;
        }

        if (_isResetting)
        {
            StepReset(deltaSeconds);
        }

        if (_isEdgeScrollEnabled && !_isPanning)
        {
            ApplyEdgeScroll(deltaSeconds);
        }
    }

    private void StartReset()
    {
        _camera.RotationDegrees = new Vector3(-_pitchDegrees, 0f, 0f);
        _isResetting = true;
    }

    private void StepReset(float deltaSeconds)
    {
        float weight = 1f - Mathf.Exp(-_resetSpeed * deltaSeconds);
        float targetYawRadians = Mathf.DegToRad(_defaultYawDegrees);

        _yawRadians = Mathf.LerpAngle(_yawRadians, targetYawRadians, weight);
        _zoomDistance = Mathf.Lerp(_zoomDistance, _defaultZoomDistance, weight);

        float yawError = Mathf.Abs(Mathf.Wrap(targetYawRadians - _yawRadians, -Mathf.Pi, Mathf.Pi));
        float zoomError = Mathf.Abs(_defaultZoomDistance - _zoomDistance);

        if (yawError < 0.001f && zoomError < 0.01f)
        {
            _yawRadians = targetYawRadians;
            _zoomDistance = _defaultZoomDistance;
            _isResetting = false;
        }

        ApplyYaw();
        ApplyZoom();
    }

    private void ApplyEdgeScroll(float deltaSeconds)
    {
        Vector2 moveInput = GetEdgeScrollInput();

        if (moveInput == Vector2.Zero)
        {
            return;
        }

        float zoomSpeedScale = _zoomDistance / _defaultZoomDistance;
        Vector3 moveDirection = GlobalTransform.Basis * new Vector3(moveInput.X, 0f, moveInput.Y);
        GlobalPosition += moveDirection * _baseMoveSpeed * zoomSpeedScale * deltaSeconds;
    }

    private void PanByMouseMotion(Vector2 relativeMotion)
    {
        float fovRadians = Mathf.DegToRad(_camera.Fov);
        float viewportHeight = GetViewport().GetVisibleRect().Size.Y;
        float unitsPerPixel = 2f * _zoomDistance * Mathf.Tan(fovRadians / 2f) / viewportHeight;
        float pitchSine = Mathf.Sin(Mathf.DegToRad(_pitchDegrees));

        // Dragging moves the ground with the cursor, so the rig moves the opposite way.
        Vector3 localMove = new Vector3(-relativeMotion.X * unitsPerPixel, 0f, -relativeMotion.Y * unitsPerPixel / pitchSine);
        GlobalPosition += GlobalTransform.Basis * localMove;
    }

    private Vector2 GetEdgeScrollInput()
    {
        Viewport viewport = GetViewport();
        Vector2 mousePosition = viewport.GetMousePosition();
        Vector2 viewportSize = viewport.GetVisibleRect().Size;

        if (mousePosition.X < 0f || mousePosition.Y < 0f || mousePosition.X > viewportSize.X || mousePosition.Y > viewportSize.Y)
        {
            return Vector2.Zero;
        }

        Vector2 edgeInput = Vector2.Zero;

        if (mousePosition.X <= _edgeScrollMargin)
        {
            edgeInput.X -= 1f;
        }
        else if (mousePosition.X >= viewportSize.X - _edgeScrollMargin)
        {
            edgeInput.X += 1f;
        }

        if (mousePosition.Y <= _edgeScrollMargin)
        {
            edgeInput.Y -= 1f;
        }
        else if (mousePosition.Y >= viewportSize.Y - _edgeScrollMargin)
        {
            edgeInput.Y += 1f;
        }

        return edgeInput;
    }

    private void ApplyYaw()
    {
        Rotation = new Vector3(0f, _yawRadians, 0f);
    }

    private void ApplyZoom()
    {
        _camera.Position = _camera.Basis.Z * _zoomDistance;
    }
}