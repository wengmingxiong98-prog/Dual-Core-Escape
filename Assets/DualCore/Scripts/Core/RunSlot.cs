using UnityEngine;

namespace DualCore
{
    // A slot represents a checkpoint, not the instantaneous position of moving machinery.
    [System.Serializable]
    public class RunSlot
    {
        const string Root="DualCore.run.v1.";
        static string Key(int id)=>Root+id;
        public static int Last=>Mathf.Clamp(PlayerPrefs.GetInt(Root+"last"),0,1);
        public static bool HasProgress(){
            for(int i=0;i<2;i++)
                if(PlayerPrefs.HasKey(Key(i)) || Journey.Best(i==1)>0 ||
                    Journey.Stars(i==1)>0 || Journey.Found(i==1)>0)return true;
            return false;
        }
        public static void NewGame(){
            for(int i=0;i<2;i++){
                PlayerPrefs.DeleteKey(Key(i));
                Journey.Forget(i==1);
            }
            PlayerPrefs.DeleteKey(Root+"last");
            PlayerPrefs.Save();
        }
        public Vector2 spawn;
        public int gems,chips,deaths,taken,drones;
        public float seconds;
        public bool jump,push,accepted,done,dash,archive,observatory,secret;
        public static RunSlot Read(int id){
            string data=PlayerPrefs.GetString(Key(id),"");
            if(data.Length==0)return null;
            try{
                var a=data.Split(',');
                if(a.Length!=9)return null;
                int N(int i)=>int.Parse(a[i],System.Globalization.CultureInfo.InvariantCulture);
                bool Has(int bit)=>(N(8)&bit)!=0;
                var s=new RunSlot{spawn=new Vector2(N(0)/1000f,N(1)/1000f),seconds=N(2)/100f,
                    gems=N(3),chips=N(4),deaths=N(5),taken=N(6),drones=N(7),jump=Has(1),push=Has(2),
                    accepted=Has(4),done=Has(8),dash=Has(16),archive=Has(32),observatory=Has(64),secret=Has(128)};
                return s!=null && s.spawn.x>=2 && s.spawn.x<=152 && s.spawn.y>=0 && s.spawn.y<22?s:null;
            }catch(System.FormatException){return null;}catch(System.OverflowException){return null;}
        }
        public static void Save(GameManager gm){
            if(!gm || !gm.runActive || gm.Finished || gm.AtExit)return;
            var e=gm.energy;
            var s=new RunSlot{spawn=gm.CheckpointPos,gems=gm.Gems,chips=gm.Chips,deaths=gm.Deaths,
                seconds=gm.PlayTime,taken=gm.pickupsTaken,jump=gm.HasDoubleJump,push=gm.HasGloves,
                accepted=gm.LinQuestAccepted,done=gm.LinQuestDone};
            if(e){
                s.dash=e.Unlocked;s.secret=e.Secret;s.archive=e.rooms.Archive;s.observatory=e.rooms.Observatory;
                foreach(var drone in gm.GetComponentsInChildren<RelayStation>(true))
                    if(drone.Saved)s.drones|=1<<drone.Index;
            }
            int id=e?1:0;
            PlayerPrefs.SetInt(Root+"last",id);
            int flags=(s.jump?1:0)|(s.push?2:0)|(s.accepted?4:0)|(s.done?8:0)|(s.dash?16:0)|
                (s.archive?32:0)|(s.observatory?64:0)|(s.secret?128:0);
            PlayerPrefs.SetString(Key(id),string.Join(",",new int[]{Mathf.RoundToInt(s.spawn.x*1000),
                Mathf.RoundToInt(s.spawn.y*1000),Mathf.RoundToInt(s.seconds*100),s.gems,s.chips,s.deaths,s.taken,s.drones,flags}));
            PlayerPrefs.Save();
        }
        public static void Complete(bool second){
            PlayerPrefs.DeleteKey(Key(second?1:0));
            PlayerPrefs.SetInt(Root+"last",second?0:1);
            PlayerPrefs.Save();
        }
        public void Restore(GameManager gm){
            gm.CheckpointPos=spawn;gm.Gems=gems;gm.Chips=chips;gm.Deaths=deaths;gm.PlayTime=seconds;
            gm.HasDoubleJump=jump;gm.HasGloves=push;gm.LinQuestAccepted=accepted;gm.LinQuestDone=done;
            gm.pickupsTaken=taken;
            foreach(var item in gm.GetComponentsInChildren<Pickup>())
                if((taken & item.Bit)!=0)item.gameObject.SetActive(false);
            foreach(var cp in gm.GetComponentsInChildren<Checkpoint>())
                if((cp.SpawnPoint-spawn).sqrMagnitude<.001f)cp.Activate(false);
            var e=gm.energy;
            if(e){
                e.Unlocked=dash;e.Secret=secret;e.Passed=spawn.x>=85;
                e.rooms.Restore(archive,observatory);
                foreach(var drone in gm.GetComponentsInChildren<RelayStation>(true))
                    if((drones & (1<<drone.Index))!=0){drone.gameObject.SetActive(false);e.Rescued++;}
            }
            var hero=PlayerController.Instance;
            hero.transform.position=spawn;
            hero.GetComponent<Rigidbody2D>().position=spawn;
            CameraFollow.Instance.Snap();
        }
    }
}
