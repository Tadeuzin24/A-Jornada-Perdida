# A Jornada Perdida

Jogo de plataforma 2D desenvolvido na Unity como projeto acadêmico da disciplina de Game Development da UniFECAF.

## Sobre o jogo

A Jornada Perdida é um jogo de plataforma 2D no qual o jogador precisa atravessar três fases, superar obstáculos, evitar inimigos e coletar moedas até alcançar o final da jornada.

O jogo apresenta dificuldade progressiva, mecânicas de movimentação, escalada, coleta de itens e sistema de vidas.

## Fases

- **Level 1 – Fase inicial:** apresenta as mecânicas básicas de movimentação, corrida, salto, escalada e coleta de moedas.
- **Level 2 – Fase intermediária:** adiciona novos obstáculos e coletáveis, aumentando a dificuldade do percurso.
- **Level 3 – Fase final:** apresenta uma quantidade maior de obstáculos e desafios, exigindo que o jogador utilize as habilidades desenvolvidas nas fases anteriores.

Ao concluir a terceira fase e alcançar a porta de saída, o jogador é direcionado para a tela de vitória.

## Mecânicas implementadas

- Movimentação horizontal.
- Corrida.
- Salto.
- Escalada.
- Animações de personagem parado, correndo e pulando.
- Animação do inimigo.
- Inimigos com movimentação horizontal.
- Obstáculos com colisão.
- Coleta de moedas e sistema de pontuação.
- Sistema de três vidas.
- Respawn na posição inicial da fase.
- HUD com pontuação e quantidade de vidas.
- Efeitos sonoros para salto, coleta e dano.
- Música de fundo.
- Transição entre fases.
- Tela de vitória.
- Tela de Game Over e opção de reiniciar.

## Controles

| Tecla | Ação |
|---|---|
| A / Seta esquerda | Movimentar para a esquerda |
| D / Seta direita | Movimentar para a direita |
| Shift | Correr |
| Espaço | Pular |
| W / S | Subir e descer escadas |

## Tecnologias utilizadas

- Unity Engine – Desenvolvimento do jogo.
- C# – Programação das mecânicas.
- TextMeshPro – Interface e textos.
- Animator – Animações dos personagens.
- Rigidbody2D e Collider2D – Física e colisões.

## Estrutura do projeto

- `Assets/_Project/Scenes`: cenas do jogo.
- `Assets/_Project/Scripts`: scripts em C#.
- `Assets/_Project/Sprites`: imagens e sprites.
- `Assets/_Project/Animations`: animações.
- `Assets/_Project/Audio`: músicas e efeitos sonoros.
- `Assets/_Project/Prefabs`: objetos reutilizáveis.
- `Assets/_Project/UI`: elementos da interface.
- `Assets/_Project/Tilemaps`: recursos de construção dos cenários.
- `Screenshots`: capturas de tela do jogo.

## Como executar

1. Baixe ou clone este repositório.
2. Abra o Unity Hub.
3. Selecione a opção de adicionar projeto existente.
4. Escolha a pasta `A-Jornada-Perdida`.
5. Abra o projeto na Unity.
6. Abra a cena `Level1`, localizada em `Assets/_Project/Scenes`.
7. Clique em Play para iniciar o jogo.

O executável para Windows também é disponibilizado como parte da entrega do projeto.

## Screenshots

### Level 1
![Level 1](Screenshots/Level1.png)

### Level 2
![Level 2](Screenshots/Level2.png)

### Level 3
![Level 3](Screenshots/Level3.png)

### Tela de vitória
![Victory](Screenshots/Victory.png)

### Game Over
![Game Over](Screenshots/GameOver.png)

## Créditos

Projeto desenvolvido para fins acadêmicos na disciplina de Game Development da UniFECAF.

Os créditos dos assets, músicas e efeitos sonoros utilizados devem ser consultados nas respectivas fontes de origem.
