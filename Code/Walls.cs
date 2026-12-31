using Godot;
using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Reflection.Metadata;
using System.Security.Cryptography.X509Certificates;

public partial class Walls : Node2D
{
	float timer = 0;
	int x, y;
	const string path = "Code/stop.txt";
	Random rnd = new Random();
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		x = -100;
		//Hide();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if(File.ReadAllText(path) == "0")
		{
			//Show();
			if (x < -50)
			{
				x = 1152;
				y = rnd.Next(-100, 630);
			}

			if (Input.IsActionPressed("dash") && timer <= 0)
			{
				x -= 150;
				timer = 3;

				//sound effecty
				var streamPlayer = GetNode<AudioStreamPlayer>("AudioStreamPlayer");
				streamPlayer.Stream = GD.Load<AudioStream>("res://Assets/Sound_effects/dash.mp3");
				streamPlayer.Play();
			}

			x -= 5;
			timer -= (float)delta;

			Position = new Vector2(x, y);
		}
		else if(Input.IsKeyPressed(Key.R))
		{
			x = -100;
			File.WriteAllText(path, "0");
		}

		/*
		Co dál?
		více zdí, lepší náhodnost, používání assetů
		*/
	}
}
