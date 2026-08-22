using Godot;
using Godot.Collections;
using System;

public partial class LevelManagerConstants : Node
{
    [Export]
    public PackedScene[] levels;

    [Export]
    public Texture2D[] icons;

    public string[] names =
    {
        "Roots",
        "Stairs",
        "Jumps"
    };
}
