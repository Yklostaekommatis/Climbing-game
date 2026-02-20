using Godot;
using System;

public partial class Climber : CharacterBody2D
{
	[Export] float Speed = 300.0f;
	[Export] float JumpVelocity = -400.0f;
	[Export] float LedgeJumpVelocity = -250.0f;
	bool isFacingWall = false;
	bool isJumping = false;
	[Export] CollisionShape2D lowerBody;
	[Export] Node2D upPoint;
	[Export] Node2D downPoint;
	[Export] CollisionShape2D hands;
	[Export] RayCast2D legs;
	bool pickUsed = false;

	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;
		
		// Handle Jump.
		if (Input.IsActionJustPressed("ui_accept"))
		{
			if (IsOnFloor() || !pickUsed && isFacingWall)
			{
				hands.SetDeferred("disabled", true);
				if (isFacingWall)
				{
					velocity.Y = LedgeJumpVelocity;
				}
				else
				{
					velocity.Y = JumpVelocity;
				}
				
				// Pull legs up.
				lowerBody.Position = upPoint.Position;
				
				pickUsed = true;
			}
		}
		
		// Add the gravity.
		if (!IsOnFloor())
		{
			velocity += GetGravity() * (float)delta * 4;
			// Grab ledges, activate hands collider when falling down.
			if (velocity.Y > 0)
			{
				hands.SetDeferred("disabled", false);
				// Stand back up.
				Tween tween = CreateTween();
				tween.TweenProperty(lowerBody, "position", downPoint.Position, 0.1f);
			}
		}
		// Stop grabbing.
		else if (legs.IsColliding())
		{
			pickUsed = false;
			hands.SetDeferred("disabled", true);
		}
		
		// Check if player is facing a wall.
		var spaceState = GetWorld2D().DirectSpaceState;
		var query = PhysicsRayQueryParameters2D.Create(GlobalPosition, GlobalPosition + GlobalTransform.X * 64f);;
		var result = spaceState.IntersectRay(query);
		if (result.ContainsKey("normal"))
		{
			Vector2 wallNormal = (Vector2)result["normal"];
			if (Mathf.Abs((GlobalTransform.X.AngleTo(wallNormal * -1))) < ((Mathf.Pi)/6))
			{
				isFacingWall = true;
			}
		}
		else
		{
			isFacingWall = false;
		}
		
		// Get the input direction and handle the movement/deceleration.
		// As good practice, you should replace UI actions with custom gameplay actions.
		Vector2 direction = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");
		if (direction != Vector2.Zero)
		{
			velocity.X = direction.X * Speed;
		}
		else
		{
			velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
		}

		Velocity = velocity;
		MoveAndSlide();
	}
}
