# Registro de desenvolvimento

## Estado recebido (gerado pelo Codex)

- Não há repositório Git. O estado original completo está em `_Backup_Original_Codex/` (fora de `Assets`, ignorado pelo Unity).
- O Unity **nunca abriu o projeto**: `unity-generate.log` e `unity-compile-no-graphics.log` terminam com `No valid Unity Editor license found` (código 198). A cena `Main.unity` foi escrita à mão.
- A "validação" anterior compilou os scripts contra stubs falsos de UGUI/TMP (`Temp/UiCompileStubs.cs`), o que escondeu erros reais.

## Diagnóstico (compilação real contra Unity 6000.6.3f1 + ugui 2.6.0)

| # | Problema | Gravidade |
|---|---|---|
| 1 | `AvatarRenderer.cs`: `out image.color` (propriedade como `out`, CS0206) | Não compilava |
| 2 | `UIFactory.cs`: `enableWordWrapping` é obsoleto como erro no TMP do ugui 2.6 (CS0619) | Não compilava |
| 3 | TMP Essential Resources ausentes: o TMP lança `NullReferenceException` em todo texto | Jogo não iniciava |
| 4 | 28 caracteres sem glifo na LiberationSans (emojis, ◀ ▶ ✦ ✓) | Controles e títulos como quadrados |
| 5 | Esc tratado em dois scripts: a pausa podia abrir e fechar no mesmo quadro; no menu, o Esc entrava no mundo sem "Continuar" | Bug |
| 6 | HUD não atualizava ao continuar uma jornada | Bug |
| 7 | Repetir uma fase mostrava "+X moedas" que não eram creditadas | Bug |
| 8 | Jogador nascia dentro do chão; NPCs afundados; baús e placas flutuando; plataformas inalcançáveis (pulo de 1,54 u para 1,72 u) e cabeça raspando nelas | Bug |
| 9 | Textos do mundo com 0,2 u (ilegíveis); texto dos prédios distorcido pela escala do pai | Bug |
| 10 | "Novo jogo" apagava o progresso sem confirmar e gravava o novo visual no save antigo antes de começar | Perda de dados |
| 11 | Rolagem dos painéis não voltava ao topo; Espaço/Enter reacionavam o último botão clicado | Bug |
| 12 | Sem animações; "Pose" sem efeito; prévia diferente do avatar do mundo; olhos "Sonolentos" iguais aos "Clássicos" | Parcial |
| 13 | Save sem migração de versão nem reconciliação; `AudioClip` novo a cada som (vazamento); dinheiro dependente da cultura pt-BR | Parcial |

## Alterações realizadas

### Bloqueadores
- `Assets/Scripts/Character/AvatarRenderer.cs`: corrigido o CS0206.
- `Assets/Scripts/UI/UIFactory.cs`: `textWrappingMode`; campo de texto com viewport e componente configurado antes do `OnEnable`; fonte obtida sem exceção; foco limpo após cada clique.
- **Novo** `Assets/Editor/TmpEssentialsInstaller.cs`: importa os TMP Essential Resources oficiais ao abrir o projeto, oferece um item de menu e bloqueia o Play Mode enquanto eles faltarem.
- **Novo** `Assets/Scripts/UI/UIGlyphs.cs`: todos os símbolos da interface num único lugar, só com glifos que existem na fonte. Os ícones das categorias (`GameData.cs`) foram trocados por símbolos equivalentes.

### Regras e salvamento
- **Novo** `Assets/Scripts/Core/GameProgression.cs`: regras puras de fases, pontos, moedas, prêmios, baús e Grande Baú. Também passa a rejeitar a conclusão de fases bloqueadas.
- `GameSession.cs`: delega para `GameProgression`, mantendo a mesma API pública. O salvamento periódico da posição só grava quando o jogador se deslocou.
- `GameData.cs`:
  - `SavedGame.CurrentVersion` e um ponto de migração.
  - `EnsureIntegrity` reconcilia acertos, desbloqueios e prêmio a partir das fases concluídas.
  - Dinheiro formatado sem depender de cultura.
  - **O formato JSON não mudou** (nenhum campo foi renomeado ou removido; os ids dos baús são os mesmos).
- `SaveService.cs`: troca atômica com `File.Replace`, com fallback.

### Mundo, personagem e interface
- `WorldBuilder.cs`:
  - Linha de chão única (`GroundTop`); cada objeto interativo apoia no chão.
  - Colisor do jogador alinhado às botas.
  - Plataformas mais altas, de mão única (`PlatformEffector2D`) e alcançáveis.
  - Textos do mundo legíveis e fora de pais com escala não uniforme.
  - Interação por distância horizontal, com limite de altura.
- `PlayerController.cs`:
  - Pulo de cerca de 2,8 u.
  - Sonda de chão sob a sola, que ignora a subida através de plataformas.
  - Teleporte no chão.
  - Esc removido daqui.
- **Novo** `Assets/Scripts/Character/AvatarAnimator.cs`: animação em quadros discretos (parado, caminhando, no ar) para o jogador; respiração para os NPCs.
- `AvatarRenderer.cs`:
  - Peças agrupadas (tronco, pernas, braços) para a animação.
  - Paleta compartilhada.
  - Prévia com braços, cachos, boca e a pose escolhida.
  - Olhos "Sonolentos" com visual próprio.
- `FollowCamera.cs`: corte direto em viagens pelo mapa.
- `GameAudio.cs`: um clip por frequência, reutilizado e liberado no `OnDestroy`.
- `GameBootstrap.cs`: usa a regra do Grande Baú; "Continuar" executa `ContinueJourney` (atualiza o HUD); acusa no console a falta do TMP.
- `GameUI.cs`:
  - Todas as telas originais preservadas.
  - Esc tratado num único ponto.
  - Confirmação antes de substituir uma jornada salva.
  - Recompensa exibida só quando concedida.
  - Aviso quando o Grande Baú pode ser aberto.
  - Inventário com baús abertos.
  - Mapa mostrando a região atual.
  - Rolagem reiniciada a cada página.

### Ferramentas e testes
- `Assets/Editor/ProjectValidator.cs`: menu **Validar projeto**, com regras, ida e volta pelo `JsonUtility`, Build Settings, recursos do TMP e glifos.
- **Novo** `Assets/Editor/GameRulesChecks.cs`: verificações das regras sem API nativa (rodam também fora do Unity).
- **Novo** `Tools/verificar-projeto.sh`: compilação real e testes de regras sem licença do Unity.

## O que foi efetivamente testado

- **Compilação real**, sem stubs, de UGUI, TMP, `Assembly-CSharp` e `Assembly-CSharp-Editor` contra o Unity 6000.6.3f1: 0 erros, 0 avisos (incluindo os de API obsoleta). O código original reprovava nesse mesmo processo.
- **Regras de jogo** executadas no .NET 8: desbloqueio em ordem, recompensas, bloqueio de duplicatas, baús, Grande Baú com 10 e com 11 acertos, conclusão total (35 acertos e 10.500 pontos), migração e reconciliação do save. Um teste de mutação (removendo a trava de recompensa duplicada) gerou 6 falhas, o que confirma que os testes detectam regressões.
- **Cobertura de glifos**: todo texto exibido usa caracteres presentes na LiberationSans.

## Correções após a primeira abertura no Unity (2026-11-30)

- O Unity reportou `CS0103: JsonUtility` em `GameData.cs`. O `Packages/manifest.json` original não declarava o módulo interno `com.unity.modules.jsonserialize`, de que o `JsonUtility` (salvamento) depende. Ele foi adicionado ao manifesto.
- `Tools/verificar-projeto.sh` passou a referenciar somente os módulos internos ativos no projeto (manifest + packages-lock), como o Unity faz; antes, ele via todos os módulos e não detectou o problema. A simulação com o manifesto antigo reproduz o mesmo erro do Unity.

## O que NÃO foi testado (requer o Unity aberto)

- Play Mode, renderização, física em execução, layout da UI e áudio. Não havia licença do Unity disponível nesta máquina. Os valores de física (alturas, pulo, plataformas) foram calculados analiticamente.
- A importação automática do TMP: a cópia direta de `Assets/TextMesh Pro` foi bloqueada pela permissão da sessão, então ela depende do instalador rodar no Editor.

## Roteiro de teste manual recomendado (no Play Mode)

1. Novo jogo → criar o personagem (testar cada seletor, a pose, randomizar e restaurar) → confirmar → começar.
2. Andar e pular; subir numa plataforma (por exemplo, x≈460–560 na Vila); passar por baixo dela.
3. Interagir com a Professora Lia, a placa, o portal de Tecnologia e o baú da vila; reabrir o baú (não deve pagar de novo).
4. Responder errado e certo; repetir uma fase concluída (sem "+moedas").
5. Esc no mundo (pausa) e Esc na pausa (volta); Esc no menu inicial (não faz nada).
6. Mapa → viajar para cada região. Inventário.
7. Fechar o Play Mode e entrar de novo → Continuar: posição, moedas, pontos, prêmio, fases e baús preservados.
8. Novo jogo com save existente → confirmar a substituição; voltar sem começar → o save antigo deve continuar intacto.
9. Completar 11 fases → abrir o Grande Baú → vitória com R$ 1.000.000.
10. Rodar **Desafio do Milhão > Validar projeto**.

## Pendências e decisões em aberto

- **Obstáculos/perigos**: não existem no conteúdo original documentado; não foram inventados. Defina o comportamento (dano? volta ao início da região?) antes de implementar.
- **Música de fundo e controle de volume**: o original só tem efeitos sonoros com liga/desliga.
- **Arte**: o visual é formado por blocos de cor (SpriteRenderer de 1 px). As pastas `Assets/Sprites` estão vazias, prontas para receber sprites de pixel art.
- **Ícones**: os emojis do HTML original foram substituídos por símbolos da fonte. Para usar ícones coloridos, crie um TMP Sprite Asset e altere apenas `UIGlyphs.cs` e os ícones em `GameData.cs`.
- **Player Settings**: o *Company Name* e o *Product Name* são os padrões do Unity. Defina-os antes de distribuir (ver aviso no README).
