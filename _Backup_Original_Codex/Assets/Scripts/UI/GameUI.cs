using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DesafioDoMilhao
{
    /// <summary>All menus are native Canvas, Button, Layout Group and TextMeshPro components.</summary>
    public sealed class GameUI : MonoBehaviour
    {
        private GameBootstrap bootstrap;
        private Canvas canvas;
        private GameObject hudRoot, mobileRoot, modalRoot;
        private RectTransform modalContent;
        private TextMeshProUGUI coinsText, scoreText, prizeText, nearText;
        private AvatarAppearance draft;
        private int categoryIndex, stageIndex, selectedAnswer = -1;
        private Action settingsBack;
        public bool ModalVisible { get; private set; }

        public void Initialize(GameBootstrap owner)
        {
            bootstrap = owner;
            EnsureEventSystem();
            var canvasObject = new GameObject("Interface do Desafio", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(transform, false);
            canvas = canvasObject.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 20;
            var scaler = canvasObject.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1280, 720); scaler.matchWidthOrHeight = .5f;
            BuildHud(); BuildModal(); BuildMobileControls();
            ShowWorld();
        }

        private void EnsureEventSystem()
        {
            if (FindAnyObjectByType<EventSystem>() != null) return;
            var events = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            DontDestroyOnLoad(events);
        }

        private void BuildHud()
        {
            hudRoot = new GameObject("HUD", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup));
            hudRoot.transform.SetParent(canvas.transform, false);
            var rect = hudRoot.GetComponent<RectTransform>(); rect.anchorMin = new Vector2(0, 1); rect.anchorMax = new Vector2(1, 1); rect.pivot = new Vector2(.5f, 1); rect.sizeDelta = new Vector2(0, 78);
            hudRoot.GetComponent<Image>().color = new Color(UIFactory.Navy.r, UIFactory.Navy.g, UIFactory.Navy.b, .93f);
            var group = hudRoot.GetComponent<HorizontalLayoutGroup>(); group.padding = new RectOffset(20, 20, 10, 10); group.spacing = 12; group.childAlignment = TextAnchor.MiddleCenter; group.childControlWidth = true; group.childForceExpandWidth = false;
            coinsText = UIFactory.Text(hudRoot.transform, "🪙 0", 20, TextAlignmentOptions.Left, UIFactory.Cream, 48);
            scoreText = UIFactory.Text(hudRoot.transform, "⭐ 0", 20, TextAlignmentOptions.Left, UIFactory.Cream, 48);
            prizeText = UIFactory.Text(hudRoot.transform, "🏆 R$ 0", 20, TextAlignmentOptions.Left, UIFactory.Gold, 48);
            UIFactory.Button(hudRoot.transform, "MAPA", ShowMap, UIFactory.Panel, 48);
            UIFactory.Button(hudRoot.transform, "INVENTÁRIO", ShowInventory, UIFactory.Panel, 48);
            UIFactory.Button(hudRoot.transform, "II", ShowPause, UIFactory.Panel, 48);

            nearText = UIFactory.Text(canvas.transform, "", 18, TextAlignmentOptions.Center, UIFactory.Cream, 38);
            var nearRect = nearText.rectTransform; nearRect.anchorMin = new Vector2(.15f, 0); nearRect.anchorMax = new Vector2(.85f, 0); nearRect.pivot = new Vector2(.5f, 0); nearRect.anchoredPosition = new Vector2(0, 82); nearRect.sizeDelta = new Vector2(0, 42);
        }

        private void BuildModal()
        {
            modalRoot = new GameObject("Painel Modal", typeof(RectTransform), typeof(Image));
            modalRoot.transform.SetParent(canvas.transform, false);
            var rootRect = modalRoot.GetComponent<RectTransform>(); rootRect.anchorMin = Vector2.zero; rootRect.anchorMax = Vector2.one; rootRect.offsetMin = rootRect.offsetMax = Vector2.zero;
            modalRoot.GetComponent<Image>().color = new Color(.02f, .06f, .12f, .86f);
            var panel = new GameObject("Painel de conteúdo", typeof(RectTransform), typeof(Image), typeof(ScrollRect));
            panel.transform.SetParent(modalRoot.transform, false);
            var panelRect = panel.GetComponent<RectTransform>(); panelRect.anchorMin = new Vector2(.5f, .5f); panelRect.anchorMax = new Vector2(.5f, .5f); panelRect.pivot = new Vector2(.5f, .5f); panelRect.sizeDelta = new Vector2(1050, 650);
            panel.GetComponent<Image>().color = UIFactory.Navy;
            var viewport = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(Mask));
            viewport.transform.SetParent(panel.transform, false);
            var viewRect = viewport.GetComponent<RectTransform>(); viewRect.anchorMin = Vector2.zero; viewRect.anchorMax = Vector2.one; viewRect.offsetMin = new Vector2(8, 8); viewRect.offsetMax = new Vector2(-8, -8);
            viewport.GetComponent<Image>().color = Color.white; viewport.GetComponent<Mask>().showMaskGraphic = false;
            var content = new GameObject("Conteúdo", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            content.transform.SetParent(viewport.transform, false);
            modalContent = content.GetComponent<RectTransform>(); modalContent.anchorMin = new Vector2(0, 1); modalContent.anchorMax = new Vector2(1, 1); modalContent.pivot = new Vector2(.5f, 1); modalContent.sizeDelta = Vector2.zero;
            var layout = content.GetComponent<VerticalLayoutGroup>(); layout.padding = new RectOffset(32, 32, 28, 28); layout.spacing = 12; layout.childAlignment = TextAnchor.UpperCenter; layout.childControlWidth = true; layout.childForceExpandWidth = true;
            content.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            var scroll = panel.GetComponent<ScrollRect>(); scroll.viewport = viewRect; scroll.content = modalContent; scroll.horizontal = false; scroll.vertical = true; scroll.scrollSensitivity = 28;
        }

        private void BuildMobileControls()
        {
            mobileRoot = new GameObject("Controles táteis", typeof(RectTransform));
            mobileRoot.transform.SetParent(canvas.transform, false);
            var rootRect = mobileRoot.GetComponent<RectTransform>(); rootRect.anchorMin = Vector2.zero; rootRect.anchorMax = Vector2.one; rootRect.offsetMin = rootRect.offsetMax = Vector2.zero;
            var left = CreateTouchControl("◀", new Vector2(80, 70), new Vector2(66, 66)); left.HeldChanged = held => bootstrap.Player.SetTouchLeft(held);
            var right = CreateTouchControl("▶", new Vector2(158, 70), new Vector2(66, 66)); right.HeldChanged = held => bootstrap.Player.SetTouchRight(held);
            var jump = CreateClickControl("▲", new Vector2(-158, 70), new Vector2(66, 66), () => bootstrap.Player.RequestJump());
            var interact = CreateClickControl("E", new Vector2(-80, 70), new Vector2(66, 66), bootstrap.Interact);
            mobileRoot.SetActive(false);
        }

        private TouchHoldButton CreateTouchControl(string label, Vector2 position, Vector2 size)
        {
            var rect = UIFactory.Create("Controle " + label, mobileRoot.transform, typeof(RectTransform), typeof(Image), typeof(TouchHoldButton));
            rect.anchorMin = new Vector2(0, 0); rect.anchorMax = new Vector2(0, 0); rect.pivot = new Vector2(.5f, .5f); rect.anchoredPosition = position; rect.sizeDelta = size;
            rect.GetComponent<Image>().color = new Color(UIFactory.Panel.r, UIFactory.Panel.g, UIFactory.Panel.b, .94f);
            var text = UIFactory.Text(rect, label, 30, TextAlignmentOptions.Center, UIFactory.Cream, size.y); text.raycastTarget = false;
            return rect.GetComponent<TouchHoldButton>();
        }

        private Button CreateClickControl(string label, Vector2 position, Vector2 size, Action action)
        {
            var button = UIFactory.Button(mobileRoot.transform, label, action, UIFactory.Panel, size.y);
            var rect = button.GetComponent<RectTransform>(); rect.anchorMin = new Vector2(1, 0); rect.anchorMax = new Vector2(1, 0); rect.pivot = new Vector2(.5f, .5f); rect.anchoredPosition = position; rect.sizeDelta = size;
            return button;
        }

        private void OpenPage()
        {
            foreach (Transform child in modalContent) Destroy(child.gameObject);
            modalRoot.SetActive(true); ModalVisible = true; hudRoot.SetActive(false); mobileRoot.SetActive(false); nearText.gameObject.SetActive(false);
            Canvas.ForceUpdateCanvases();
        }

        public void ShowWorld()
        {
            var started = bootstrap != null && bootstrap.Session.HasStarted;
            ModalVisible = false; if (modalRoot != null) modalRoot.SetActive(false);
            if (hudRoot != null) hudRoot.SetActive(started);
            if (mobileRoot != null) mobileRoot.SetActive(started);
            if (nearText != null) nearText.gameObject.SetActive(started);
        }

        public void RefreshHud()
        {
            if (bootstrap == null || coinsText == null) return;
            var data = bootstrap.Session.Data;
            coinsText.text = $"🪙 {data.coins} moedas";
            scoreText.text = $"⭐ {data.score} pontos";
            prizeText.text = $"🏆 {GameCatalog.Money(data.prize)}";
        }

        private void Update()
        {
            if (bootstrap == null) return;
            if (!ModalVisible && bootstrap.CanControlWorld)
            {
                var near = bootstrap.Player.Nearby;
                nearText.text = near != null ? $"E · {near.displayName}{(near.type == InteractionType.Chest && bootstrap.Session.IsChestOpen(near.id) ? " (aberto)" : "")}" : "A / D ou ← / → andar · Espaço pular · E interagir";
            }
            else if (ModalVisible && bootstrap.Session.HasStarted && Input.GetKeyDown(KeyCode.Escape)) ShowWorld();
        }

        public void ShowMenu()
        {
            OpenPage();
            UIFactory.Text(modalContent, "✦ UMA AVENTURA PELO CONHECIMENTO ✦", 18, TextAlignmentOptions.Center, UIFactory.Gold);
            UIFactory.Text(modalContent, "DESAFIO DO MILHÃO", 50, TextAlignmentOptions.Center, UIFactory.Cream);
            UIFactory.Text(modalContent, "🧭   🏰   ✨", 34, TextAlignmentOptions.Center, UIFactory.Gold);
            UIFactory.Text(modalContent, "Explore um mundo pixel art, supere desafios e abra o grande baú de R$ 1.000.000.", 23);
            var choices = UIFactory.Card(modalContent, UIFactory.Panel);
            UIFactory.Button(choices, "▶  NOVO JOGO", ShowCreator, UIFactory.Blue);
            if (bootstrap.Session.HasStarted) UIFactory.Button(choices, "CONTINUAR", bootstrap.EnterWorld, UIFactory.Green);
            UIFactory.Button(choices, "⚙  CONFIGURAÇÕES", () => ShowSettings(ShowMenu), UIFactory.Panel);
            UIFactory.Button(choices, "CRÉDITOS", ShowCredits, UIFactory.Panel);
        }

        public void ShowCreator()
        {
            draft ??= bootstrap.Session.Avatar.Copy();
            ShowCreator(null);
        }

        private void ShowCreator(string error)
        {
            OpenPage();
            UIFactory.Text(modalContent, "✦ PASSO 01 · SUA JORNADA ✦", 18, TextAlignmentOptions.Center, UIFactory.Gold);
            UIFactory.Text(modalContent, "CRIE SEU AVENTUREIRO", 38);
            if (!string.IsNullOrEmpty(error)) UIFactory.Text(modalContent, error, 18, TextAlignmentOptions.Center, UIFactory.Red);
            var previewCard = UIFactory.Card(modalContent, UIFactory.Panel);
            UIFactory.Text(previewCard, string.IsNullOrWhiteSpace(draft.nickname) ? "Prévia em tempo real" : draft.nickname, 23, TextAlignmentOptions.Center, UIFactory.Gold);
            var previewObject = new GameObject("Prévia do avatar", typeof(RectTransform), typeof(Image), typeof(LayoutElement), typeof(AvatarPreview));
            previewObject.transform.SetParent(previewCard, false);
            previewObject.GetComponent<Image>().color = new Color(.08f, .16f, .27f, .7f);
            var previewLayout = previewObject.GetComponent<LayoutElement>(); previewLayout.preferredHeight = 230;
            previewObject.GetComponent<AvatarPreview>().Render(draft);
            UIFactory.Text(previewCard, $"Classe: {draft.className} · Pose: {draft.pose}", 18, TextAlignmentOptions.Center, UIFactory.Cream);
            UIFactory.Text(modalContent, "IDENTIDADE DO AVENTUREIRO", 24, TextAlignmentOptions.Center, UIFactory.Gold);
            UIFactory.Input(modalContent, draft.nickname, "Nickname (até 16 caracteres)", value => draft.nickname = value.Trim().Substring(0, Mathf.Min(value.Trim().Length, 16)));
            var classRow = UIFactory.Row(modalContent, 52);
            foreach (var name in GameCatalog.Classes)
            {
                var chosen = name == draft.className;
                UIFactory.Button(classRow, name, () => { draft.className = name; draft.ApplyClassLook(); ShowCreator(null); }, chosen ? UIFactory.Gold : UIFactory.Panel, 48);
            }
            UIFactory.Text(modalContent, "As classes alteram apenas a aparência, não as regras do jogo.", 16);
            UIFactory.Text(modalContent, "VISUAL", 24, TextAlignmentOptions.Center, UIFactory.Gold);
            AddSelector("Cabelo", GameCatalog.Hair, () => draft.hair, value => draft.hair = value);
            AddSelector("Cor do cabelo", GameCatalog.HairColor, () => draft.hairColor, value => draft.hairColor = value);
            AddSelector("Olhos", GameCatalog.Eyes, () => draft.eyes, value => draft.eyes = value);
            AddSelector("Expressão facial", GameCatalog.Expression, () => draft.expression, value => draft.expression = value);
            AddSelector("Barba e bigode", GameCatalog.Beard, () => draft.beard, value => draft.beard = value);
            AddSelector("Cor da pele", GameCatalog.Skin, () => draft.skin, value => draft.skin = value);
            AddSelector("Camiseta", GameCatalog.Shirt, () => draft.shirt, value => draft.shirt = value);
            AddSelector("Calças", GameCatalog.Pants, () => draft.pants, value => draft.pants = value);
            AddSelector("Botas", GameCatalog.Boots, () => draft.boots, value => draft.boots = value);
            AddSelector("Armadura", GameCatalog.Armor, () => draft.armor, value => draft.armor = value);
            AddSelector("Chapéu", GameCatalog.Hat, () => draft.hat, value => draft.hat = value);
            AddSelector("Óculos", GameCatalog.Glasses, () => draft.glasses, value => draft.glasses = value);
            AddSelector("Mochila", GameCatalog.Backpack, () => draft.backpack, value => draft.backpack = value);
            AddSelector("Capacete", GameCatalog.Helmet, () => draft.helmet, value => draft.helmet = value);
            AddSelector("Item especial", GameCatalog.Special, () => draft.special, value => draft.special = value);
            var poseRow = UIFactory.Row(modalContent, 48);
            foreach (var pose in new[] { "Parado", "Caminhando", "Pulando" }) UIFactory.Button(poseRow, pose, () => { draft.pose = pose; ShowCreator(null); }, pose == draft.pose ? UIFactory.Gold : UIFactory.Panel, 44);
            var actions = UIFactory.Row(modalContent, 58);
            UIFactory.Button(actions, "🎲 RANDOMIZAR", RandomizeDraft, UIFactory.Panel, 52);
            UIFactory.Button(actions, "↺ RESTAURAR", () => { var nickname = draft.nickname; draft.RestoreDefaults(); draft.nickname = nickname; ShowCreator(null); }, UIFactory.Panel, 52);
            UIFactory.Button(actions, "VOLTAR", () => { draft = null; ShowMenu(); }, UIFactory.Panel, 52);
            UIFactory.Button(actions, "✦ CONFIRMAR", ConfirmAvatar, UIFactory.Green, 52);
        }

        private void AddSelector(string label, string[] values, Func<int> read, Action<int> write)
        {
            var row = UIFactory.Row(modalContent, 48);
            var index = Mathf.Clamp(read(), 0, values.Length - 1);
            UIFactory.Button(row, "◀", () => { write((index - 1 + values.Length) % values.Length); ShowCreator(null); }, UIFactory.Panel, 44);
            UIFactory.Text(row, $"{label}: {values[index]}", 18, TextAlignmentOptions.Center, UIFactory.Cream, 44);
            UIFactory.Button(row, "▶", () => { write((index + 1) % values.Length); ShowCreator(null); }, UIFactory.Panel, 44);
        }

        private void RandomizeDraft()
        {
            draft.hair = UnityEngine.Random.Range(0, GameCatalog.Hair.Length); draft.hairColor = UnityEngine.Random.Range(0, GameCatalog.HairColor.Length);
            draft.eyes = UnityEngine.Random.Range(0, GameCatalog.Eyes.Length); draft.expression = UnityEngine.Random.Range(0, GameCatalog.Expression.Length); draft.beard = UnityEngine.Random.Range(0, GameCatalog.Beard.Length); draft.skin = UnityEngine.Random.Range(0, GameCatalog.Skin.Length);
            draft.shirt = UnityEngine.Random.Range(0, GameCatalog.Shirt.Length); draft.pants = UnityEngine.Random.Range(0, GameCatalog.Pants.Length); draft.boots = UnityEngine.Random.Range(0, GameCatalog.Boots.Length); draft.armor = UnityEngine.Random.Range(0, GameCatalog.Armor.Length);
            draft.hat = UnityEngine.Random.Range(0, GameCatalog.Hat.Length); draft.glasses = UnityEngine.Random.Range(0, GameCatalog.Glasses.Length); draft.backpack = UnityEngine.Random.Range(0, GameCatalog.Backpack.Length); draft.helmet = UnityEngine.Random.Range(0, GameCatalog.Helmet.Length); draft.special = UnityEngine.Random.Range(0, GameCatalog.Special.Length);
            draft.className = GameCatalog.Classes[UnityEngine.Random.Range(0, GameCatalog.Classes.Length)];
            ShowCreator(null);
        }

        private void ConfirmAvatar()
        {
            draft.nickname = draft.nickname.Trim();
            if (string.IsNullOrEmpty(draft.nickname)) { ShowCreator("Escolha um nickname para continuar."); return; }
            bootstrap.Session.SetAvatar(draft);
            bootstrap.Player.RefreshAppearance();
            ShowCreated();
        }

        private void ShowCreated()
        {
            OpenPage();
            UIFactory.Text(modalContent, "✦ UM NOVO HERÓI SURGIU ✦", 18, TextAlignmentOptions.Center, UIFactory.Gold);
            UIFactory.Text(modalContent, "AVENTUREIRO CRIADO!", 38);
            var card = UIFactory.Card(modalContent);
            UIFactory.Text(card, draft.nickname, 30, TextAlignmentOptions.Center, UIFactory.Gold);
            UIFactory.Text(card, $"Classe: {draft.className}", 20);
            UIFactory.Text(card, "Seu visual foi salvo localmente. A jornada está pronta para começar.", 18);
            UIFactory.Button(modalContent, "▶ COMEÇAR A AVENTURA", () => bootstrap.StartNewJourney(draft), UIFactory.Green);
            UIFactory.Button(modalContent, "VOLTAR AO VISUAL", () => ShowCreator(null), UIFactory.Panel);
        }

        public void ShowSettings(Action back = null)
        {
            OpenPage(); settingsBack = back ?? (bootstrap.Session.HasStarted ? (Action)ShowPause : ShowMenu);
            UIFactory.Text(modalContent, "AJUSTES DA AVENTURA", 18, TextAlignmentOptions.Center, UIFactory.Gold);
            UIFactory.Text(modalContent, "CONFIGURAÇÕES", 38);
            var card = UIFactory.Card(modalContent);
            var enabled = bootstrap.Session.Data.soundEnabled;
            UIFactory.Button(card, $"Efeitos sonoros: {(enabled ? "LIGADOS" : "DESLIGADOS")}", () => { bootstrap.Session.SetSoundEnabled(!enabled); ShowSettings(settingsBack); }, enabled ? UIFactory.Green : UIFactory.Red);
            UIFactory.Text(card, "Teclado: A/D ou ←/→ para andar, Espaço/W/↑ para pular, E para interagir e Esc para pausar.", 18);
            UIFactory.Text(card, "Os controles ◀ ▶ ▲ E aparecem no canto inferior da tela para toque.", 18);
            UIFactory.Button(modalContent, "VOLTAR", () => settingsBack?.Invoke(), UIFactory.Panel);
        }

        private void ShowCredits()
        {
            OpenPage();
            UIFactory.Text(modalContent, "NOS BASTIDORES", 18, TextAlignmentOptions.Center, UIFactory.Gold);
            UIFactory.Text(modalContent, "CRÉDITOS", 38);
            var card = UIFactory.Card(modalContent);
            UIFactory.Text(card, "DESAFIO DO MILHÃO — uma aventura de exploração e conhecimento em pixel art.", 22);
            UIFactory.Text(card, "Conversão Unity: Canvas, TextMeshPro, SpriteRenderer, componentes 2D e salvamento JSON local.", 18);
            UIFactory.Button(modalContent, "VOLTAR", ShowMenu, UIFactory.Panel);
        }

        public void ShowCategories()
        {
            OpenPage();
            UIFactory.Text(modalContent, "PORTAIS DO CONHECIMENTO", 18, TextAlignmentOptions.Center, UIFactory.Gold);
            UIFactory.Text(modalContent, "ESCOLHA UMA CATEGORIA", 38);
            UIFactory.Text(modalContent, "Explore o mundo para encontrar portais ou selecione uma trilha aqui.", 18);
            for (var i = 0; i < GameCatalog.Categories.Length; i++)
            {
                var current = i; var category = GameCatalog.Categories[current];
                UIFactory.Button(modalContent, $"{category.icon}  {category.name}  ·  {bootstrap.Session.GetProgress(current)}/5 fases concluídas", () => ShowStages(current), GameCatalog.ColorFromHex(category.color));
            }
            UIFactory.Button(modalContent, "VOLTAR AO MUNDO", ShowWorld, UIFactory.Panel);
        }

        public void ShowStages(int category)
        {
            categoryIndex = category; OpenPage();
            var data = GameCatalog.Categories[category];
            UIFactory.Text(modalContent, data.region, 18, TextAlignmentOptions.Center, UIFactory.Gold);
            UIFactory.Text(modalContent, $"{data.icon} {data.name}", 38);
            UIFactory.Text(modalContent, data.description + " Complete fases em ordem para avançar.", 18);
            for (var stage = 0; stage < GameCatalog.StagesPerCategory; stage++)
            {
                var current = stage; var unlocked = bootstrap.Session.IsStageUnlocked(category, stage); var completed = bootstrap.Session.IsStageCompleted(category, stage);
                var button = UIFactory.Button(modalContent, unlocked ? $"{(completed ? "⭐" : "✦")} Fase {stage + 1}: {GameCatalog.StageNames[stage]}{(completed ? " · concluída" : "")}" : $"🔒 Fase {stage + 1}: bloqueada", () => ShowQuestion(category, current), unlocked ? (completed ? UIFactory.Green : UIFactory.Blue) : UIFactory.Panel);
                button.interactable = unlocked;
            }
            var row = UIFactory.Row(modalContent, 56);
            UIFactory.Button(row, "CATEGORIAS", ShowCategories, UIFactory.Panel, 52);
            UIFactory.Button(row, "EXPLORAR", ShowWorld, UIFactory.Panel, 52);
        }

        private void ShowQuestion(int category, int stage)
        {
            categoryIndex = category; stageIndex = stage; selectedAnswer = -1; DrawQuestion(null);
        }

        private void DrawQuestion(string hint)
        {
            OpenPage();
            var category = GameCatalog.Categories[categoryIndex]; var question = category.questions[stageIndex];
            UIFactory.Text(modalContent, $"{category.icon} {category.name} · FASE {stageIndex + 1}/5", 18, TextAlignmentOptions.Center, UIFactory.Gold);
            UIFactory.Text(modalContent, question.prompt, 31);
            var percentage = Mathf.RoundToInt(bootstrap.Session.Data.correctCount / (float)GameCatalog.Prizes.Length * 100f);
            UIFactory.Text(modalContent, $"Progresso rumo ao baú dourado: {percentage}%", 17, TextAlignmentOptions.Center, UIFactory.Cream);
            UIFactory.Text(modalContent, hint ?? "Escolha uma alternativa e confirme sua resposta.", 17, TextAlignmentOptions.Center, string.IsNullOrEmpty(hint) ? UIFactory.Cream : UIFactory.Red);
            for (var answer = 0; answer < question.answers.Length; answer++)
            {
                var current = answer;
                UIFactory.Button(modalContent, $"{(char)('A' + answer)} · {question.answers[answer]}", () => { selectedAnswer = current; DrawQuestion(null); }, selectedAnswer == answer ? UIFactory.Gold : UIFactory.Blue);
            }
            var row = UIFactory.Row(modalContent, 56);
            UIFactory.Button(row, "CONFIRMAR", ConfirmAnswer, UIFactory.Green, 52);
            UIFactory.Button(row, "SAIR DA FASE", () => ShowStages(categoryIndex), UIFactory.Panel, 52);
            AddPrizeLadder();
        }

        private void ConfirmAnswer()
        {
            if (selectedAnswer < 0) { DrawQuestion("Escolha uma alternativa antes de confirmar."); return; }
            var question = GameCatalog.Categories[categoryIndex].questions[stageIndex];
            if (selectedAnswer == question.correctIndex)
            {
                var newCompletion = bootstrap.Session.CompleteCorrectAnswer(categoryIndex, stageIndex);
                bootstrap.PlayTone(850);
                ShowResult(true, newCompletion ? $"Você dominou {GameCatalog.StageNames[stageIndex].ToLower()} em {GameCatalog.Categories[categoryIndex].name}!" : "Esta fase já estava concluída. Seu progresso continua salvo.");
            }
            else
            {
                bootstrap.PlayTone(190);
                ShowResult(false, $"A resposta correta era: {question.answers[question.correctIndex]}.");
            }
        }

        private void ShowResult(bool correct, string message)
        {
            OpenPage();
            UIFactory.Text(modalContent, correct ? "✦ DESAFIO SUPERADO ✦" : "✦ TENTE OUTRA VEZ ✦", 18, TextAlignmentOptions.Center, correct ? UIFactory.Gold : UIFactory.Red);
            UIFactory.Text(modalContent, correct ? "RESPOSTA CORRETA!" : "RESPOSTA INCORRETA", 38, TextAlignmentOptions.Center, correct ? UIFactory.Cream : UIFactory.Red);
            UIFactory.Text(modalContent, correct ? "🏅" : "🛡", 42, TextAlignmentOptions.Center, correct ? UIFactory.Gold : UIFactory.Cream);
            UIFactory.Text(modalContent, message, 21);
            if (correct) UIFactory.Text(modalContent, $"+{20 * (stageIndex + 1)} moedas · Prêmio atual: {GameCatalog.Money(bootstrap.Session.Data.prize)}", 18, TextAlignmentOptions.Center, UIFactory.Gold);
            var row = UIFactory.Row(modalContent, 58);
            if (correct && stageIndex < GameCatalog.StagesPerCategory - 1) UIFactory.Button(row, "PRÓXIMA FASE", () => ShowQuestion(categoryIndex, stageIndex + 1), UIFactory.Green, 52);
            else if (!correct) UIFactory.Button(row, "TENTAR DE NOVO", () => ShowQuestion(categoryIndex, stageIndex), UIFactory.Blue, 52);
            UIFactory.Button(row, "VER FASES", () => ShowStages(categoryIndex), UIFactory.Panel, 52);
            UIFactory.Button(row, "VOLTAR AO MUNDO", ShowWorld, UIFactory.Panel, 52);
        }

        public void ShowInventory()
        {
            if (!bootstrap.Session.HasStarted) return;
            OpenPage();
            UIFactory.Text(modalContent, "TESOUROS DA JORNADA", 18, TextAlignmentOptions.Center, UIFactory.Gold);
            UIFactory.Text(modalContent, "🎒 INVENTÁRIO", 38);
            var card = UIFactory.Card(modalContent);
            var data = bootstrap.Session.Data;
            UIFactory.Text(card, $"🪙 {data.coins} moedas · Baús e desafios", 22);
            UIFactory.Text(card, $"⭐ {data.score} pontos · Conhecimento conquistado", 22);
            UIFactory.Text(card, $"🏅 {data.correctCount} medalhas · Fases concluídas", 22);
            UIFactory.Text(card, $"🏆 {GameCatalog.Money(data.prize)} · Marco da escada", 22, TextAlignmentOptions.Center, UIFactory.Gold);
            UIFactory.Text(modalContent, "ESCADA DE PREMIAÇÃO", 24, TextAlignmentOptions.Center, UIFactory.Gold);
            AddPrizeLadder();
            UIFactory.Button(modalContent, "VOLTAR", ShowWorld, UIFactory.Panel);
        }

        private void AddPrizeLadder()
        {
            var ladder = UIFactory.Card(modalContent, new Color(.06f, .13f, .23f, .92f));
            for (var i = GameCatalog.Prizes.Length - 1; i >= 0; i--)
            {
                var state = i < bootstrap.Session.Data.correctCount ? "✓" : i == bootstrap.Session.Data.correctCount ? "→" : "·";
                UIFactory.Text(ladder, $"{state}  {GameCatalog.Money(GameCatalog.Prizes[i])}", 17, TextAlignmentOptions.Center, i < bootstrap.Session.Data.correctCount ? UIFactory.Green : i == bootstrap.Session.Data.correctCount ? UIFactory.Gold : UIFactory.Cream, 25);
            }
        }

        public void ShowMap()
        {
            if (!bootstrap.Session.HasStarted) return;
            OpenPage();
            UIFactory.Text(modalContent, "SEU MUNDO", 18, TextAlignmentOptions.Center, UIFactory.Gold);
            UIFactory.Text(modalContent, "🗺 MAPA DA AVENTURA", 38);
            UIFactory.Text(modalContent, $"✦ {bootstrap.Session.Avatar.nickname} · {bootstrap.Session.Avatar.className}", 18, TextAlignmentOptions.Center, UIFactory.Cream);
            UIFactory.Text(modalContent, "Selecione uma região para viajar até sua entrada.", 18);
            for (var index = 0; index < GameCatalog.Regions.Length; index++)
            {
                var current = index; var region = GameCatalog.Regions[index];
                UIFactory.Button(modalContent, $"{new[] { "🏘", "🌳", "➗", "🏛", "⚗", "📚" }[index]}  {region.name}", () => { bootstrap.Player.TeleportToSource(region.start + 70); ShowWorld(); bootstrap.PlayTone(720); }, GameCatalog.ColorFromHex(region.ground));
            }
            var row = UIFactory.Row(modalContent, 56); UIFactory.Button(row, "CATEGORIAS", ShowCategories, UIFactory.Panel, 52); UIFactory.Button(row, "VOLTAR", ShowWorld, UIFactory.Panel, 52);
        }

        public void ShowPause()
        {
            if (!bootstrap.Session.HasStarted) return;
            OpenPage();
            UIFactory.Text(modalContent, "JORNADA INTERROMPIDA", 18, TextAlignmentOptions.Center, UIFactory.Gold);
            UIFactory.Text(modalContent, "Ⅱ PAUSA", 38);
            UIFactory.Text(modalContent, "O mundo espera por você.", 20);
            UIFactory.Button(modalContent, "CONTINUAR", ShowWorld, UIFactory.Green);
            UIFactory.Button(modalContent, "MAPA", ShowMap, UIFactory.Panel);
            UIFactory.Button(modalContent, "INVENTÁRIO", ShowInventory, UIFactory.Panel);
            UIFactory.Button(modalContent, "CONFIGURAÇÕES", () => ShowSettings(ShowPause), UIFactory.Panel);
            UIFactory.Button(modalContent, "MENU INICIAL", () => { bootstrap.Session.Save(); ShowMenu(); }, UIFactory.Panel);
        }

        public void ShowDialog(string title, string message)
        {
            OpenPage();
            UIFactory.Text(modalContent, "ENCONTRO NA ESTRADA", 18, TextAlignmentOptions.Center, UIFactory.Gold);
            UIFactory.Text(modalContent, title, 38);
            var card = UIFactory.Card(modalContent); UIFactory.Text(card, message, 22);
            var row = UIFactory.Row(modalContent, 56); UIFactory.Button(row, "CONTINUAR EXPLORANDO", ShowWorld, UIFactory.Green, 52); UIFactory.Button(row, "VER CATEGORIAS", ShowCategories, UIFactory.Panel, 52);
        }

        public void ShowChestReward(string chestName, int reward)
        {
            OpenPage();
            UIFactory.Text(modalContent, "BAÚ ENCONTRADO!", 38, TextAlignmentOptions.Center, UIFactory.Gold);
            UIFactory.Text(modalContent, "🎁", 46, TextAlignmentOptions.Center, UIFactory.Gold);
            UIFactory.Text(modalContent, $"Você encontrou {reward} moedas em {chestName.ToLower()}.", 23);
            UIFactory.Button(modalContent, "CONTINUAR", ShowWorld, UIFactory.Green);
        }

        public void ShowVictory()
        {
            OpenPage();
            UIFactory.Text(modalContent, "✦ A LENDA DO CONHECIMENTO ✦", 18, TextAlignmentOptions.Center, UIFactory.Gold);
            UIFactory.Text(modalContent, "VITÓRIA!", 46, TextAlignmentOptions.Center, UIFactory.Gold);
            UIFactory.Text(modalContent, "🏆", 56, TextAlignmentOptions.Center, UIFactory.Gold);
            UIFactory.Text(modalContent, "Você abriu o Grande Baú Dourado e conquistou o prêmio máximo!", 24);
            UIFactory.Text(modalContent, GameCatalog.Money(1000000), 38, TextAlignmentOptions.Center, UIFactory.Gold);
            var row = UIFactory.Row(modalContent, 56); UIFactory.Button(row, "CONTINUAR EXPLORANDO", ShowWorld, UIFactory.Green, 52); UIFactory.Button(row, "VER INVENTÁRIO", ShowInventory, UIFactory.Panel, 52);
        }
    }
}
