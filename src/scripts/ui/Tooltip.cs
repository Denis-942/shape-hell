using Godot;

namespace Game;

[GlobalClass]
public partial class Tooltip : Control
{
    [Export]
    public Control Target { get; set; }
    [Export]
    public Vector2 Offset { get; set; }


    public override void _Ready()
    {
        VisibilityChanged += () =>
        {
            SetProcess(Visible);
        };
        Hide();
    }

    public override void _Process(double delta)
    {
        if (Target == null) return;

        Position = Target.GlobalPosition + Offset;
    }
}
