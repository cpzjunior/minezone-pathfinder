| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 3. Receitas

Guias passo a passo para as mudanças mais comuns, com os arquivos que cada uma toca.

## Adicionar uma missão

1. Adicione um valor a `MissionId` em `Core/Campaign/MissionCatalog.cs`, na ordem da campanha.
2. Adicione a `MissionDefinition` a `MissionCatalog.All`: uma semente, um cenário e as regras.
3. Adicione `mission.{Id}`, `mission.{Id}.story` e `mission.{Id}.tip` à tabela de textos.
4. Teste algumas sementes com o simulador (abaixo) e fique com uma da dificuldade desejada.
5. Rode `dotnet test`. Ele falha se o mapa perdeu minas ou se um texto falta ou é longo demais.

```csharp
new MissionDefinition(MissionId.Swamp, 4, Scenery.Swamp, new MissionRules { Width = 14, Height = 9, Mines = 24, Unstable = 10, Scans = 5 }),
```

## Adicionar um cenário

1. Adicione um valor a `Scenery` em `Core/Campaign/MissionCatalog.cs`.
2. Em `Rendering/SceneryArt.cs`, defina os objetos das margens (`PropsOf`), os das casas bloqueadas
   (`BlocksOf`) e a cor do chão (`GroundOf`).
3. Um objeto novo é um método que desenha em volta de um centro, dentro de um quadrado de tamanho
   dado, com frações de -0.5 a 0.5. Assim ele funciona em qualquer tamanho.

Os testes esperam um cenário por missão. Mantenha a regra que protege o jogador: **dentro do
tabuleiro, objetos grandes só ficam em casas bloqueadas**. As marcas pequenas no solo dependem
apenas da posição, então nunca dão pista de uma mina. Mudar a ordem do enum muda o cenário das
missões rápidas, porque o número do mapa o escolhe.

## Adicionar uma regra

1. Adicione uma propriedade a `MissionRules`, com um padrão que a desligue.
2. Aplique-a em `Core/Rules/Mission.cs` e publique um evento se o jogador precisar notar.
3. Se o jogador precisar vê-la, adicione-a a `CellInfo` ou `IMissionView`.
4. Cubra-a em `MissionTests` com um campo desenhado como texto.
5. Mostre-a: `BoardArt`, `MissionHud` ou a linha de mensagens da `MissionScene`.

A legenda dos campos de teste (`Minefield.Parse`):

| Caractere | Casa |
|---|---|
| `.` | Solo |
| `*` | Mina |
| `#` | Ruína |
| `~` | Área instável |
| `S`, `G` | Início, destino |
| `C`, `+` | Ponto de controle, caixa de suprimentos |

## Ajustar a dificuldade

`BalanceSimulator` joga centenas de tentativas em segundos:

```csharp
var map = MissionCatalog.Get(MissionId.NightWatch).CreateMap();
var report = BalanceSimulator.Measure(map, BotProfile.Medium, runs: 400);
Console.WriteLine($"{report.WinRate:P0} won, {report.Exploded} exploded");
```

O jeito mais rápido de rodar é um teste ou um pequeno projeto de console. Os controles, do mais
suave ao mais forte: a semente, `Scans`, `Unstable`, `RationFactor`, `Mines`. Os números atuais
estão no [capítulo 4](../04-campaign-and-balance/README.pt-BR.md#balanceamento-por-simulação).

## Adicionar um texto traduzido

1. Adicione uma linha à tabela em `scripts/generate-texts.cs`, com os cinco idiomas lado a lado.
2. Rode `dotnet run scripts/generate-texts.cs` na raiz do repositório. Ele reescreve
   `src/MinezonePathfinder/Content/Lang/*.json`; não edite esses arquivos à mão.
3. Use: `Text.Get("my.key")`, ou `Text.Format("my.key", value)` para marcadores `{0}`.
4. Se for desenhado em uma única linha, adicione-o a `SingleLines` em `InfrastructureTests.cs`, que
   o mede em todos os idiomas.

## Adicionar um idioma

1. Adicione uma coluna à tabela em `scripts/generate-texts.cs` e o código a `codes`.
2. Registre-o em `Localization/LanguageCatalog.cs`.
3. Para caracteres além de Latin-1, adicione uma `CharacterRegion` aos arquivos `.spritefont` e use
   uma fonte que os contenha.

## Adicionar uma tela

1. Crie `Scenes/MyScene.cs`, derivando de `Scene`.
2. Monte um `Menu` no construtor e receba a cena para a qual voltar.
3. Implemente `Update` (chamando `_menu.Update(Input, Services.Audio)`) e `Draw`.
4. Abra: `Services.Scenes.Switch(new MyScene(Services, this));`

A troca acontece no início do próximo update, então uma cena pode pedi-la no meio do próprio
`Update`.

## Adicionar uma opção

1. Adicione a propriedade a `Settings/GameSettings.cs` e valide-a em `Sanitize`.
2. Adicione um método a `Scenes/GameServices.cs` que a altere, aplique e salve.
3. Adicione uma linha a `Scenes/OptionsScene.cs` e o rótulo à tabela de textos.

<table>
<tr>
<td align="center"><img src="../media/images/options.png" alt="Opções"><br><sub>Opções</sub></td>
<td align="center"><img src="../media/images/how-to-play.png" alt="Como jogar"><br><sub>Como jogar</sub></td>
</tr>
</table>

## Adicionar um efeito sonoro

1. Adicione um valor a `SoundCue` em `Audio/AudioService.cs`.
2. Sintetize-o no construtor com `ToneGenerator.Generate`.
3. Toque-o em um tratador de eventos da `MissionScene`: `Services.Audio.Play(SoundCue.MyCue);`

## Mudar o ícone

Altere as formas em `scripts/make-icon.cs` e rode `dotnet run scripts/make-icon.cs` na raiz do
repositório. Ele reescreve `Icon.ico` e `Icon.bmp`.

## Capturar telas e vídeo

Ambos funcionam em builds Debug e Release.

- **F2** salva um PNG de 1280x720 em `Imagens/Minezone Pathfinder/`.
- **F3** inicia e para uma gravação MP4 (H.264, 60 fps) em `Vídeos/Minezone Pathfinder/`. Um ponto
  vermelho pisca na janela, mas não no vídeo.

Um exemplo de cada:

<table>
<tr>
<td align="center"><img src="../media/images/main-menu.png" alt="Captura do menu principal"><br><sub>Captura do menu principal</sub></td>
<td align="center"><a href="../media/videos/video-20261224-153114.mp4"><img src="../media/images/video-boot-camp.png" alt="Gravação da missão 1"></a><br><sub>▶ Gravação da missão 1</sub></td>
</tr>
</table>

Onde essas pastas não existem, os arquivos vão para a pasta pessoal. A gravação precisa do
[ffmpeg](https://ffmpeg.org) no `PATH` (no Windows: `winget install Gyan.FFmpeg`, depois reabra o
terminal ou a IDE). Sem ele, F3 só mostra uma mensagem.

Como funciona (`Rendering/FrameCapture.cs`): depois de `Renderer.EndFrame`, o quadro ainda está no
`RenderTarget2D` do renderizador. A captura chama `SaveAsPng`; o gravador copia com `GetData` e
escreve os pixels na entrada padrão de um processo `ffmpeg`.

- O vídeo não tem som: o MonoGame não expõe o áudio mixado. Use o
  [OBS Studio](https://obsproject.com) quando precisar de som.
- Quadros nunca são perdidos, mas uma máquina lenta joga mais devagar enquanto grava.
- Fechar o jogo finaliza o arquivo. O botão Stop do depurador mata o processo e pode deixar um
  arquivo quebrado: pare com F3 antes.

## Gerar as versões de navegador e Android

As duas compilam os mesmos arquivos do jogo de desktop; cada projeto só acrescenta um ponto de
entrada e uma classe de plataforma. Elas não estão na solution, porque precisam de ferramentas
extras e o jogo de desktop não.

### Navegador

**Usa:** o projeto `src/MinezonePathfinder.Web`, o .NET compilado para WebAssembly e uma prévia do
MonoGame, a primeira com suporte à web.

**Instale**, só uma vez (o `dotnet-serve` é um pequeno servidor web para testar):

```bash
dotnet workload restore src/MinezonePathfinder.Web/MinezonePathfinder.Web.csproj
dotnet tool install -g dotnet-serve
```

**Gere e teste:**

```bash
dotnet publish src/MinezonePathfinder.Web -c Release -o artifacts/web
dotnet serve -d artifacts/web/wwwroot -p 8080
```

Abra `http://localhost:8080`. Abrir o `index.html` direto do disco não funciona. Para publicar,
envie o conteúdo de `artifacts/web/wwwroot` para o itch.io ou o GitHub Pages como está. Os saves
ficam no navegador do jogador.

### Android

**Usa:** o projeto `src/MinezonePathfinder.Android`, o MonoGame estável, o Android SDK e um JDK. O Visual
Studio não é necessário.

**Instale**, só uma vez. O segundo comando baixa o Android SDK e o JDK para `C:\android` e aceita
as licenças do Android; os dois últimos dizem ao build onde eles estão. No Linux e no macOS, troque
as pastas e defina as duas variáveis no seu shell.

```powershell
dotnet workload install android
dotnet build src/MinezonePathfinder.Android -t:InstallAndroidDependencies -f net10.0-android "-p:AndroidSdkDirectory=C:\android\sdk" "-p:JavaSdkDirectory=C:\android\jdk" -p:AcceptAndroidSDKLicenses=True
[Environment]::SetEnvironmentVariable('ANDROID_HOME', 'C:\android\sdk', 'User')
[Environment]::SetEnvironmentVariable('JAVA_HOME', 'C:\android\jdk', 'User')
```

Depois, abra um novo terminal. Se você usa o Visual Studio, a carga de trabalho "Desenvolvimento de
interface do usuário de aplicativo multiplataforma do .NET" substitui este passo.

**Gere e teste**, com um celular conectado (depuração USB ligada) ou um emulador aberto:

```bash
dotnet build src/MinezonePathfinder.Android -t:Run
```

Para ter um `.apk` e copiar para o celular, use `./scripts/publish.ps1 -Android`
([Publicar uma release](#publicar-uma-release)).

Para atender outro sistema, implemente `Platform/IGamePlatform.cs` em um projeto como esses.

## Publicar uma release

`scripts/publish.ps1` gera os pacotes que os jogadores baixam. Ele roda no PowerShell 7.4+
(Windows, Linux ou macOS):

1. Mude a versão em **dois** lugares: `<Version>` no `MinezonePathfinder.csproj` e
   `GameInfo.Version` (mostrada no menu). O script para se os dois não baterem.
2. Rode `./scripts/publish.ps1` na raiz do repositório. Ele roda os testes, publica um build
   Release autocontido por sistema (o jogador não precisa do .NET) e empacota cada um em
   `artifacts/release/<versão>/`.
3. Crie a tag `v<versão>` (por exemplo `v1.1.0`) no GitHub e anexe os pacotes na release.

O padrão são todos os sistemas desktop que o MonoGame suporta: Windows, Linux e macOS, cada um
em x64 e ARM64. Escolha menos com `-Runtimes win-x64, linux-x64`. Builds Release não têm as
teclas de debug (F9/F10). Os pacotes de Windows são `.zip`; os de Linux e macOS são `.tar.gz`,
que guarda a permissão de executar o jogo. O build de macOS não é notarizado pela Apple, então
na primeira abertura o jogador precisa autorizá-lo nos ajustes de privacidade e segurança do
sistema.

O script vem da skill e encontra sozinho o projeto, o nome e a versão. `-Web` acrescenta a
versão de navegador em `.zip` e `-Android` acrescenta um `.apk`, assinado com a chave de debug
do computador que o gera: o celular só atualiza o jogo se o `.apk` novo tiver a mesma chave.

Anterior: [2. Regras e dedução](../02-rules-and-deduction/README.pt-BR.md) · Próximo: [4. Campanha e balanceamento](../04-campaign-and-balance/README.pt-BR.md)
