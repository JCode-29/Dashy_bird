using Godot;
using System;
using System.Runtime.InteropServices;

public partial class Area2d : Area2D
{
	float x = 50, y;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		x = 150;
		y = GetViewportRect().Size.Y / 2;
		Position = new Vector2(x, y); //doplň odečet z hráčovo výšky
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (Input.IsActionPressed("up"))
		{
			y -= 10;
			Position = new Vector2(x, y);
		}
		if (Input.IsActionPressed("down"))
		{
			y += 10;
			Position = new Vector2(x, y);
		}
		if (Input.IsActionPressed("dash"))
		{
			//doplnit pro nesmrtelnost při používání teto akce
		}

		
		//key map event - přidat input kláves (input map)
	}
}
