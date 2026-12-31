using Godot;
using System;
using System.IO;
using System.Runtime.InteropServices;

public partial class Area2d : Area2D
{
	float x = 50, y;
	const string path = "Code/stop.txt";
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		File.WriteAllText(path, "0");

		AreaEntered += Collision;
		x = 150;
		y = GetViewportRect().Size.Y / 2;
		Position = new Vector2(x, y); //doplň odečet z hráčovo výšky
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if(File.ReadAllText(path) == "0")
		{
			if (Input.IsActionPressed("up") && Position.Y >= 0)
			{
				y -= 10;
				Position = new Vector2(x, y);
			}
			if (Input.IsActionPressed("down") && Position.Y <= GetViewportRect().Size.Y - 30)
			{
				y += 10;
				Position = new Vector2(x, y);
			}
		}
	}
	public void Collision(Area2D area)
	{
		var streamPlayer = GetNode<AudioStreamPlayer>("AudioStreamPlayer");
		streamPlayer.Stream = GD.Load<AudioStream>("res://Assets/Sound_effects/death.mp3");
		streamPlayer.Play();

		File.WriteAllText(path, "1");

		//zastavit hru
		//dalsi veci: GUI, obrazky, levli u zdi
	}
}
