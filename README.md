# Granny 1: The Arrival Multiplayer

Projeto de jogo de terror multiplayer para Android, desenvolvido em Unity com C#.

A proposta combina ideias de jogos de terror e multiplayer como referências de design, mas os scripts, mapas, interface, modelos, áudio e sistemas deste repositório serão implementações originais. Não inclui arquivos extraídos de Granny: The Arrival ou Cursed House Multiplayer.

## Estado atual

**Versão:** 0.1 — Fundação do projeto  
**Plataforma prioritária:** Android  
**Engine planejada:** Unity 6 LTS (confirmar/instalar uma versão LTS compatível)  
**Linguagem:** C#

> Este repositório ainda não é um projeto Unity completo e compilável. Ele contém a primeira estrutura de scripts e documentação. As pastas de projeto e configurações oficiais do Unity deverão ser geradas pelo Unity Hub/Editor.

## Primeiros passos

1. Instale o Unity Hub em um computador.
2. Instale uma versão Unity LTS com os módulos **Android Build Support**, **Android SDK & NDK Tools** e **OpenJDK**.
3. Crie um projeto 3D (Built-in Render Pipeline para começar) e copie a pasta `Assets` deste repositório para ele.
4. Abra o projeto no Editor e corrija eventuais avisos de versão.
5. Configure o Android como plataforma em **File > Build Profiles** (ou Build Settings, conforme a versão).
6. Teste primeiro em um aparelho Android antes de preparar uma publicação.

## Estrutura inicial

- `Assets/Scripts/Core` — inicialização e modos de jogo.
- `Assets/Scripts/Player` — joystick virtual, câmera por toque e movimentação com CharacterController.
- `Assets/Scripts/Prototype` — construtor procedural da primeira sala de teste e HUD mobile.
- `Assets/Scripts/Core` — configurações iniciais de qualidade gráfica e limite de FPS.
- `Assets/Scripts/Session` — configuração de salas (ainda sem rede).
- `docs` — arquitetura, etapas e decisões do projeto.

## Importante

- O multiplayer online ainda **não está implementado**. A configuração de salas é apenas a base de dados local para a próxima etapa.
- Não há garantia de compatibilidade com todos os celulares; o desempenho será medido em aparelhos reais.
- O projeto não deve incluir anúncios, rastreadores ou SDKs desnecessários.
- Nunca coloque senhas, tokens ou chaves privadas no GitHub.
- Use somente conteúdo próprio ou conteúdo cuja licença/ autorização permita o uso.

Veja [ROADMAP](docs/ROADMAP.md), [ARQUITETURA](docs/ARQUITETURA.md), [guia Android pelo GitHub](docs/ANDROID_GITHUB_WORKFLOW.md) e [Protótipo 0.1](docs/PROTOTYPE_01.md).

## Scripts já adicionados

- `MobileJoystick.cs` — entrada de movimento por joystick na tela.
- `TouchLook.cs` — controle de câmera por arrasto em uma área de toque.
- `MobilePlayerMotor.cs` — movimento com CharacterController.
- `MobilePerformanceSettings.cs` — presets de qualidade e opções de 30/60 FPS.
- `PrototypeSceneBuilder.cs` — cria uma sala greybox, jogador, câmera e HUD durante o Play Mode.
