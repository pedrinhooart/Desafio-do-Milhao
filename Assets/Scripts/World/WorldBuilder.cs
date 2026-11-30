using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace DesafioDoMilhao
{
    /// <summary>Creates the complete six-region 2D world using SpriteRenderer and 2D colliders.</summary>
    public sealed class WorldBuilder : MonoBehaviour
    {
        public const float PixelsPerUnit = 30f;
        /// <summary>Altura (em unidades) da superfície do chão, onde pés, baús, placas e portais se apoiam.</summary>
        public const float GroundTop = -2.70f;
        /// <summary>Distância entre o pivô do avatar e a sola das botas (ver AvatarRenderer).</summary>
        public const float AvatarFootOffset = 1.07f;
        public const float StandingY = GroundTop + AvatarFootOffset;
        private const float PlatformCenterY = -0.33f;
        private const float PlatformThickness = .24f;
        private const float InteractionVerticalReach = 2.2f;
        private readonly List<Interactable> interactables = new List<Interactable>();
        private Transform worldRoot;
        private Camera worldCamera;

        public Camera Camera => worldCamera;
        public static float ToWorldX(float sourceX) => sourceX / PixelsPerUnit;
        public static float ToSourceX(float worldX) => worldX * PixelsPerUnit;

        public void Build()
        {
            worldRoot = new GameObject("Mundo 2D - Seis Regiões").transform;
            BuildCamera();
            foreach (var region in GameCatalog.Regions) BuildRegion(region);
            BuildPlatforms();
            BuildBoundaries();
            BuildDecorations();
            BuildInteractions();
        }

        public PlayerController SpawnPlayer(AvatarAppearance appearance, float sourceX)
        {
            var player = new GameObject("Jogador", typeof(Rigidbody2D), typeof(CapsuleCollider2D), typeof(PlayerController));
            player.transform.SetParent(worldRoot, false);
            player.transform.position = new Vector3(ToWorldX(sourceX), StandingY + .02f, 0f);
            player.layer = PlayerLayer;
            var body = player.GetComponent<Rigidbody2D>();
            body.gravityScale = PlayerController.GravityScale;
            body.freezeRotation = true;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            var collider = player.GetComponent<CapsuleCollider2D>();
            collider.size = new Vector2(.72f, 1.48f);
            // Base da cápsula alinhada à sola das botas do avatar (-1,07), para o personagem pisar no chão visível.
            collider.offset = new Vector2(0, .74f - AvatarFootOffset);
            var avatar = player.AddComponent<AvatarRenderer>();
            avatar.Render(appearance);
            player.AddComponent<AvatarAnimator>();
            return player.GetComponent<PlayerController>();
        }

        public const int GroundLayer = 6;
        public const int PlayerLayer = 7;

        /// <summary>
        /// Objeto interativo mais próximo na horizontal. Cada tipo tem o pivô em alturas diferentes (portal, baú,
        /// NPC), então a altura só limita o alcance: estando sobre uma plataforma não se interage com o que está abaixo.
        /// </summary>
        public Interactable FindClosest(Vector2 position, float range = 1.45f)
        {
            Interactable closest = null;
            var best = range;
            foreach (var item in interactables)
            {
                if (item == null) continue;
                var itemPosition = (Vector2)item.transform.position;
                if (Mathf.Abs(position.y - itemPosition.y) > InteractionVerticalReach) continue;
                var distance = Mathf.Abs(position.x - itemPosition.x);
                if (distance < best) { best = distance; closest = item; }
            }
            return closest;
        }

        public string RegionNameFor(float sourceX)
        {
            foreach (var region in GameCatalog.Regions)
                if (sourceX >= region.start && sourceX < region.end) return region.name;
            return GameCatalog.Regions[GameCatalog.Regions.Length - 1].name;
        }

        private void BuildCamera()
        {
            var cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            cameraObject.tag = "MainCamera";
            worldCamera = cameraObject.GetComponent<Camera>();
            worldCamera.orthographic = true;
            worldCamera.orthographicSize = 5.4f;
            worldCamera.clearFlags = CameraClearFlags.SolidColor;
            worldCamera.backgroundColor = GameCatalog.ColorFromHex("#1c3655");
            cameraObject.transform.position = new Vector3(4, 0, -10);
        }

        private void BuildRegion(RegionData region)
        {
            var width = ToWorldX(region.end - region.start);
            var center = ToWorldX((region.start + region.end) / 2f);
            Block("Céu - " + region.name, new Vector2(center, 2.8f), new Vector2(width, 16f), GameCatalog.ColorFromHex(region.sky), -100);
            var ground = Block("Chão - " + region.name, new Vector2(center, -3.35f), new Vector2(width, 1.3f), GameCatalog.ColorFromHex(region.ground), -10);
            ground.layer = GroundLayer;
            ground.AddComponent<BoxCollider2D>();
            Block("Grama - " + region.name, new Vector2(center, -2.72f), new Vector2(width, .14f), GameCatalog.ColorFromHex("#a6c97c"), -8);
            // TextMeshPro 3D usa 0,1 unidade por ponto: tamanho 7 ≈ letras de meia unidade, legíveis com a câmera atual.
            WorldText("Placa de região - " + region.name, region.name, new Vector2(center, 3.75f), 7f, new Vector2(width - 1f, 1.6f), new Color(1f, .95f, .75f, .85f), -70);
        }

        private TextMeshPro WorldText(string objectName, string value, Vector2 position, float fontSize, Vector2 size, Color color, int sortingOrder)
        {
            var label = new GameObject(objectName, typeof(TextMeshPro));
            label.transform.SetParent(worldRoot, false);
            label.transform.position = new Vector3(position.x, position.y, 0);
            var tmp = label.GetComponent<TextMeshPro>();
            tmp.rectTransform.sizeDelta = size;
            tmp.text = value; tmp.fontSize = fontSize; tmp.alignment = TextAlignmentOptions.Center; tmp.color = color; tmp.sortingOrder = sortingOrder;
            tmp.textWrappingMode = TextWrappingModes.NoWrap; tmp.overflowMode = TextOverflowModes.Overflow;
            return tmp;
        }

        private void BuildPlatforms()
        {
            var platforms = new[] { (460, 100, 252), (920, 112, 250), (1600, 130, 245), (2310, 110, 252), (3000, 112, 246), (3690, 120, 250) };
            foreach (var (x, width, _) in platforms)
            {
                // Base a 0,77 u acima da cabeça do jogador em pé e topo a 2,49 u do chão (o pulo alcança ~2,8 u).
                var platform = Block("Plataforma", new Vector2(ToWorldX(x + width / 2f), PlatformCenterY), new Vector2(ToWorldX(width), PlatformThickness), GameCatalog.ColorFromHex("#816858"), 3);
                platform.layer = GroundLayer;
                // Plataforma de mão única: atravessa-se por baixo e pisa-se por cima, sem bater a cabeça.
                var platformCollider = platform.AddComponent<BoxCollider2D>();
                platformCollider.usedByEffector = true;
                var effector = platform.AddComponent<PlatformEffector2D>();
                effector.useOneWay = true; effector.surfaceArc = 160f; effector.useSideFriction = false;
                Block("Topo da plataforma", new Vector2(ToWorldX(x + width / 2f), PlatformCenterY + PlatformThickness / 2f + .02f), new Vector2(ToWorldX(width), .07f), GameCatalog.ColorFromHex("#a8bc78"), 4);
            }
        }

        private void BuildBoundaries()
        {
            CreateWall("Limite esquerdo", -.4f);
            CreateWall("Limite direito", ToWorldX(GameCatalog.WorldWidth) + .4f);
        }

        private void CreateWall(string label, float x)
        {
            var wall = new GameObject(label, typeof(BoxCollider2D));
            wall.transform.SetParent(worldRoot, false);
            wall.transform.position = new Vector2(x, 0);
            wall.layer = GroundLayer;
            wall.GetComponent<BoxCollider2D>().size = new Vector2(.25f, 15f);
        }

        private void BuildDecorations()
        {
            for (var sourceX = 120; sourceX < GameCatalog.WorldWidth; sourceX += 150)
            {
                var regionIndex = Mathf.Clamp((int)(sourceX / 700), 0, GameCatalog.Regions.Length - 1);
                if (regionIndex < 2)
                {
                    var trunk = Block("Árvore", new Vector2(ToWorldX(sourceX), -1.80f), new Vector2(.22f, 1.8f), GameCatalog.ColorFromHex("#6e493c"), -3);
                    Block("Copa", trunk.transform.position + new Vector3(0, 1f), new Vector2(1.2f, .9f), GameCatalog.ColorFromHex(regionIndex == 0 ? "#3d7955" : "#3b856a"), -2);
                }
                else
                {
                    Block("Ruína ou equipamento", new Vector2(ToWorldX(sourceX), -2.3f), new Vector2(.45f, .65f), GameCatalog.ColorFromHex(regionIndex == 3 ? "#b89879" : "#66766d"), -3);
                }
            }
            BuildLandmark("ESCOLA", 35, "#ae7b54");
            BuildLandmark("TEMPLO ∑", 1510, "#8b81a4");
            BuildLandmark("RUÍNAS", 2240, "#b89879");
            BuildLandmark("LAB", 2920, "#91b6b7");
            BuildLandmark("BIBLIOTECA", 3650, "#996e8e");
        }

        private void BuildLandmark(string title, int sourceX, string color)
        {
            var building = Block(title, new Vector2(ToWorldX(sourceX), -1.48f), new Vector2(3.8f, 2.5f), GameCatalog.ColorFromHex(color), -4);
            // O texto fica fora da hierarquia do prédio: a escala não uniforme do bloco (3,8 × 2,5) distorceria as letras.
            WorldText(title + " texto", title, (Vector2)building.transform.position + new Vector2(0, .55f), 4.5f, new Vector2(3.6f, 1f), Color.white, -3);
        }

        private void BuildInteractions()
        {
            AddNpc(170, "Professora Lia", "Bem-vindo! Ande com A/D, pule com Espaço e use E. Os portais levam a desafios; cada acerto abre uma nova fase.");
            AddSign(330, "Placa da vila", "À esquerda, a vila. À direita: floresta, templo, ruínas, laboratório e biblioteca. Abra o mapa para viajar.");
            AddPortal(380, 5); AddPortal(535, 6); AddChest(610, "Baú da vila", 25);
            AddNpc(740, "Explorador Nilo", "Dica: os portais têm cinco fases. Acerte para ganhar moedas e subir a escada de prêmios!");
            AddPortal(790, 0); AddChest(1130, "Baú da floresta", 40);
            AddSign(1450, "Placa do templo", "Os números abrem caminhos. O portal da Matemática espera por você.");
            AddPortal(1490, 1); AddChest(1840, "Baú do templo", 50);
            AddPortal(2190, 2); AddNpc(2420, "Rei das Ruínas", "A sabedoria vale mais que uma coroa. Complete fases para chegar ao prêmio de um milhão."); AddChest(2590, "Baú das ruínas", 60);
            AddNpc(2830, "Cientista Ada", "Observe, experimente e questione! O laboratório guarda desafios científicos."); AddPortal(2890, 3); AddChest(3220, "Baú do laboratório", 70);
            AddSign(3550, "Placa da biblioteca", "As palavras são chaves. Entre no portal para estudar Português."); AddPortal(3590, 4); AddChest(3890, "Baú dos livros", 80);
            AddFinalChest(4080);
        }

        private void AddPortal(int sourceX, int category)
        {
            var categoryData = GameCatalog.Categories[category];
            // Moldura: centro +0,50 e altura 2,1 → base em pivô −0,55.
            var item = CreateItem("Portal - " + categoryData.name, sourceX, GroundTop + .55f, InteractionType.Portal, categoryData.name, "Entre no portal para iniciar uma fase.");
            item.categoryIndex = category;
            var frame = Block("Moldura", item.transform.position + new Vector3(0, .50f), new Vector2(1.18f, 2.1f), GameCatalog.ColorFromHex("#433e6b"), 8, item.transform);
            Block("Energia", frame.transform.position, new Vector2(.78f, 1.7f), GameCatalog.ColorFromHex(categoryData.color), 9, item.transform);
            Block("Brilho", frame.transform.position, new Vector2(.30f, 1.3f), new Color(.9f, 1f, .85f, .8f), 10, item.transform);
        }

        private void AddNpc(int sourceX, string name, string message)
        {
            var item = CreateItem("NPC - " + name, sourceX, StandingY, InteractionType.Npc, name, message);
            var avatar = item.gameObject.AddComponent<AvatarRenderer>();
            avatar.Render(new AvatarAppearance { shirt = name.Contains("Ada") ? 2 : 1, hair = 2, hairColor = name.Contains("Ada") ? 3 : 0, skin = 1 });
            item.gameObject.AddComponent<AvatarAnimator>();
        }

        private void AddSign(int sourceX, string label, string message)
        {
            // Poste: centro +0,30 e altura 1,2 → base em pivô −0,30.
            var item = CreateItem("Placa - " + label, sourceX, GroundTop + .30f, InteractionType.Sign, label, message);
            Block("Poste", item.transform.position + new Vector3(0, .30f), new Vector2(.16f, 1.2f), GameCatalog.ColorFromHex("#74523b"), 5, item.transform);
            Block("Quadro", item.transform.position + new Vector3(0, .92f), new Vector2(1.45f, .52f), GameCatalog.ColorFromHex("#b48755"), 6, item.transform);
        }

        private void AddChest(int sourceX, string label, int reward)
        {
            // Corpo do baú: centro −0,02 e altura 0,52 → base em pivô −0,28. O id "chest-X" é o que fica no save.
            var item = CreateItem("Baú - " + label, sourceX, GroundTop + .28f, InteractionType.Chest, label, "", "chest-" + sourceX);
            item.reward = reward;
            Block("Baú", item.transform.position + new Vector3(0, -.02f), new Vector2(.90f, .52f), GameCatalog.ColorFromHex("#a76d41"), 7, item.transform);
            Block("Tampa", item.transform.position + new Vector3(0, .27f), new Vector2(.92f, .18f), GameCatalog.ColorFromHex("#e9be67"), 8, item.transform);
            Block("Fechadura", item.transform.position + new Vector3(0, .02f), new Vector2(.15f, .18f), GameCatalog.ColorFromHex("#ffe593"), 9, item.transform);
        }

        private void AddFinalChest(int sourceX)
        {
            // Corpo dourado: centro +0,12 e altura 0,78 → base em pivô −0,27.
            var item = CreateItem("Grande Baú Dourado", sourceX, GroundTop + .27f, InteractionType.FinalChest, "Grande Baú Dourado", "", "final-chest");
            Block("Baú dourado", item.transform.position + new Vector3(0, .12f), new Vector2(1.45f, .78f), GameCatalog.ColorFromHex("#ecb94e"), 8, item.transform);
            Block("Aro dourado", item.transform.position + new Vector3(0, .51f), new Vector2(1.55f, .18f), GameCatalog.ColorFromHex("#fff0a0"), 9, item.transform);
            Block("Fechadura", item.transform.position + new Vector3(0, .10f), new Vector2(.20f, .25f), Color.white, 10, item.transform);
        }

        private Interactable CreateItem(string objectName, int sourceX, float pivotY, InteractionType type, string label, string message, string id = null)
        {
            var itemObject = new GameObject(objectName, typeof(Interactable));
            itemObject.transform.SetParent(worldRoot, false);
            itemObject.transform.position = new Vector2(ToWorldX(sourceX), pivotY);
            var item = itemObject.GetComponent<Interactable>();
            item.id = id ?? objectName; item.displayName = label; item.message = message; item.type = type;
            interactables.Add(item);
            return item;
        }

        private GameObject Block(string label, Vector2 position, Vector2 scale, Color color, int sortingOrder, Transform parent = null)
        {
            var go = new GameObject(label, typeof(SpriteRenderer));
            go.transform.SetParent(parent == null ? worldRoot : parent, false);
            go.transform.position = position;
            go.transform.localScale = scale;
            var renderer = go.GetComponent<SpriteRenderer>(); renderer.sprite = AvatarRenderer.PixelSprite; renderer.color = color; renderer.sortingOrder = sortingOrder;
            return go;
        }
    }
}
