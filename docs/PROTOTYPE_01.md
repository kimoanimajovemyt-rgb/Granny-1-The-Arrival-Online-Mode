# Protótipo 0.1 — Casa de teste e controles mobile

## Objetivo
Criar uma cena de teste original, simples e leve para validar movimentação, câmera por toque e interface Android antes de adicionar inimigos e multiplayer.

## Como testar quando houver um projeto Unity
1. Copie toda a pasta `Assets` deste repositório para um projeto Unity 3D.
2. Abra uma cena vazia.
3. Crie um GameObject vazio chamado `PrototypeBootstrap`.
4. Adicione o componente `PrototypeSceneBuilder`.
5. Pressione Play. O script cria uma sala cinza de teste, jogador, câmera e HUD.
6. Em Build Profiles, selecione Android e teste em aparelho real.

## Componentes gerados
- Sala de teste com chão, paredes e objetos simples.
- Jogador com CharacterController.
- Câmera em primeira pessoa.
- Joystick virtual.
- Área de arrasto para olhar ao redor.
- Botão de corrida.

## Limitações conhecidas
- É um greybox procedural, não o mapa final do jogo.
- Ainda não há inimigos, interação com portas, inventário, puzzles ou multiplayer.
- O HUD usa o sistema UI legado do Unity (UnityEngine.UI e StandaloneInputModule). Em projetos configurados somente com o novo Input System, habilite também o pacote/suporte ao Input Manager legado ou adapte o EventSystem.
- Os scripts precisam ser compilados e testados na versão Unity escolhida. Não existe APK gerado nesta etapa.
