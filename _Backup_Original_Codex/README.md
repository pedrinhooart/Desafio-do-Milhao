# Desafio do Milhão — Unity 6.3 LTS

Projeto 2D nativo para Unity 6.3 LTS, convertido do jogo HTML fornecido. A implementação usa Canvas, TextMeshPro, SpriteRenderer, componentes 2D, AudioSource e salvamento local JSON — não há WebView nem dependência de internet.

## Abrir e executar

1. No Unity Hub, adicione esta pasta como projeto e abra-a com **Unity 6.3 LTS (6000.6.3)**.
2. Abra `Assets/Scenes/Main.unity` se ela não estiver ativa.
3. Pressione Play.

O arquivo de salvamento é criado em `Application.persistentDataPath` com o nome `desafio_do_milhao_save.json`. Arquivos inválidos são preservados com o sufixo `.corrupt-AAAAMMDDHHMMSS` e uma nova jornada pode ser iniciada.

## Controles

- A/D ou setas: movimento
- Espaço, W ou seta para cima: pulo
- E: interação
- Esc: pausa/retorno ao mundo
- Botões inferiores: controles para toque

## Conteúdo preservado

- 35 perguntas originais, distribuídas pelas 7 categorias e 5 fases de cada uma.
- Seis regiões, portais, NPCs, placas, seis baús comuns e Grande Baú Dourado.
- Criador de personagem completo, classes visuais, prévia ao vivo, randomização e restauração.
- Mapa, inventário, escada de prêmios, progressão bloqueada, menu, pausa, configuração de efeitos e créditos.
- Regra original do Grande Baú: 11 respostas corretas.

## Estrutura principal

`Assets/Scripts/Core`, `Player`, `World`, `Questions` (dados em `Core/GameData.cs`), `UI`, `Character`, `SaveSystem` e `Audio` contêm os módulos executáveis. `Assets/Editor/ProjectGenerator.cs` recria a cena principal pelo menu **Desafio do Milhão > Gerar cena principal**, se necessário.
