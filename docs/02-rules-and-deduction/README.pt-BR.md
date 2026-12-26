| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 2. Regras e dedução

Este capítulo acompanha uma missão do primeiro passo até a prova de que o mapa é justo.

## O turno

`Mission.Execute` recebe um comando e devolve se ele foi aceito. Um comando recusado não custa
nada e publica `CommandRefused` com o motivo.

| Comando | O que acontece |
|---|---|
| Andar | Um passo para cima, baixo, esquerda ou direita. A nova casa se abre |
| Varrer | Uma carga. Mina é marcada, chão limpo se abre, área instável explode |
| Bandeira | Uma marca do jogador. Andar sobre ela é recusado |

**Duas distâncias.** Andar usa 4 direções. Números, explosões e scanner usam 8, a *distância do
rei*: `max(|dx|, |dy|)`. Assim, um scanner de alcance 3 cobre uma área de 7 x 7.

**Abrir um zero.** Se não há mina em volta, as vizinhas são seguras e se abrem sozinhas, e assim
por diante. É um preenchimento com fila (`Mission.Open`).

<table>
<tr>
<td align="center"><img src="../media/images/scanner-aim.png" alt="Scanner na mão: a área colorida é o alcance"><br><sub>Scanner na mão: a área colorida é o alcance</sub></td>
<td align="center"><a href="../media/videos/video-20261224-153225.mp4"><img src="../media/images/video-old-town.png" alt="Missão 3: ler números e varrer"></a><br><sub>▶ Missão 3: ler números e varrer</sub></td>
</tr>
</table>

## Área instável e reações em cadeia

Uma casa instável nunca esconde mina. A primeira travessia a racha; a segunda, ou uma varredura, a
detona. `Mission.Explode` é uma busca em largura:

1. A primeira casa vira cratera (onda 0).
2. Toda mina ou casa instável em volta também vira cratera (onda 1), e assim por diante.
3. As casas em volta das explosões não têm mais minas, então se abrem.
4. Se alguma explosão foi ao lado do operador, a blindagem absorve **um** golpe, ou a missão acaba.

Exemplo, com o operador em `S` varrendo o primeiro `~`:

```text
antes:   S . . . ~ * ~ . .
ondas:           0 1 2
depois:  S . . . o o o . .     o = cratera
```

Uma carga eliminou uma mina e abriu tudo em volta, mas deixou uma parede de crateras. Essa é a
troca: informação e segurança agora, menos rotas depois.

O mesmo no jogo. A varredura no alto, à direita, detonou três casas instáveis e uma mina:

<table>
<tr>
<td align="center"><img src="../media/images/chain-before.png" alt="Antes da varredura"><br><sub>Antes da varredura</sub></td>
<td align="center"><img src="../media/images/chain-after.png" alt="Depois: quatro crateras e chão aberto"><br><sub>Depois: quatro crateras e chão aberto</sub></td>
</tr>
</table>

Como crateras só tiram casas, uma rota fechada nunca reabre. Então, após cada mudança,
`RouteExists` procura do operador até cada alvo, e a missão termina na hora com "Sem passagem", em
vez de deixar o jogador vagando.

## Dedução: duas regras bastam

`Core/Controllers/Deduction.cs` prova coisas a partir dos números visíveis. Cada número aberto dá
uma restrição: *entre estas casas desconhecidas há exatamente N minas*.

**Regra 1, um número.** N é 0: todas são seguras. N é igual à quantidade de casas: todas são minas.

**Regra 2, dois números.** Se toda casa desconhecida de A também está em volta de B, as casas que
só B vê têm exatamente `N(B) - N(A)` minas.

```text
a b c      1 (esquerda) vê a, b      -> 1 mina em {a, b}
1 1 #      1 (direita)  vê a, b, c   -> 1 mina em {a, b, c}
           diferença: 1 - 1 = 0 minas em {c}: c é segura
```

As regras rodam até nada mudar. Existem métodos mais fortes (testar todas as combinações), mas um
mapa que precisasse deles pareceria injusto: o jogador não veria o motivo. O limite do
solucionador é uma decisão de design.

`Proofs_are_never_wrong_on_random_fields` compara cada prova com as minas reais.

## O operador do computador

`OperatorBot` joga pela mesma visão que você:

1. Executa a dedução.
2. Se uma rota provada chega a um alvo, anda por ela.
3. Senão, procura informação. Cada opção custa *passos até lá + passos otimistas dali até o alvo*,
   e uma varredura custa um extra. A mais barata vence.

O passo 3 é a ideia do A* aplicada à exploração. As distâncias vêm do algoritmo de Dijkstra
(`RouteMap`): uma busca responde "a que distância fica?" para o tabuleiro inteiro.

## Construir um mapa justo

`MapGenerator.Generate` é **gerar e testar**:

1. Embaralha as casas e as distribui: pontos de controle, caixas, ruínas, áreas instáveis, minas.
   Nada fica ao lado do início, então o primeiro número é um zero.
2. Teste barato: existe alguma rota, ignorando o que o jogador sabe?
3. Teste caro: `BotProfile.Solver`, que nunca chuta e nunca erra, joga com as regras reais. Se
   travar, começa de novo.
4. Após 60 falhas, mantém 85% das minas e ruínas. O laço sempre termina, porque um campo vazio tem
   uma rota óbvia.

Os números do solucionador viram as metas: a estrela de rota permite 125% dos passos dele, a de
economia uma varredura a mais do que ele usou, e o limite de passos é um múltiplo dos passos dele.
Assim, toda meta é possível, qualquer que seja o mapa.

A garantia vale **a partir do início** da missão. Depois de um erro, uma carga desperdiçada ou uma
ponte queimada, pode sobrar um chute.

A geração avança um pouco em cada quadro enquanto a tela de instruções aparece (`BriefingScene`).

Anterior: [1. Arquitetura](../01-architecture/README.pt-BR.md) · Próximo: [3. Receitas](../03-how-to/README.pt-BR.md)
