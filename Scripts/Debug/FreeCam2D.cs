using System.ComponentModel.Design;
using Godot;

namespace BiomeArchitect.Debug
{
    public sealed partial class FreeCam2D : Camera2D
    {
        private const float BASE_MOVE_SPEED_PX = 1200f;
        private const float FAST_MULT = 3.0f;
        private const float SLOW_MULT = 0.35f;
        private const float BASE_ZOOM_STEP = 0.1f;
        private const float MIN_ZOOM = 0.1f;
        private const float MAX_ZOOM = 6f;

        public override void _Ready()
        {
            MakeCurrent();
            GetTree().Root.GrabFocus();
            Input.MouseMode = Input.MouseModeEnum.Visible;
        }

        public override void _Process(double delta)
        {
            Vector2 input = Vector2.Zero;
            if (Input.IsActionPressed("cam_left")) input.X -= 1.0f;
            if (Input.IsActionPressed("cam_right")) input.X += 1.0f;
            if (Input.IsActionPressed("cam_up")) input.Y -= 1.0f;
            if (Input.IsActionPressed("cam_down")) input.Y += 1.0f;
            if (input != Vector2.Zero) input = input.Normalized();
            float mult = GetSpeedMultiplier();
            float speed = BASE_MOVE_SPEED_PX * mult;
            GlobalPosition += input * speed * (float)delta;
        }

        public override void _UnhandledInput(InputEvent @event)
        {
            if (@event.IsActionPressed("cam_zoom_in"))
            {
                ApplyZoom(+1);
                GetViewport().SetInputAsHandled();
            }
            else if (@event.IsActionPressed("cam_zoom_out"))
            {
                ApplyZoom(-1);
                GetViewport().SetInputAsHandled();
            }
        }

        private float GetSpeedMultiplier()
        {
            bool fast = Input.IsActionPressed("cam_fast");
            bool slow = Input.IsActionPressed("cam_slow");
            if (fast && slow) return 1f;
            if (fast) return FAST_MULT;
            if (slow) return SLOW_MULT;
            return 1f;
        }

        private void ApplyZoom(int d)
        {
            float mult = GetSpeedMultiplier();
            float step = BASE_ZOOM_STEP * mult;
            float factor = (d > 0) ? (1f - step) : (1f + step);
            Vector2 next = Zoom * factor;
            float clamped = Mathf.Clamp(next.X, MIN_ZOOM, MAX_ZOOM);
            Zoom = new Vector2(clamped, clamped);
        }
    }
}