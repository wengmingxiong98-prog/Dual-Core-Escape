using System.Collections.Generic;
using UnityEngine;

namespace DualCore
{
    /// <summary>逃生门：触发结局对话，然后显示结算画面。</summary>
    public class EscapeDoor : Interactable
    {
        public SpriteRenderer panel;
        bool used;

        public override string Prompt => "[E] Open exit";

        public override bool CanInteract(PlayerController p)
        {
            return !used && base.CanInteract(p);
        }

        public override void Interact(PlayerController p)
        {
            used = true;
            var gm = GameManager.I;
            gm.AtExit=true;
            if(gm.energy){
                panel.color=Color.cyan;
                gm.Finish();
                return;
            }
            var lines = new List<Line>
            {
                new Line("System", "Core A detected. Core B detected. Access granted. Exit open."),
                new Line("Zero", "It's open! Come on, Nova. That's the real sky out there!"),
            };
            if (gm != null && gm.LinQuestDone)
                lines.Add(new Line("Dr. Lin", "Wait for me! Let's go, all three of us!"));
            else
                lines.Add(new Line("Dr. Lin", "Some chips are still missing... At least we made it out."));

            SoundManager.Play("door");
            if (panel != null) panel.color = new Color(0.6f, 1f, 0.7f);
            DialogueSystem.I.Play(lines.ToArray(), () =>
            {
                if (GameManager.I != null) GameManager.I.Finish();
            });
        }
    }
}
