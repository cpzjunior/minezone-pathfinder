| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 4. Campanha e balanceamento

## Uma ideia nova por missão

A campanha é uma lista em `Core/Campaign/MissionCatalog.cs`. Cada missão muda uma coisa, então o
jogador sempre sabe o que há para aprender.

| # | Missão | Tabuleiro | Minas | Novidade |
|---|---|---|---|---|
| 1 | Treinamento | 9 x 7 | 6 | Ler os números |
| 2 | Primeira Varredura | 11 x 8 | 15 | Mais minas: o scanner importa |
| 3 | Cidade Velha | 13 x 9 | 17 | Ruínas bloqueiam o caminho |
| 4 | Lado a Lado | 13 x 9 | 21 | Comparar dois números |
| 5 | Terreno Instável | 14 x 9 | 23 | Área instável |
| 6 | Reação em Cadeia | 15 x 10 | 28 | 32 casas instáveis: explosões se espalham |
| 7 | Pontos de Controle | 16 x 10 | 32 | Dois pontos a visitar antes |
| 8 | Suprimentos | 17 x 10 | 35 | 2 cargas, 5 caixas |
| 9 | Sinal Fraco | 17 x 10 | 36 | Scanner de alcance 1 |
| 10 | Vigília Noturna | 17 x 10 | 36 | Números legíveis até 3 casas |
| 11 | Últimas Rações | 19 x 11 | 46 | Limite de passos |
| 12 | A Rota Segura | 22 x 12 | 58 | Tudo junto |

Os mapas são aleatórios, mas fixados por uma semente: todos jogam os mesmos, e tentar de novo traz
o mesmo campo. Assim vale a pena aprender com um erro. O arquivo de save não guarda mapas.

<table>
<tr>
<td align="center"><img src="../media/images/campaign.png" alt="Campanha"><br><sub>Campanha</sub></td>
<td align="center"><img src="../media/images/briefing.png" alt="Instruções da missão 3"><br><sub>Instruções da missão 3</sub></td>
</tr>
<tr>
<td align="center"><a href="../media/videos/video-20261224-153114.mp4"><img src="../media/images/video-boot-camp.png" alt="Missão 1: Treinamento"></a><br><sub>▶ Missão 1: Treinamento</sub></td>
<td align="center"><a href="../media/videos/video-20261224-153150.mp4"><img src="../media/images/video-first-sweep.png" alt="Missão 2: Primeira Varredura"></a><br><sub>▶ Missão 2: Primeira Varredura</sub></td>
</tr>
</table>

**Sem segunda chance.** Nenhuma missão da campanha dá blindagem: uma explosão que atinge o operador
encerra a tentativa. A blindagem ainda é uma regra (`MissionRules.Armor`), mas só as missões rápidas
a oferecem. No código, a missão 4 é `BareHands`, o nome antigo, porque os saves o usam.

## Cenário

Cada missão acontece em algum lugar: uma vila, um depósito, uma estrada à noite. `SceneryArt`
desenha as margens do tabuleiro, uma estrada que chega ao início e sai do destino, e as casas
bloqueadas (uma casa em ruínas na vila, uma rocha na terra seca). Casas bloqueadas mantêm sempre a
mesma base escura, então são reconhecidas em qualquer lugar.

O cenário nunca toca nas regras e não usa os números aleatórios do gerador. Um teste fixa as metas
de passos dos 12 mapas (`The_campaign_maps_never_change_by_accident`). Nas missões rápidas, o
número do mapa também escolhe o cenário.

<table>
<tr>
<td align="center"><img src="../media/images/village.png" alt="Primeira Varredura: uma vila"><br><sub>Primeira Varredura: uma vila</sub></td>
<td align="center"><img src="../media/images/night-watch.png" alt="Vigília Noturna: janelas acesas"><br><sub>Vigília Noturna: janelas acesas</sub></td>
<td align="center"><img src="../media/images/safe-route.png" alt="A Rota Segura: o vale da fronteira"><br><sub>A Rota Segura: o vale da fronteira</sub></td>
</tr>
</table>

## Estrelas e desbloqueio

- **Chegou:** alcançar o destino. Isso também abre a próxima missão.
- **Rota curta:** no máximo 125% dos passos do solucionador, arredondados para cima.
- **Econômico:** no máximo uma varredura a mais que o solucionador.

Exemplo: o solucionador atravessa o Treinamento em 21 passos e sem varreduras, então as metas são
`ceil(21 x 1.25) = 27` passos e 1 varredura.

Só a vitória desbloqueia; estrelas nunca barram o caminho. Elas são para quem quiser voltar.

<table>
<tr>
<td align="center"><img src="../media/images/result.png" alt="Resultado: as três estrelas"><br><sub>Resultado: as três estrelas</sub></td>
<td align="center"><img src="../media/images/quick-mission.png" alt="Missão rápida"><br><sub>Missão rápida</sub></td>
</tr>
</table>

## Balanceamento por simulação

Três bots jogam cada missão. Eles diferem no que uma pessoa diferiria: o fraco lê um número por
vez, e todos escorregam de vez em quando, confiando em uma casa que não provaram. Taxa de vitória
em 400 tentativas:

| Missão | Fraco | Médio | Forte |
|---|---|---|---|
| Treinamento | 90% | 98% | 99% |
| Primeira Varredura | 94% | 92% | 96% |
| Cidade Velha | 79% | 90% | 96% |
| Lado a Lado | 85% | 89% | 95% |
| Terreno Instável | 46% | 82% | 93% |
| Reação em Cadeia | 77% | 90% | 93% |
| Pontos de Controle | 77% | 80% | 87% |
| Suprimentos | 47% | 81% | 89% |
| Sinal Fraco | 9% | 64% | 86% |
| Vigília Noturna | 37% | 63% | 86% |
| Últimas Rações | 0% | 62% | 81% |
| A Rota Segura | 1% | 53% | 77% |

Como ler:

- O solucionador, que nunca escorrega, vence todas as missões com três estrelas
  (`The_solver_wins_every_mission_with_every_star`). A dificuldade vem de erros, não de sorte.
- O bot fraco falha nas missões finais porque não compara dois números. Lado a Lado é onde as
  instruções ensinam isso, uma missão antes de se tornar necessário.
- Vigília Noturna é mais difícil para pessoas do que a tabela diz: os bots lembram todo número.
- Os bots não detonam áreas instáveis de propósito. Quem faz isso tem uma ferramenta a mais.

As sementes foram escolhidas simulando 40 candidatas por missão e ficando com uma próxima da curva
desejada. Bots são uma régua, não jogadores: só jogando se descobre se é divertido.

## Modo Debug

Em builds Debug, F9 vence e F10 perde na hora, pelos eventos normais, então resultados e
desbloqueios funcionam como sempre. Builds Release não têm essas teclas.

Anterior: [3. Receitas](../03-how-to/README.pt-BR.md) · Próximo: [5. Áudio](../05-audio/README.pt-BR.md)
