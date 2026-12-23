# DOBROU! A Fuga do Laboratório

Jogo de plataforma 2D desenvolvido em **Unity** e programado em **C#** para a
disciplina de Game Development da UniFECAF.

Um acidente com o Cristal de Escala faz o Nico dobrar de tamanho. Para escapar,
o jogador precisa alternar entre os dois tamanhos: grande, ele quebra blocos
rachados; pequeno, passa por frestas e escala escadas.

## Prints do jogo

| Menu principal | Fase 1 — O Laboratório |
|---|---|
| ![Menu principal](Screenshots/menu.png) | ![Fase 1](Screenshots/fase1.png) |

| Fase 2 — Telhados da Cidade | Fase 3 — O Núcleo do Cristal |
|---|---|
| ![Fase 2](Screenshots/fase2.png) | ![Fase 3](Screenshots/fase3.png) |

![Tela de vitória](Screenshots/vitoria.png)

## Como jogar

| Tecla | Ação |
|---|---|
| A/D ou ←/→ | Andar |
| Shift | Correr |
| Espaço | Pular |
| W/S ou ↑/↓ | Escalar/descer escadas |
| R | Reiniciar a fase |
| Enter/Espaço no menu/vitória | Jogar / jogar novamente |
| M na tela de vitória | Menu principal |
| Esc no menu/vitória | Sair |

As telas de menu e de vitória também mostram a legenda das teclas de cada botão.

## Conteúdo do jogo

- Menu principal, 3 fases jogáveis e tela de vitória.
- Personagem com animações de idle, corrida, pulo e escalada.
- Mecânica central de dobrar/encolher usando cristais.
- Blocos rachados, frestas, escadas, espinhos, molas e checkpoints.
- Inimigos terrestres (slimes) e voadores (drones) com patrulha, derrotáveis
  pulando na cabeça.
- Plataformas móveis horizontais e verticais.
- Moedas, coração de vida extra, pontuação e HUD com vidas, moedas, pontos e
  tamanho atual.
- Mensagens de tutorial nas placas da Fase 1.
- Trilha sonora e efeitos sonoros originais sintetizados.
- Feedback visual com partículas, textos flutuantes e tremor de câmera.
- Sprites originais em pixel art criados para o projeto.

## Fases

1. **O Laboratório** — tutorial das mecânicas principais: andar, correr, pular,
   escalar, crescer, quebrar, encolher e passar pela fresta.
2. **Telhados da Cidade** — saltos entre prédios, drone, plataforma móvel,
   túnel e escada para o telhado.
3. **O Núcleo do Cristal** — combinação de todos os desafios: cristal,
   plataformas móveis horizontal e vertical, espinhos, túnel e escada final.

## Tecnologias

- Unity 6.3 LTS
- C#
- Universal Render Pipeline 2D
- Input System
- Rigidbody2D, Colliders2D e Animator
- Prefabs, animações, cenas e Build Settings gerados por script de editor
  (`Assets/Dobrou/Editor/`)

## Como executar o projeto

1. Clone ou baixe este repositório.
2. No Unity Hub, clique em **Add** e selecione a pasta do projeto.
3. Abra o projeto com a **Unity 6.3 LTS** e espere importar.
4. Abra a cena `Assets/Dobrou/Scenes/Menu.unity` e aperte **Play**.

Para regenerar cenas, prefabs e animações a partir dos scripts, use o menu
**DOBROU > Construir jogo completo** dentro da Unity.

Para exportar para Windows: **File > Build Profiles**, plataforma **Windows**,
cenas `Menu`, `Level1`, `Level2`, `Level3` e `Victory` nessa ordem, e clique em
**Build**.


## Estrutura principal

```text
Assets/Dobrou/
├── Editor/       # construtor das cenas, prefabs e animações
├── Resources/    # trilha e efeitos sonoros
├── Scenes/       # Menu, Level1, Level2, Level3 e Victory
├── Scripts/      # gameplay em C#
└── Sprites/      # pixel art e fundos
Screenshots/      # prints do jogo
```

## Autor

Matheus — projeto acadêmico de Game Development (UniFECAF).
