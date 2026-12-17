using Godot;
using ApexCompound.Core;

namespace ApexCompound.Vehicle
{
    public partial class RaycastCarController : RigidBody3D
    {
        [Export] public float EngineForceMax = 4500f;
        [Export] public float MaxSteerAngleDeg = 28f;
        [Export] public float SuspensionRestDist = 0.45f;
        [Export] public float SpringStiffness = 28000f;
        [Export] public float DamperStiffness = 3200f;
        [Export] public float LateralTireGrip = 1.05f;

        private RayCast3D[] _wheels = new RayCast3D[4];
        private float[] _prevCompression = new float[4];
        public VehicleWearState Wear { get; } = new VehicleWearState();

        public override void _Ready()
        {
            _wheels[0] = GetNode<RayCast3D>("WheelFL");
            _wheels[1] = GetNode<RayCast3D>("WheelFR");
            _wheels[2] = GetNode<RayCast3D>("WheelRL");
            _wheels[3] = GetNode<RayCast3D>("WheelRR");
        }

        public override void _PhysicsProcess(double delta)
        {
            float dt = (float)delta;
            float throttle = Input.GetActionStrength("accelerate") - Input.GetActionStrength("brake");
            float steerInput = Input.GetActionStrength("steer_left") - Input.GetActionStrength("steer_right");

            // Apply steering to front wheels
            float steerRad = Mathf.DegToRad(steerInput * MaxSteerAngleDeg);
            _wheels[0].Rotation = new Vector3(0, steerRad, 0);
            _wheels[1].Rotation = new Vector3(0, steerRad, 0);

            float effectiveGrip = LateralTireGrip * Mathf.Lerp(0.65f, 1.0f, Wear.TireIntegrity);
            float effectivePower = EngineForceMax * Mathf.Lerp(0.75f, 1.0f, Wear.EngineHealth);

            for (int i = 0; i < 4; i++)
            {
                RayCast3D wheel = _wheels[i];
                if (!wheel.IsColliding())
                {
                    _prevCompression[i] = 0f;
                    continue;
                }

                Vector3 hitPoint = wheel.GetCollisionPoint();
                float dist = wheel.GlobalPosition.DistanceTo(hitPoint);
                float compression = Mathf.Clamp((SuspensionRestDist - dist) / SuspensionRestDist, 0f, 1f);
                float springVel = (compression - _prevCompression[i]) / dt;
                _prevCompression[i] = compression;

                float suspForce = (compression * SpringStiffness) + (springVel * DamperStiffness);
                Vector3 upDir = wheel.GlobalTransform.Basis.Y;
                Vector3 offset = wheel.GlobalPosition - GlobalPosition;

                ApplyForce(upDir * suspForce, offset);

                // Lateral friction
                Vector3 rightDir = wheel.GlobalTransform.Basis.X;
                Vector3 wheelVel = LinearVelocity + AngularVelocity.Cross(offset);
                float latVel = wheelVel.Dot(rightDir);
                float latForce = -latVel * effectiveGrip * (Mass * 0.25f) / dt * 0.15f;
                ApplyForce(rightDir * latForce, offset);

                // Rear-wheel drive force (indices 2 and 3)
                if (i >= 2 && Mathf.Abs(throttle) > 0.01f)
                {
                    Vector3 fwdDir = -wheel.GlobalTransform.Basis.Z;
                    ApplyForce(fwdDir * (throttle * effectivePower * 0.5f), offset);
                }
            }

            float kmStep = (LinearVelocity.Length() * dt) / 1000f;
            Wear.TickWear(kmStep, Mathf.Abs(throttle), throttle < 0 ? 1f : 0f, 92f);
        }
    }
}
