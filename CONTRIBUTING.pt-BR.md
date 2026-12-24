| 🇺🇸 [en](CONTRIBUTING.md) | 🇧🇷 [pt-BR](CONTRIBUTING.pt-BR.md) | 🤖 [ai](CONTRIBUTING.ai.md) |
|---|---|---|

# Como contribuir

Contribuições ao Minezone Pathfinder são bem-vindas. Este é um jogo didático, então o código é
feito para ser lido tanto quanto jogado.

## Issues

Para um bug, informe quando possível:

* Versão do jogo (mostrada no menu principal) e sistema operacional
* Dispositivo (teclado, mouse ou controle)
* Missão, ou o número do mapa e as opções de uma missão rápida
* Passos para reproduzir, o que aconteceu e o que você esperava

Para uma ideia, explique a motivação e como ela muda o jeito de jogar.

## Pull Requests

Mantenha-os focados e explique o que mudou e por quê. Para novos modos, regras ou mudanças de
arquitetura, abra uma issue antes. Antes de abrir um PR:

* Rode `dotnet build` e `dotnet test`. Avisos são erros.
* Jogue a mudança pelo menos uma vez: testes não mostram se algo é divertido.

## Diretrizes de código

* Mantenha `Core/` livre do MonoGame.
* Comunique-se por eventos (`EventBus`) em vez de chamadas diretas entre sistemas.
* Documente todo membro público com `/// <summary>`; o build falha sem isso.
* Escreva todo `using` explicitamente.
* Mantenha as regras em `Core/Rules/Mission.cs` e cubra-as em `MissionTests`.
* Nunca exponha minas ocultas por `IMissionView`.
* Escreva comentários em inglês e explique o porquê, não só o quê.
* Apoie mudanças de balanceamento em números do simulador (veja as
  [Receitas](docs/03-how-to/README.pt-BR.md#ajustar-a-dificuldade)).

## Traduções

* Os textos do jogo ficam em `scripts/generate-texts.cs`. Altere-os lá e rode
  `dotnet run scripts/generate-texts.cs`; não edite os arquivos JSON à mão.
* Use só caracteres Latin-1. Os testes medem os textos que precisam caber em uma linha.
* Uma mudança na documentação deve chegar a todos os idiomas. Se não puder traduzir, altere a
  versão em inglês e avise.

## Recursos

A arte usa formas primitivas, e o som é sintetizado. Não adicione imagens, sons ou fontes que você
não tenha o direito de compartilhar.

## Licença

Ao contribuir, você concorda que suas contribuições sejam distribuídas sob a
[Licença MIT](LICENSE) do projeto.
