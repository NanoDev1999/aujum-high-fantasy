// UnitSelection.cs
using Godot;
using System.Collections.Generic;

public partial class UnitSelection : Node
{
    private static readonly List<UnitSelection> _allSelectableUnits = new List<UnitSelection>();

    public static IReadOnlyList<UnitSelection> AllSelectableUnits
    {
        get
        {
            return _allSelectableUnits;
        }
    }

    private float _selectionHeightOffset = 1f;

    private Node3D _body;
    private MeshInstance3D _selectionRing;
    private bool _isSelected = false;

    public UnitAttributes Attributes { get; private set; }
    public UnitMovement Movement { get; private set; }

    public bool IsSelected
    {
        get
        {
            return _isSelected;
        }
    }

    public Vector3 WorldPosition
    {
        get
        {
            return _body.GlobalPosition;
        }
    }

    public override void _Ready()
    {
        _body = GetParent<Node3D>();
        Attributes = GetNodeOrNull<UnitAttributes>("../UnitAttributes");
        Movement = GetNodeOrNull<UnitMovement>("../UnitMovement");
        _selectionRing = GetNodeOrNull<MeshInstance3D>("../SelectionRingMeshInstance3D");

        if (_body == null || Attributes == null || _selectionRing == null)
        {
            GD.PushError("UnitSelection needs a Node3D parent with UnitAttributes and SelectionRingMeshInstance3D siblings.");
            return;
        }

        _selectionRing.Visible = false;
        _allSelectableUnits.Add(this);
    }

    public override void _ExitTree()
    {
        _allSelectableUnits.Remove(this);
    }

    public Vector3 GetSelectionPoint()
    {
        return _body.GlobalPosition + (Vector3.Up * _selectionHeightOffset);
    }

    public void SetSelected(bool isSelected)
    {
        _isSelected = isSelected;
        _selectionRing.Visible = isSelected;
    }
}