using Godot;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Reflection.Metadata;

public partial class Walls : Node2D
{
	int secundes;
	int x, y;
	Random rnd = new Random();
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		//Position = new Vector2(-100, 0);
		//Hide();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		Show();
		if (x < -50)
		{
			x = 1152;
			y = rnd.Next(120, 630);
		}

		if (Input.IsActionPressed("dash") && secundes <= 0)
		{
			x -= 150;
			//nastavit časovač omezení pro používání této akce
		}

		x -= 5;
		secundes -= 1;

		Position = new Vector2(x, y);

		/*
		Co dál?
		více zdí, lepší náhodnost, používání assetů
		*/
	}
}
