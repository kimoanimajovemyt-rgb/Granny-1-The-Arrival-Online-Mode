# Protótipo 0.2 — Interações, chave e esconderijo

## Objetivo
Expandir a sala de teste com as primeiras mecânicas jogáveis locais: olhar para objetos, usar o botão de interação, coletar uma chave, destrancar uma porta e entrar/sair de um armário.

## Como testar quando houver um projeto Unity
1. Copie toda a pasta `Assets` deste repositório para um projeto Unity 3D.
2. Abra uma cena vazia.
3. Crie um GameObject vazio chamado `PrototypeBootstrap`.
4. Adicione o componente `PrototypeSceneBuilder`.
5. Pressione Play. A sala, o jogador e a interface mobile serão criados durante o Play Mode.
6. Para testar no computador, use o mouse para mirar e os botões da interface; para Android, configure Build Profiles e teste em aparelho real.

## Mecânicas adicionadas
- **Botão INTERAGIR:** ativa o objeto destacado no centro da câmera.
- **Chave coletável:** mire na chave dourada sobre a mesa e toque em INTERAGIR.
- **Porta trancada:** precisa da chave; ao usá-la, a porta é destrancada e pode ser aberta/fechada.
- **Esconderijo:** mire no armário e toque em INTERAGIR para entrar. Toque novamente para sair.
- **Inventário local:** guarda identificadores dos itens coletados durante a sessão de teste.
- **Controles mobile:** joystick, olhar por toque, correr e interagir.

## Estrutura dos scripts
- `Interaction/IInteractable.cs` — contrato comum de interação.
- `Interaction/PlayerInteractor.cs` — detecção por raycast e botão de interação.
- `Interaction/DoorInteractable.cs` — porta com chave opcional.
- `Interaction/PickupItem.cs` — item coletável.
- `Interaction/HidingSpot.cs` — entrar e sair do esconderijo.
- `Player/SimpleInventory.cs` — inventário local simples.
- `Player/MobilePlayerMotor.cs` — movimento e pausa enquanto escondido.

## Limitações conhecidas
- Esta etapa é um protótipo greybox; não contém inimigos, animações finais, sons, puzzles completos ou multiplayer.
- O inventário é local e temporário, sem salvamento.
- A interação usa raycast no centro da câmera.
- O HUD usa UnityEngine.UI e StandaloneInputModule. Projetos configurados somente com o novo Input System precisam habilitar também o suporte ao Input Manager legado ou adaptar o EventSystem.
- Os scripts ainda precisam ser compilados e testados no Unity Editor. Nenhum APK foi gerado ou validado nesta etapa.
