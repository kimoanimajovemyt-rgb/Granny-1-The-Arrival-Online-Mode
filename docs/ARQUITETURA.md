# Arquitetura inicial

## Princípios
1. Android primeiro; PC poderá ser uma plataforma futura.
2. Scripts e conteúdo originais.
3. O cliente não decide resultados críticos de partidas online.
4. Rede, voz e analytics não serão adicionados sem necessidade e análise de privacidade.
5. A otimização será validada por testes, não por promessas de tamanho ou FPS.

## Camadas planejadas
- **Apresentação:** menus, HUD, controles de toque e opções.
- **Gameplay:** jogador, interação, inventário, objetivos, inimigos e eventos.
- **Sessão:** modo de jogo, sala, participantes e estado da partida.
- **Rede (futura):** transporte, sincronização e validação autoritativa.
- **Plataforma:** configurações Android, áudio, desempenho e permissões.

## Estado da rede
A versão 0.1 não contém networking. `RoomConfig` apenas descreve parâmetros de uma sala. Antes de escolher uma biblioteca ou serviço, vamos comparar manutenção, custo, limites, suporte Android, segurança e requisitos de servidor.

## Segurança e privacidade
- Não armazenar senhas de jogadores no cliente.
- Não enviar tokens ou chaves privadas ao GitHub.
- Validar no servidor ações que afetem o resultado da partida.
- Permitir silenciar/bloquear jogadores e denunciar abuso quando houver chat.
- Solicitar permissões somente quando forem necessárias.
- Voz deve ser opcional e controlável pelo usuário.
