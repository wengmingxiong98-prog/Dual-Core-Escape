using UnityEngine;

namespace DualCore
{
    /// <summary>站在轿厢里按 E：在两站之间移动。</summary>
    public class ElevatorCar : Interactable
    {
        public Elevator elevator;

        public override bool CanInteract(PlayerController p)
        {
            if (elevator == null || elevator.Moving || !p.IsGrounded) return false;
            var g = p.GroundCollider;
            return g != null && g.attachedRigidbody == elevator.Body;
        }

        public override string Prompt
        {
            get
            {
                if (elevator == null) return "";
                if (!elevator.Powered) return "[E] Lift offline";
                return elevator.AtTop ? "[E] Go down" : "[E] Go up";
            }
        }

        public override void Interact(PlayerController p)
        {
            elevator.Request(elevator.AtTop ? 0 : 1);
        }
    }
}
