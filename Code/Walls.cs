using Godot;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Reflection.Metadata;
using System.Security.Cryptography.X509Certificates;

public partial class Walls : Node2D
{
	float timer = 0;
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

		if (Input.IsActionPressed("dash") && timer <= 0)
		{
			x -= 150;
			timer = 3;

			//sound effecty
			var streamPlayer = GetNode<AudioStreamPlayer2D>("AudioStreamPlayer2D");
			streamPlayer.Stream = GD.Load<AudioStream>("res://Assets/Sound_effects/dash.mp3");
			streamPlayer.Play();
		}

		x -= 5;
		timer -= (float)delta;

		Position = new Vector2(x, y);

		/*
		Co dál?
		více zdí, lepší náhodnost, používání assetů
		*/
	}
}
