using UnityEngine;

namespace DualCore
{
    public sealed class RelayStation : Interactable
    {
        bool rescued;
        internal bool Saved=>rescued;
        internal int Index {get;private set;}
        public string callSign;
        SpriteRenderer skin;
        float launch=-1;
        Vector3 origin;

        public void Skin(int index)
        {
            Index=index;
            var atlas=Resources.Load<Texture2D>("Relay");
            Rect[] areas={new Rect(25,750,570,410),new Rect(630,745,570,456),
                          new Rect(25,130,576,540)};
            var sprite=Sprite.Create(atlas,areas[index],Vector2.one*.5f,465,0,SpriteMeshType.FullRect);
            skin=Art.AddSprite(gameObject,sprite,Color.white,5);
            origin=transform.position;
        }
        void OnDestroy(){if(skin && skin.sprite)Destroy(skin.sprite);}
        public override string Prompt=>"[E] Rescue "+callSign;
        public override bool CanInteract(PlayerController p)=>!rescued && p.IsGrounded && base.CanInteract(p);
        public override void Interact(PlayerController p)
        {
            if(rescued)return;
            rescued=true;
            launch=Time.time;
            var gm=GameManager.I;
            gm.energy.Rescued++;
            gm.ShowToast(callSign+" reached the station    "+gm.energy.Rescued+" / 3");
            SoundManager.Play("powerup");
            GetComponentInParent<FactoryEffects>().Pulse(transform.position,Color.cyan);
        }
        void Update()
        {
            float t=launch<0?0:Time.time-launch;
            transform.position=origin+new Vector3(t*t*5,Mathf.Sin(Time.time*3+origin.x)*.09f+t*t*7,0);
            if(t>.85f)gameObject.SetActive(false);
        }
    }
}
