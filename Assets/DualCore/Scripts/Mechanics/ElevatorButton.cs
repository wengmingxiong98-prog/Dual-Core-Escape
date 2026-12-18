using UnityEngine;

namespace DualCore
{
    /// <summary>楼层呼叫按钮：把货梯叫到这一层。</summary>
    public class ElevatorButton : Interactable
    {
        public Elevator elevator;
        public int stop;

        public override string Prompt => "[E] Call lift";

        public override bool CanInteract(PlayerController p)
        {
            return elevator != null && !elevator.Moving && base.CanInteract(p);
        }

        public override void Interact(PlayerController p)
        {
            SoundManager.Play("click");
            elevator.Request(stop);
        }
    }
}
