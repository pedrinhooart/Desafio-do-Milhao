using UnityEngine;

namespace DesafioDoMilhao
{
    /// <summary>Composition root for the scene. The generated Main scene needs only this component.</summary>
    public sealed class GameBootstrap : MonoBehaviour
    {
        public GameSession Session { get; private set; }
        public WorldBuilder World { get; private set; }
        public PlayerController Player { get; private set; }
        public GameUI UI { get; private set; }
        private GameAudio audioPlayer;
        public bool CanControlWorld => Session != null && Session.HasStarted && UI != null && !UI.ModalVisible;

        private void Awake()
        {
            Application.targetFrameRate = 60;
            Session = gameObject.AddComponent<GameSession>();
            audioPlayer = gameObject.AddComponent<GameAudio>();
            World = gameObject.AddComponent<WorldBuilder>();
            World.Build();
            Player = World.SpawnPlayer(Session.Avatar, Session.Data.worldX);
            Player.Configure(this);
            var follow = World.Camera.gameObject.AddComponent<FollowCamera>();
            follow.target = Player.transform;
            UI = gameObject.AddComponent<GameUI>();
            UI.Initialize(this);
            Session.Changed += UI.RefreshHud;
        }

        private void Start() => UI.ShowMenu();

        public void EnterWorld()
        {
            if (!Session.HasStarted) return;
            Player.RefreshAppearance();
            Player.TeleportToSource(Session.Data.worldX);
            UI.ShowWorld();
            PlayTone(720);
        }

        public void StartNewJourney(AvatarAppearance avatar)
        {
            Session.BeginJourney(avatar);
            Player.RefreshAppearance();
            Player.TeleportToSource(Session.Data.worldX);
            UI.ShowWorld();
            PlayTone(850);
        }

        public void Interact()
        {
            if (!CanControlWorld) return;
            var target = Player.Nearby ?? World.FindClosest(Player.transform.position);
            if (target == null) return;
            PlayTone(540);
            switch (target.type)
            {
                case InteractionType.Portal:
                    UI.ShowStages(target.categoryIndex);
                    break;
                case InteractionType.Npc:
                case InteractionType.Sign:
                    UI.ShowDialog(target.displayName, target.message);
                    break;
                case InteractionType.Chest:
                    if (Session.OpenChest(target.id, target.reward))
                        UI.ShowChestReward(target.displayName, target.reward);
                    else
                        UI.ShowDialog(target.displayName, "Este baú já foi aberto. Continue a exploração!");
                    break;
                case InteractionType.FinalChest:
                    if (Session.Data.correctCount >= GameCatalog.Prizes.Length)
                    {
                        Session.TryOpenFinalChest();
                        UI.ShowVictory();
                        PlayTone(1100);
                    }
                    else
                        UI.ShowDialog("Grande Baú Dourado", $"O baú exige {GameCatalog.Prizes.Length} respostas corretas para abrir. Você já conquistou {Session.Data.correctCount}/{GameCatalog.Prizes.Length} marcos da escada.");
                    break;
            }
        }

        public void PlayTone(float frequency) => audioPlayer.Play(frequency, Session.Data.soundEnabled);
        private void OnApplicationQuit() => Session?.Save();
    }
}
