| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 1. Arquitetura

Este capítulo explica **como o código está organizado e por quê**. A meta é uma estrutura simples
o bastante para seguir de `Program.cs` até a última regra.

## A regra única: o Core não conhece o MonoGame

```mermaid
flowchart TD
    Program --> Game[MinezonePathfinderGame]
    Game -->|cria| Services[GameServices]
    Game --> Scenes
    Scenes --> UI
    Scenes --> Rendering
    Scenes --> Input
    Scenes --> Audio
    Scenes --> Localization
    Scenes --> Settings
    Scenes --> Core
    Input --> Core
    Rendering --> Core
    Settings --> Core
    subgraph Core [Core: C# puro, sem MonoGame]
        Mission
        Minefield
        Deduction
        OperatorBot
        MapGenerator
        MissionCatalog
        EventBus
    end
```

Tudo em `Core/` é C# puro. As setas só apontam **para** o Core, nunca para fora. Isso torna as
regras:

- **Testáveis.** `MissionTests` desenha um campo pequeno como texto e verifica o que acontece, em
  milissegundos e sem janela.
- **Jogáveis pelo computador.** O gerador joga cada mapa até o fim antes de mostrá-lo. Isso só é
  possível porque uma missão é um objeto comum.
- **Compartilhadas.** Campanha e missões rápidas usam a mesma classe `Mission` com outras
  `MissionRules`.

## Pasta por pasta

| Pasta | O que mora ali | Equivalente em um sistema de negócio |
|---|---|---|
| `Core/Board/` | `Cell`, `GridSize`, `Minefield` (o mapa antes de alguém pisar nele) | Domínio |
| `Core/Rules/` | `Mission` (uma tentativa), `MissionRules`, comandos, resultados e a visão | Domínio |
| `Core/Controllers/` | `Deduction`, `RouteMap`, `OperatorBot`, `Walkway` | Serviços de domínio |
| `Core/Generation/` | `MapGenerator` | Serviço de domínio |
| `Core/Campaign/` | O catálogo de missões e o progresso | Domínio (outro agregado) |
| `Core/Simulation/` | O simulador de balanceamento | Ferramenta de teste que acompanha o domínio |
| `Core/Events/` | O barramento e os eventos da missão | Eventos de domínio |
| `Scenes/` | Uma classe por tela, o HUD, efeitos, a máquina de estados | Aplicação / controllers |
| `UI/` | O `Menu` usado por todas as telas | Componentes de UI |
| `Rendering/` | Primitivas, desenhos do tabuleiro, temas, captura | Infraestrutura (saída) |
| `Input/` | Leitura dos dispositivos e os controladores do jogador | Infraestrutura (entrada) |
| `Platform/` | O que muda entre desktop, navegador e Android | Infraestrutura |
| `Audio/`, `Localization/`, `Settings/` | Sintetizador, traduções, arquivos JSON | Infraestrutura |
| `MinezonePathfinderGame.cs` | Cria e conecta tudo | Raiz de composição |

## Dois objetos para um mapa

`Minefield` é o mapa como foi construído: imutável, compartilhado por todas as tentativas.
`Mission` é o que aconteceu em cima dele: casas abertas, crateras, bandeiras, cargas. Tentar de
novo cria outra `Mission` sobre o mesmo `Minefield`.

## A visão: um jogador que não consegue trapacear

Controladores nunca recebem a `Mission`. Eles recebem `IMissionView`, em que `At(cell)` só conta o
que um jogador pode saber. O operador do computador usa a mesma visão, então, se ele termina um
mapa, uma pessoa também consegue. Equivalente em negócio: uma API que devolve um DTO, não a
entidade com seus segredos.

Um teste protege isso: `The_view_never_tells_where_a_mine_is_until_the_end`.

## Um jogo por turnos dentro de um laço de 60 Hz

O MonoGame chama `Update` 60 vezes por segundo, mas as regras só avançam quando um controlador
devolve um comando. O que se move entre os turnos (o operador deslizando, partículas, a cadeia se
espalhando) é desenho e mora na cena. As regras resolvem a explosão inteira em uma chamada;
`BoardEffects` atrasa cada clarão conforme sua onda, para o olho acompanhar.

## Um jogo, várias plataformas

`Platform/IGamePlatform.cs` lista tudo o que muda entre os sistemas: onde ficam os saves, se o
jogo pode fechar, se ele roda em uma janela, se o dedo é o controle habitual. As cenas fazem
perguntas ("posso sair?") e nunca verificam em que sistema estão.

| Projeto | Classe de plataforma | Saves | Fica de fora |
|---|---|---|---|
| `src/MinezonePathfinder` | `DesktopPlatform` | Arquivos | — |
| `src/MinezonePathfinder.Web` | `WebPlatform` | `localStorage` do navegador | Capturas, "Sair" |
| `src/MinezonePathfinder.Android` | `AndroidPlatform` | Arquivos do aplicativo | Capturas, opções de janela |

Os projetos web e Android incluem os arquivos do projeto de desktop, em vez de referenciar uma
biblioteca, porque cada um compila com um pacote diferente do MonoGame.

### Um dedo em um campo minado

`Input/TouchController.cs` é mais um `IMissionController`, como o mouse. Um dedo cobre mais de uma casa em
um campo cheio, e um passo errado encerra a missão. Por isso a regra é: **o que pode ser desfeito leva um
toque, o que não pode leva dois**.

- Andar por terreno aberto, pôr bandeiras e tudo o que as regras recusariam acontecem na hora.
- Um passo em terreno desconhecido ou instável e uma varredura só marcam a casa (`AimState.Chosen`). A
  linha e a coluna dela se acendem, para saber qual é debaixo do dedo, e deslizar corrige.

### Sem segundo plano no navegador

O navegador roda o jogo em uma única thread: um cálculo longo congelaria a página. `MapGenerator.Search` é
um iterador que retorna depois de cada comando do solucionador, e `BriefingScene` o avança por alguns
milissegundos em cada quadro. Todas as plataformas usam o mesmo código, e uma semente gera o mesmo mapa em
todas.

## Padrões, e onde encontrá-los

| Padrão | Onde | Em uma frase |
|---|---|---|
| Command | `MissionCommand`, `Mission.Execute` | Controladores pedem; as regras aceitam ou recusam |
| Strategy | `IMissionController`: botões, mouse, toque, bot | Mesma interface, jogadores intercambiáveis |
| Observer / barramento de eventos | `Core/Events/` | As regras não sabem quem toca os sons |
| Máquina de estados | `SceneManager`, `MissionPhase` | Um estado por vez |
| Raiz de composição | `MinezonePathfinderGame.LoadContent` | Todos os serviços nascem em um lugar |
| Records alterados com `with` | `MissionRules` | Uma variante é dado novo, não código novo |
| Gerar e testar | `MapGenerator` | Construa ao acaso, guarde o que passar na prova |
| Aleatoriedade com semente | Gerador, bots, testes | Mesma semente, mesmo resultado |

## Regras de qualidade impostas pelo build

Ficam em `Directory.Build.props` e `MinezonePathfinder.csproj`: avisos são erros, sem usings
implícitos, tipos de referência anuláveis e documentação XML obrigatória (`CS1591`).

Próximo: [2. Regras e dedução](../02-rules-and-deduction/README.pt-BR.md)
