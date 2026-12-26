| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# Minezone Pathfinder: Creating the Safe Route

A guerra acabou, mas as minas continuam lá. Leia os números, use um scanner limitado e marque
uma rota segura pelo campo. Um jogo de lógica e estratégia inspirado em Campo Minado, feito com
MonoGame (C#/.NET).

Este é um **jogo didático**, criado com a skill
[create-didactic-monogame](https://github.com/cpzjunior/skills/tree/main/game-development/create-didactic-monogame):
o código é todo documentado, e a [documentação](#aprenda-com-o-código) explica como e por que ele
foi feito assim.

## Recursos

- **Uma rota, não um campo limpo:** você não precisa achar todas as minas, só um caminho seguro
  da borda esquerda até o destino.
- **Sem chute:** um solucionador joga cada mapa antes de você. Se o mapa exigir um chute, ele é
  descartado.
- **Scanner limitado:** cada carga revela o que uma casa próxima esconde.
- **Área instável:** aguenta uma travessia. A segunda, ou uma varredura, a detona, e a explosão se
  espalha para minas e áreas instáveis vizinhas. Crateras bloqueiam o caminho.
- **Campanha:** 12 missões, cada uma com uma ideia nova: ruínas, área instável,
  reações em cadeia, pontos de controle, caixas de suprimentos, scanner fraco, noite e limite de
  passos. Não há segunda chance: detonar uma mina encerra a tentativa.
- **Estrelas:** chegar, fazer uma rota curta e usar poucas varreduras.
- **Missão rápida:** tamanho do campo, minas, cargas, área instável, blindagem e um número de mapa
  para compartilhar.
- **Opções:** 5 idiomas (English, Português, Español, Italiano, Deutsch), três volumes, tela
  cheia, 4 temas de cores e um interruptor para efeitos de movimento.
- **Sem arquivos de imagem ou som:** a arte usa formas primitivas, o ícone é desenhado por um
  script, e os efeitos e a música são sintetizados em código.

## Capturas de tela

As imagens e os vídeos mostram o jogo em inglês.

<table>
<tr>
<td align="center"><img src="docs/media/images/main-menu.png" alt="Menu principal"><br><sub>Menu principal</sub></td>
<td align="center"><img src="docs/media/images/village.png" alt="Primeira Varredura: a estrada da vila"><br><sub>Primeira Varredura: a estrada da vila</sub></td>
<td align="center"><img src="docs/media/images/campaign.png" alt="Campanha"><br><sub>Campanha</sub></td>
</tr>
<tr>
<td align="center"><img src="docs/media/images/night-watch.png" alt="Vigília Noturna: números distantes somem"><br><sub>Vigília Noturna: números distantes somem</sub></td>
<td align="center"><img src="docs/media/images/chain-after.png" alt="Reação em cadeia: quatro crateras com uma varredura"><br><sub>Reação em cadeia: quatro crateras com uma varredura</sub></td>
<td align="center"><img src="docs/media/images/mission-failed.png" alt="Um erro encerra a missão"><br><sub>Um erro encerra a missão</sub></td>
</tr>
</table>

## Vídeos

> **Observação:** os vídeos não têm som, porque o gravador do jogo (F3) captura só a imagem.

Clique em uma imagem para abrir o vídeo.

<table>
<tr>
<td align="center"><a href="docs/media/videos/video-20261224-153114.mp4"><img src="docs/media/images/video-boot-camp.png" alt="Missão 1: Treinamento"></a><br><sub>▶ Missão 1: Treinamento</sub></td>
<td align="center"><a href="docs/media/videos/video-20261224-153150.mp4"><img src="docs/media/images/video-first-sweep.png" alt="Missão 2: Primeira Varredura"></a><br><sub>▶ Missão 2: Primeira Varredura</sub></td>
<td align="center"><a href="docs/media/videos/video-20261224-153225.mp4"><img src="docs/media/images/video-old-town.png" alt="Missão 3: Cidade Velha"></a><br><sub>▶ Missão 3: Cidade Velha</sub></td>
</tr>
</table>

## Requisitos

O jogo de desktop só precisa do [.NET 10 SDK](https://dotnet.microsoft.com/download). As outras
versões são opcionais:

| Versão | Projeto | MonoGame | O que instalar além do .NET |
|---|---|---|---|
| Desktop (Windows, Linux, macOS) | `src/MinezonePathfinder` | DesktopGL 3.8.6.1 | Nada |
| Navegador | `src/MinezonePathfinder.Web` | WebGL2 3.8.7-preview.1 (uma prévia) | Workload `wasm-tools` |
| Android 9 ou mais novo | `src/MinezonePathfinder.Android` | Android 3.8.6.1 | Workload `android`, Android SDK e um JDK |

Os comandos estão em [Gerar as versões de navegador e Android](docs/03-how-to/README.pt-BR.md#gerar-as-versões-de-navegador-e-android).

## Executar

```bash
dotnet run --project src/MinezonePathfinder
dotnet test
```

O primeiro build restaura as ferramentas de conteúdo do MonoGame (`.config/dotnet-tools.json`) e
gera as fontes.

## Como jogar

Todos os dispositivos funcionam ao mesmo tempo.

| | Teclado | Mouse | Controle | Toque |
|---|---|---|---|---|
| Andar | Setas ou WASD | Clique esquerdo numa casa | Analógico esquerdo ou direcional | Toque em uma casa |
| Varrer | E, mirar, Enter | Clique do meio, ou botão SCANNER e clique esquerdo | X, mirar, A | Botão do scanner e dois toques na casa |
| Bandeira | F, mirar, Enter | Clique direito | Y, mirar, A | Botão da bandeira e um toque em cada casa |
| Guardar a ferramenta | Esc | — | B | Toque no botão dela de novo |
| Pausa | Esc ou P | — | Start | Botão no canto |
| Tela cheia | F11 ou Alt+Enter | — | — | — |
| Captura de tela | F2 | — | — | — |
| Gravar vídeo (precisa do ffmpeg) | F3 | — | — | — |

Com o dedo, um toque anda na hora pelo terreno conhecido, mas uma casa que pode explodir exige **dois toques**: o
primeiro só a marca, e deslizar o dedo corrige a escolha. Os menus têm um direcional, um **OK** e um **X**
(voltar) na tela.

Um número conta as minas nas 8 casas em volta. Uma casa sem número não tem nenhuma, então as
vizinhas se abrem sozinhas. Ruínas, áreas instáveis, caixas, pontos de controle e o destino nunca
escondem minas. **Como jogar**, no menu principal, mostra cada tipo de casa.

Em builds Debug, **F9** vence e **F10** perde na hora. Para recomeçar, use **Apagar progresso da
campanha** na tela da campanha.

## Aprenda com o código

| Capítulo | O que você vai aprender |
|---|---|
| [1. Arquitetura](docs/01-architecture/README.pt-BR.md) | Camadas, a regra "o Core não conhece o MonoGame", padrões |
| [2. Regras e dedução](docs/02-rules-and-deduction/README.pt-BR.md) | O tabuleiro, reações em cadeia, as regras de dedução, o solucionador, geração de mapas |
| [3. Receitas](docs/03-how-to/README.pt-BR.md) | Adicionar missão, regra, texto, tela, som; capturar; publicar |
| [4. Campanha e balanceamento](docs/04-campaign-and-balance/README.pt-BR.md) | Missões como dados, estrelas, balanceamento por simulação |
| [5. Áudio](docs/05-audio/README.pt-BR.md) | Como sons e música são sintetizados sem arquivos |

Regras impostas pelo build: avisos são erros, sem usings implícitos, tipos de referência
anuláveis e **documentação XML obrigatória** em todo membro público.

## Release

`scripts/publish.ps1` roda os testes e gera um pacote independente por sistema em
`artifacts/release/<version>/` ([detalhes](docs/03-how-to/README.pt-BR.md#publicar-uma-release)).

## Contribuição e licença

Contribuições são bem-vindas: veja [CONTRIBUTING](CONTRIBUTING.pt-BR.md). O código usa a
[Licença MIT](LICENSE).

## Créditos

Conceito original: [Minezone Pathfinder: Creating the Safe Route](https://github.com/cpzjunior/project-ideas/tree/main/game-concepts/beginner/minezone-pathfinder-creating-the-safe-route),
do repositório [project-ideas](https://github.com/cpzjunior/project-ideas).

Fontes: [Archivo Black](https://github.com/Omnibus-Type/ArchivoBlack) e Anonymous Pro (Mark
Simonson), ambas sob a SIL Open Font License (veja `src/MinezonePathfinder/Content/Fonts`).
Música e efeitos sonoros: originais, gerados pelo código do jogo.
