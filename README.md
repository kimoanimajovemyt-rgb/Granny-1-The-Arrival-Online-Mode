# Granny 1: The Arrival Multiplayer

Projeto de jogo de terror multiplayer para Android, desenvolvido em Unity com C#.

A proposta combina ideias de jogos de terror e multiplayer como referências de design, mas os scripts, mapas, interface, modelos, áudio e sistemas deste repositório serão implementações originais. Não inclui arquivos extraídos de Granny: The Arrival ou Cursed House Multiplayer.

## Estado atual

**Versão:** 0.2 — Interações locais  
**Plataforma prioritária:** Android  
**Engine planejada:** Unity 6 LTS (confirmar/instalar uma versão LTS compatível)  
**Linguagem:** C#

> Este repositório ainda não é um projeto Unity completo e compilável. Ele contém scripts e documentação para serem integrados a um projeto Unity. As pastas de projeto e configurações oficiais do Unity deverão ser geradas pelo Unity Hub/Editor.

## Protótipo atual

A cena greybox pode criar:
- Sala simples, jogador em primeira pessoa e iluminação leve.
- Joystick virtual, câmera por toque e botão de corrida.
- Botão **INTERAGIR** e indicação do objeto observado.
- Chave coletável e inventário local.
- Porta que exige a chave e abre/fecha.
- Armário usado como esconderijo, com opção de sair.

Consulte [Protótipo 0.2](docs/PROTOTYPE_01.md) para instruções e limitações.

## Primeiros passos

1. Instale o Unity Hub em um computador.
2. Instale uma versão Unity LTS com os módulos **Android Build Support**, **Android SDK & NDK Tools** e **OpenJDK**.
3. Crie um projeto 3D e copie a pasta `Assets` deste repositório para ele.
4. Abra uma cena vazia, crie um GameObject vazio chamado `PrototypeBootstrap` e adicione `PrototypeSceneBuilder`.
5. Pressione Play para gerar a sala de teste. Depois configure Android em Build Profiles e teste em aparelho real.

## Estrutura inicial

- `Assets/Scripts/Core` — inicialização e modos de jogo.
- `Assets/Scripts/Player` — controles, movimentação e inventário.
- `Assets/Scripts/Interaction` — portas, itens e esconderijos.
- `Assets/Scripts/Prototype` — construtor procedural da sala de teste e HUD mobile.
- `docs` — arquitetura, etapas e decisões do projeto.

## Importante

- O multiplayer online ainda **não está implementado**.
- Não há garantia de compatibilidade com todos os celulares; o desempenho será medido em aparelhos reais.
- O projeto não deve incluir anúncios, rastreadores ou SDKs desnecessários.
- Nunca coloque senhas, tokens ou chaves privadas no GitHub.
- Use somente conteúdo próprio ou conteúdo cuja licença/autorização permita o uso.
- Os scripts desta etapa ainda não foram compilados nem testados no Unity Editor; não existe APK validado.

Veja [ROADMAP](docs/ROADMAP.md), [ARQUITETURA](docs/ARQUITETURA.md), [guia Android pelo GitHub](docs/ANDROID_GITHUB_WORKFLOW.md) e [Protótipo 0.2](docs/PROTOTYPE_01.md).
