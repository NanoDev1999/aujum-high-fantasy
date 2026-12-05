// UnitSelectionManager.cs
using Godot;
using System.Collections.Generic;

public partial class UnitSelectionManager : Node
{
    private const string SelectAction = "unit_select";
    private const string CommandAction = "unit_command";
    private const string TerrainGetIntersectionMethod = "get_intersection";
    private const float TerrainNoHitLimit = 1.0e30f;

    private float _dragThresholdPixels = 8f;
    private float _clickPickRadiusPixels = 45f;
    private float _formationSpacing = 1.5f;

    private Panel _selectionBoxPanel;
    private Node _terrain;

    private readonly List<UnitSelection> _selectedUnits = new List<UnitSelection>();
    private bool _isSelecting = false;
    private bool _isDragSelecting = false;
    private Vector2 _dragStartPosition = Vector2.Zero;

    public override void _Ready()
    {
        _selectionBoxPanel = GetNode<Panel>("SelectionCanvasLayer/SelectionBoxPanel");
        _terrain = GetNodeOrNull<Node>("../Terrain3D");
        _selectionBoxPanel.Visible = false;

        if (_terrain == null)
        {
            GD.PushWarning("Terrain3D node not found; right-click movement will use a flat plane.");
        }
    }

    public override void _UnhandledInput(InputEvent inputEvent)
    {
        if (inputEvent.IsActionPressed(SelectAction))
        {
            _isSelecting = true;
            _isDragSelecting = false;
            _dragStartPosition = GetViewport().GetMousePosition();
            GetViewport().SetInputAsHandled();
            return;
        }

        if (inputEvent.IsActionReleased(SelectAction) && _isSelecting)
        {
            FinishSelection(GetViewport().GetMousePosition());
            GetViewport().SetInputAsHandled();
            return;
        }

        if (inputEvent.IsActionPressed(CommandAction))
        {
            IssueMoveCommand(GetViewport().GetMousePosition());
            return;
        }

        InputEventMouseMotion mouseMotion = inputEvent as InputEventMouseMotion;

        if (_isSelecting && mouseMotion != null)
        {
            UpdateDragSelection(GetViewport().GetMousePosition());
        }
    }

    private void UpdateDragSelection(Vector2 mousePosition)
    {
        if (!_isDragSelecting)
        {
            if ((mousePosition - _dragStartPosition).Length() < _dragThresholdPixels)
            {
                return;
            }

            _isDragSelecting = true;
            _selectionBoxPanel.Visible = true;
        }

        Rect2 selectionRect = new Rect2(_dragStartPosition, Vector2.Zero).Expand(mousePosition);
        _selectionBoxPanel.Position = selectionRect.Position;
        _selectionBoxPanel.Size = selectionRect.Size;

        SelectUnitsInRect(selectionRect);
    }

    private void FinishSelection(Vector2 mousePosition)
    {
        if (!_isDragSelecting)
        {
            SelectSingleUnit(mousePosition);
        }

        _isSelecting = false;
        _isDragSelecting = false;
        _selectionBoxPanel.Visible = false;
    }

    private bool IsSelectableUnit(UnitSelection unit)
    {
        return unit.Attributes.AllianceState == AllianceStateEnum.Owned && unit.Attributes.IsAlive;
    }

    private void SelectUnitsInRect(Rect2 selectionRect)
    {
        Camera3D camera = GetViewport().GetCamera3D();

        if (camera == null)
        {
            return;
        }

        IReadOnlyList<UnitSelection> allUnits = UnitSelection.AllSelectableUnits;
        _selectedUnits.Clear();

        for (int i = 0; i < allUnits.Count; i++)
        {
            UnitSelection unit = allUnits[i];
            bool isInsideRect = false;

            if (IsSelectableUnit(unit))
            {
                Vector3 selectionPoint = unit.GetSelectionPoint();

                if (!camera.IsPositionBehind(selectionPoint))
                {
                    Vector2 screenPoint = camera.UnprojectPosition(selectionPoint);
                    isInsideRect = selectionRect.HasPoint(screenPoint);
                }
            }

            unit.SetSelected(isInsideRect);

            if (isInsideRect)
            {
                _selectedUnits.Add(unit);
            }
        }
    }

    private void SelectSingleUnit(Vector2 clickPosition)
    {
        Camera3D camera = GetViewport().GetCamera3D();

        if (camera == null)
        {
            return;
        }

        IReadOnlyList<UnitSelection> allUnits = UnitSelection.AllSelectableUnits;
        UnitSelection closestUnit = null;
        float closestDistance = _clickPickRadiusPixels;

        for (int i = 0; i < allUnits.Count; i++)
        {
            UnitSelection unit = allUnits[i];

            if (!IsSelectableUnit(unit))
            {
                continue;
            }

            Vector3 selectionPoint = unit.GetSelectionPoint();

            if (camera.IsPositionBehind(selectionPoint))
            {
                continue;
            }

            float screenDistance = camera.UnprojectPosition(selectionPoint).DistanceTo(clickPosition);

            if (screenDistance <= closestDistance)
            {
                closestDistance = screenDistance;
                closestUnit = unit;
            }
        }

        _selectedUnits.Clear();

        for (int i = 0; i < allUnits.Count; i++)
        {
            UnitSelection unit = allUnits[i];
            bool isClosestUnit = unit == closestUnit;

            unit.SetSelected(isClosestUnit);

            if (isClosestUnit)
            {
                _selectedUnits.Add(unit);
            }
        }
    }

    private void IssueMoveCommand(Vector2 screenPosition)
    {
        for (int i = _selectedUnits.Count - 1; i >= 0; i--)
        {
            UnitSelection unit = _selectedUnits[i];

            if (!IsInstanceValid(unit) || !unit.IsInsideTree())
            {
                _selectedUnits.RemoveAt(i);
            }
        }

        if (_selectedUnits.Count == 0)
        {
            return;
        }

        Vector3 groundPoint;
        bool isGroundFound = TryGetGroundPoint(screenPosition, _selectedUnits[0].WorldPosition.Y, out groundPoint);

        if (!isGroundFound)
        {
            return;
        }

        int columnCount = Mathf.CeilToInt(Mathf.Sqrt(_selectedUnits.Count));
        int rowCount = Mathf.CeilToInt((float)_selectedUnits.Count / columnCount);

        for (int i = 0; i < _selectedUnits.Count; i++)
        {
            UnitMovement movement = _selectedUnits[i].Movement;

            if (movement == null)
            {
                continue;
            }

            int column = i % columnCount;
            int row = i / columnCount;
            float offsetX = (column - ((columnCount - 1) * 0.5f)) * _formationSpacing;
            float offsetZ = (row - ((rowCount - 1) * 0.5f)) * _formationSpacing;

            movement.MoveTo(groundPoint + new Vector3(offsetX, 0f, offsetZ));
        }

        GetViewport().SetInputAsHandled();
    }

    private bool TryGetGroundPoint(Vector2 screenPosition, float fallbackHeight, out Vector3 groundPoint)
    {
        groundPoint = Vector3.Zero;

        Camera3D camera = GetViewport().GetCamera3D();

        if (camera == null)
        {
            return false;
        }

        Vector3 rayOrigin = camera.ProjectRayOrigin(screenPosition);
        Vector3 rayDirection = camera.ProjectRayNormal(screenPosition);

        if (_terrain != null)
        {
            Vector3 intersection = _terrain.Call(TerrainGetIntersectionMethod, rayOrigin, rayDirection).AsVector3();

            if (float.IsFinite(intersection.X) && Mathf.Abs(intersection.X) < TerrainNoHitLimit)
            {
                groundPoint = intersection;
                return true;
            }
        }

        Plane groundPlane = new Plane(Vector3.Up, fallbackHeight);
        Vector3? planeHit = groundPlane.IntersectsRay(rayOrigin, rayDirection);

        if (planeHit.HasValue)
        {
            groundPoint = planeHit.Value;
            return true;
        }

        return false;
    }
}