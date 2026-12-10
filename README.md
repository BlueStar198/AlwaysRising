# AlwaysRising

Plataforma 2D arcade de subida de torre com foco em velocidade e precisao.

## Requisitos
- **Unity:** `6000.6.8f1` (usar exatamente a mesma versao para evitar conflitos de serializacao)

## Controles Atuais (Prototipo de Movimento)
- **Move:** Stick / WASD / Setas
- **Jump:** Botao de Pulo / Espaco (pulo variavel: segurar pula mais alto; inclui Coyote Time e Jump Buffer)
- **Wall Slide / Climb:** Empurrar contra a parede no ar para deslizar; segurar Cima para escalar ou Baixo para descer mais rapido
- **Wall Jump:** Pular encostado na parede
- **Dash (8 direcoes):** Botao de Dash (Sprint/Shift) + direcao (1 uso no ar, recarrega ao tocar o chao; pode cancelar com pulo)

## Regras de Colaboracao (Git)
1. **Nao editar a mesma cena (`.unity`) ao mesmo tempo.** Use uma cena propria (`Assets/Scenes/Sandbox_<SeuNome>.unity`) para testes.
2. **Trabalhe com Prefabs.** Alteracoes de Player, inimigos e HUD devem ir em seus respectivos Prefabs.
3. **Sempre commite arquivos `.meta` junto com os assets** e mantenha `Packages/packages-lock.json` sincronizado.
4. **Antes de comecar a trabalhar:** faca `git pull` da branch `main` e crie uma branch para sua tarefa (`feat/...`, `art/...`, `fix/...`).
