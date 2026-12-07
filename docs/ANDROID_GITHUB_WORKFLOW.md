# Desenvolvimento Android pelo GitHub

## O que o GitHub faz
- Armazena scripts, cenas, configurações e documentação.
- Permite editar arquivos pelo navegador ou GitHub Codespaces.
- GitHub Actions pode automatizar validações e builds quando o projeto Unity estiver completo.

## O que o GitHub não substitui
O GitHub não é um editor visual de cenas Unity. Para montar cenas, importar modelos e configurar componentes, precisamos do Unity Editor em algum momento. Um workflow de CI pode compilar o projeto sem abrir o Editor manualmente, mas ainda precisa de uma instalação/licença Unity configurada e de todos os arquivos do projeto.

## Primeira etapa
1. Criar/abrir um projeto Unity 3D compatível com Android.
2. Copiar a pasta `Assets/Scripts` para o projeto.
3. Criar uma cena de teste com um objeto Player, CharacterController e câmera.
4. Criar Canvas com joystick e uma área de arrasto para a câmera.
5. Conectar as referências dos componentes no Inspector.
6. Testar em Android e ajustar desempenho com medições reais.

## Segurança
- Não armazenar senhas, tokens ou chaves privadas no repositório.
- Não incluir APKs de origem desconhecida.
- Revisar dependências antes de adicioná-las.
- Não prometer ausência absoluta de vulnerabilidades; manter atualizações e auditorias.
