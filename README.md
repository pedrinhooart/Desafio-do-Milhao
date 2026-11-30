# Desafio do Milhão — Unity 6 (6000.6.3f1)

Jogo 2D nativo em Unity, convertido do jogo HTML original. A implementação usa Canvas, TextMeshPro, SpriteRenderer, física 2D, AudioSource e salvamento local JSON — não há WebView nem dependência de internet.

## Abrir e executar

1. Ative uma licença do Unity no **Unity Hub** (os logs da geração original falharam por falta de licença).
2. No Unity Hub, adicione esta pasta como projeto e abra-a com o **Unity 6000.6.3f1**.
3. Na primeira abertura, o script `Assets/Editor/TmpEssentialsInstaller.cs` importa automaticamente os **TMP Essential Resources** para `Assets/TextMesh Pro`. Se isso não acontecer, use o menu **Desafio do Milhão > Importar recursos do TextMeshPro**. Sem esses recursos o Play Mode é bloqueado, com uma mensagem explicando o motivo.
4. Confira **Edit > Project Settings > Player > Active Input Handling** = *Input Manager (Old)* ou *Both*. O jogo usa a API `Input` clássica.
5. Abra `Assets/Scenes/Main.unity`, se ela não estiver ativa, e pressione Play.
6. Opcional: rode **Desafio do Milhão > Validar projeto** para verificar o catálogo, as regras, a persistência, a cena e os glifos da fonte.

O arquivo de salvamento fica em `Application.persistentDataPath` com o nome `desafio_do_milhao_save.json`. Arquivos inválidos são preservados com o sufixo `.corrupt-AAAAMMDDHHMMSS`, e uma nova jornada pode ser iniciada.

> O `persistentDataPath` depende de *Company Name* e *Product Name* (Player Settings). Se você alterá-los depois que houver jogadores, os saves existentes deixam de ser encontrados.

## Controles

- A/D ou setas: movimento
- Espaço, W ou seta para cima: pulo (plataformas de mão única: atravessa por baixo, pisa por cima)
- E: interação
- Esc: pausa / voltar ao mundo
- Botões inferiores: controles para toque

## Conteúdo

- 35 perguntas originais, distribuídas pelas 7 categorias e 5 fases de cada uma.
- Seis regiões, sete portais, NPCs, placas, seis baús comuns e o Grande Baú Dourado (abre com 11 respostas corretas).
- Criador de personagem completo: nickname, 4 classes visuais, 15 atributos, pose, prévia ao vivo, randomização e restauração.
- Animação procedural do avatar (parado, caminhando, no ar).
- Mapa com viagem entre regiões, inventário, escada de prêmios, progressão bloqueada, menu, pausa, configuração de efeitos sonoros e créditos.

## Estrutura

| Pasta | Responsabilidade |
|---|---|
| `Assets/Scripts/Core` | `GameBootstrap` (raiz de composição), `GameSession` (estado + eventos + salvar), `GameProgression` (regras puras), `GameData` (catálogo, perguntas e formato do save) |
| `Assets/Scripts/Player` | Movimento, pulo, detecção de chão e câmera |
| `Assets/Scripts/World` | Construção das seis regiões e objetos interativos |
| `Assets/Scripts/Character` | Avatar (mundo e prévia) e animação |
| `Assets/Scripts/UI` | Telas, fábrica de componentes UGUI/TMP e símbolos da fonte (`UIGlyphs`) |
| `Assets/Scripts/SaveSystem` | Persistência JSON local com troca atômica de arquivo |
| `Assets/Scripts/Audio` | Efeitos sonoros procedurais |
| `Assets/Editor` | Gerador de cena, validador, verificações de regras e instalador do TMP |

A cena `Main.unity` contém só o `GameBootstrap`; o resto é montado em tempo de execução. O menu **Desafio do Milhão > Gerar cena principal** recria a cena, se necessário.

## Verificação sem abrir o Unity

`bash Tools/verificar-projeto.sh` (no Git Bash) compila o UGUI/TMP e os scripts do jogo contra as DLLs do Unity 6000.6.3f1 instalado e executa as verificações de regras no .NET 8 que acompanha o Unity. Isso não substitui um teste no Play Mode.

Histórico de desenvolvimento, decisões e pendências: [docs/DESENVOLVIMENTO.md](docs/DESENVOLVIMENTO.md).
