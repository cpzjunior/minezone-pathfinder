#:property PublishAot=false
// Generates src/MinezonePathfinder/Content/Lang/{en,pt-BR,es,it,de}.json from the table below.
// Every text lives in one place with all five languages side by side, so a key can never be
// added to one language and forgotten in another. Run from the repository root:
//
//     dotnet run scripts/generate-texts.cs
//
// Rules (checked by the tests): Latin-1 characters only (the fonts have nothing else), and
// placeholders {0}, {1}... must match across languages.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;

var codes = new[] { "en", "pt-BR", "es", "it", "de" };

// Key, English, Portuguese (Brazil), Spanish, Italian, German.
var texts = new (string Key, string En, string Pt, string Es, string It, string De)[]
{
    ("language.choose", "Choose your language", "Escolha seu idioma", "Elige tu idioma", "Scegli la tua lingua", "Wähle deine Sprache"),

    // Main menu.
    ("menu.subtitle", "Creating the safe route", "Criando a rota segura", "Creando la ruta segura", "Creare la via sicura", "Der sichere Weg"),
    ("menu.campaign", "Campaign", "Campanha", "Campaña", "Campagna", "Kampagne"),
    ("menu.quickMission", "Quick mission", "Missão rápida", "Misión rápida", "Missione veloce", "Schneller Einsatz"),
    ("menu.howToPlay", "How to play", "Como jogar", "Cómo jugar", "Come si gioca", "Spielregeln"),
    ("menu.options", "Options", "Opções", "Opciones", "Opzioni", "Optionen"),
    ("menu.quit", "Quit", "Sair", "Salir", "Esci", "Beenden"),
    ("quit.confirm", "Quit the game?", "Sair do jogo?", "¿Salir del juego?", "Uscire dal gioco?", "Spiel beenden?"),
    ("quit.yes", "Yes, quit", "Sim, sair", "Sí, salir", "Sì, esci", "Ja, beenden"),
    ("quit.no", "Cancel", "Cancelar", "Cancelar", "Annulla", "Abbrechen"),
    ("menu.hint", "Arrows: navigate  ·  Enter: select  ·  Esc: back", "Setas: navegar  ·  Enter: escolher  ·  Esc: voltar", "Flechas: navegar  ·  Enter: elegir  ·  Esc: volver", "Frecce: naviga  ·  Invio: scegli  ·  Esc: indietro", "Pfeile: wählen  ·  Enter: bestätigen  ·  Esc: zurück"),
    ("menu.hint.touch", "Tap: select  ·  Tap again or OK: confirm", "Toque: selecionar  ·  Toque de novo ou OK: confirmar", "Toque: seleccionar  ·  Otro toque u OK: confirmar", "Tocco: seleziona  ·  Altro tocco o OK: conferma", "Tippen: auswählen  ·  Nochmal oder OK: bestätigen"),

    // Options.
    ("options.title", "Options", "Opções", "Opciones", "Opzioni", "Optionen"),
    ("options.language", "Language", "Idioma", "Idioma", "Lingua", "Sprache"),
    ("options.masterVolume", "Master volume", "Volume geral", "Volumen general", "Volume generale", "Gesamtlautstärke"),
    ("options.musicVolume", "Music", "Música", "Música", "Musica", "Musik"),
    ("options.sfxVolume", "Sound effects", "Efeitos sonoros", "Efectos de sonido", "Effetti sonori", "Soundeffekte"),
    ("options.display", "Display", "Tela", "Pantalla", "Schermo", "Anzeige"),
    ("options.theme", "Theme", "Tema", "Tema", "Tema", "Farbschema"),
    ("options.visualEffects", "Motion effects", "Efeitos de movimento", "Efectos de movimiento", "Effetti di movimento", "Bewegungseffekte"),
    ("options.visualEffects.help", "Screen shake and particles. Turn them off if motion bothers you.", "Tremor de tela e partículas. Desligue se o movimento incomodar.", "Temblor de pantalla y partículas. Desactívalos si el movimiento te molesta.", "Tremolio dello schermo e particelle. Disattivali se il movimento ti disturba.", "Bildschirmwackeln und Partikel. Schalte sie aus, wenn Bewegung dich stört."),
    ("options.on", "On", "Ligado", "Sí", "Sì", "An"),
    ("options.off", "Off", "Desligado", "No", "No", "Aus"),
    ("options.back", "Back", "Voltar", "Volver", "Indietro", "Zurück"),
    ("display.windowed", "Window", "Janela", "Ventana", "Finestra", "Fenster"),
    ("display.fullscreen", "Fullscreen", "Tela cheia", "Pantalla completa", "Schermo intero", "Vollbild"),
    ("theme.FieldOps", "Field operations", "Operação de campo", "Operación de campo", "Operazione sul campo", "Feldeinsatz"),
    ("theme.RetroGreen", "Retro green", "Verde retrô", "Verde retro", "Verde retrò", "Retro-Grün"),
    ("theme.Sunset", "Sunset", "Pôr do sol", "Atardecer", "Tramonto", "Sonnenuntergang"),
    ("theme.Paper", "Paper", "Papel", "Papel", "Carta", "Papier"),

    // Controls, one line per device, and one per tool in hand.
    ("help.Keyboard", "Arrows or WASD: walk  ·  E: scanner  ·  F: flag  ·  Enter: confirm  ·  Esc: pause", "Setas ou WASD: andar  ·  E: scanner  ·  F: bandeira  ·  Enter: confirmar  ·  Esc: pausa", "Flechas o WASD: andar  ·  E: escáner  ·  F: bandera  ·  Enter: confirmar  ·  Esc: pausa", "Frecce o WASD: cammina  ·  E: scanner  ·  F: bandiera  ·  Invio: conferma  ·  Esc: pausa", "Pfeile oder WASD: gehen  ·  E: Scanner  ·  F: Flagge  ·  Enter: bestätigen  ·  Esc: Pause"),
    ("help.Mouse", "Left click: walk  ·  Right click: flag  ·  Middle click or SCANNER button: scan", "Clique esquerdo: andar  ·  Clique direito: bandeira  ·  Clique do meio ou botão SCANNER: varrer", "Clic izquierdo: andar  ·  Clic derecho: bandera  ·  Clic central o botón ESCÁNER: escanear", "Clic sinistro: cammina  ·  Clic destro: bandiera  ·  Clic centrale o tasto SCANNER: scansiona", "Linksklick: gehen  ·  Rechtsklick: Flagge  ·  Mittelklick oder SCANNER-Knopf: scannen"),
    ("help.Gamepad", "Stick or D-pad: walk  ·  X: scanner  ·  Y: flag  ·  A: confirm  ·  Start: pause", "Analógico ou direcional: andar  ·  X: scanner  ·  Y: bandeira  ·  A: confirmar  ·  Start: pausa", "Stick o cruceta: andar  ·  X: escáner  ·  Y: bandera  ·  A: confirmar  ·  Start: pausa", "Levetta o croce: cammina  ·  X: scanner  ·  Y: bandiera  ·  A: conferma  ·  Start: pausa", "Stick oder Steuerkreuz: gehen  ·  X: Scanner  ·  Y: Flagge  ·  A: bestätigen  ·  Start: Pause"),
    ("help.Touch", "Tap: walk  ·  Unknown square: tap twice  ·  At the right: scanner and flag", "Toque: andar  ·  Casa desconhecida: dois toques  ·  À direita: scanner e bandeira", "Toca: andar  ·  Casilla desconocida: dos toques  ·  A la derecha: escáner y bandera", "Tocca: cammina  ·  Casella ignota: due tocchi  ·  A destra: scanner e bandiera", "Tippen: gehen  ·  Unbekanntes Feld: zweimal  ·  Rechts: Scanner und Flagge"),
    ("help.aimScanner", "Scanner: move the aim and confirm. Each scan uses one charge.  ·  Esc or B: cancel", "Scanner: mova a mira e confirme. Cada varredura gasta uma carga.  ·  Esc ou B: cancelar", "Escáner: mueve la mira y confirma. Cada escaneo gasta una carga.  ·  Esc o B: cancelar", "Scanner: sposta il mirino e conferma. Ogni scansione usa una carica.  ·  Esc o B: annulla", "Scanner: Ziel bewegen und bestätigen. Jeder Scan kostet eine Ladung.  ·  Esc oder B: abbrechen"),
    ("help.aimScanner.touch", "Scanner: tap a square in range. Each scan uses one charge.  ·  Tap the button again: cancel", "Scanner: toque em uma casa ao alcance. Cada varredura gasta uma carga.  ·  Toque no botão de novo: cancelar", "Escáner: toca una casilla al alcance. Cada escaneo gasta una carga.  ·  Toca otra vez el botón: cancelar", "Scanner: tocca una casella a portata. Ogni scansione usa una carica.  ·  Tocca di nuovo il tasto: annulla", "Scanner: Feld in Reichweite antippen. Jeder Scan kostet eine Ladung.  ·  Knopf nochmal: abbrechen"),
    ("help.aimFlag", "Flag: move the aim and confirm.  ·  Esc or B: finish", "Bandeira: mova a mira e confirme.  ·  Esc ou B: terminar", "Bandera: mueve la mira y confirma.  ·  Esc o B: terminar", "Bandiera: sposta il mirino e conferma.  ·  Esc o B: fine", "Flagge: Ziel bewegen und bestätigen.  ·  Esc oder B: fertig"),
    ("help.aimFlag.touch", "Flag: tap the squares.  ·  Tap the button again: finish", "Bandeira: toque nas casas.  ·  Toque no botão de novo: terminar", "Bandera: toca las casillas.  ·  Toca otra vez el botón: terminar", "Bandiera: tocca le caselle.  ·  Tocca di nuovo il tasto: fine", "Flagge: Felder antippen.  ·  Knopf nochmal antippen: fertig"),
    ("help.againWalk", "Tap the same square again to step on it.", "Toque de novo na mesma casa para pisar nela.", "Toca otra vez la misma casilla para pisarla.", "Tocca di nuovo la stessa casella per calpestarla.", "Tippe dasselbe Feld nochmal an, um es zu betreten."),
    ("help.againScan", "Tap the same square again to scan it.", "Toque de novo na mesma casa para varrê-la.", "Toca otra vez la misma casilla para escanearla.", "Tocca di nuovo la stessa casella per scansionarla.", "Tippe dasselbe Feld nochmal an, um es zu scannen."),

    // Screenshot and video capture (F2, F3).
    ("capture.screenshotSaved", "Screenshot saved", "Captura de tela salva", "Captura guardada", "Screenshot salvato", "Screenshot gespeichert"),
    ("capture.recordingStarted", "Recording... (F3 to stop)", "Gravando... (F3 para parar)", "Grabando... (F3 para parar)", "Registrazione... (F3 per fermare)", "Aufnahme... (F3 zum Beenden)"),
    ("capture.videoSaved", "Video saved", "Vídeo salvo", "Vídeo guardado", "Video salvato", "Video gespeichert"),
    ("capture.ffmpegMissing", "Recording needs ffmpeg installed", "A gravação precisa do ffmpeg instalado", "La grabación necesita ffmpeg instalado", "La registrazione richiede ffmpeg installato", "Die Aufnahme braucht installiertes ffmpeg"),
    ("capture.failed", "Capture failed", "A captura falhou", "La captura falló", "Cattura non riuscita", "Aufnahme fehlgeschlagen"),
    ("saves.temporary", "Saves are in a temporary folder and may be lost", "Os saves estão em uma pasta temporária e podem se perder", "Las partidas están en una carpeta temporal y pueden perderse", "I salvataggi sono in una cartella temporanea e possono andare persi", "Spielstände liegen in einem temporären Ordner und können verloren gehen"),
    ("debug.hint", "F9: win  ·  F10: lose", "F9: vencer  ·  F10: perder", "F9: ganar  ·  F10: perder", "F9: vinci  ·  F10: perdi", "F9: gewinnen  ·  F10: verlieren"),

    // Pause.
    ("pause.title", "Paused", "Pausado", "Pausa", "Pausa", "Pause"),
    ("pause.resume", "Resume", "Continuar", "Continuar", "Riprendi", "Weiter"),
    ("pause.restart", "Restart", "Recomeçar", "Reiniciar", "Ricomincia", "Neu starten"),
    ("pause.howToPlay", "How to play", "Como jogar", "Cómo jugar", "Come si gioca", "Spielregeln"),
    ("pause.options", "Options", "Opções", "Opciones", "Opzioni", "Optionen"),
    ("pause.quit", "Abandon mission", "Abandonar missão", "Abandonar misión", "Abbandona missione", "Einsatz abbrechen"),

    // Rules page. Each text is a single line (see the test that measures them).
    ("rules.title", "How to play", "Como jogar", "Cómo jugar", "Come si gioca", "Spielregeln"),
    ("rules.goal", "Walk from the left edge to the destination without setting off a mine.", "Ande da borda esquerda até o destino sem detonar nenhuma mina.", "Camina desde el borde izquierdo hasta el destino sin detonar ninguna mina.", "Cammina dal bordo sinistro alla destinazione senza far esplodere le mine.", "Geh vom linken Rand zum Ziel, ohne eine Mine auszulösen."),
    ("rules.number", "A number counts the mines in the 8 squares around it. No number means none.", "O número conta as minas nas 8 casas em volta. Sem número, não há nenhuma.", "El número cuenta las minas en las 8 casillas de alrededor. Sin número, no hay ninguna.", "Il numero conta le mine nelle 8 caselle intorno. Senza numero, non ce ne sono.", "Die Zahl zählt die Minen in den 8 Feldern ringsum. Keine Zahl heißt keine Mine."),
    ("rules.flag", "Flag what you think is a mine. You cannot step on a flag by accident.", "Marque o que você acha que é mina. Não dá para pisar numa bandeira sem querer.", "Marca lo que creas que es una mina. No puedes pisar una bandera sin querer.", "Segna ciò che pensi sia una mina. Non puoi calpestare una bandiera per sbaglio.", "Markiere vermutete Minen. Auf eine Flagge kannst du nicht versehentlich treten."),
    ("rules.scanner", "The scanner tells what a nearby square hides. Charges are limited.", "O scanner revela o que uma casa próxima esconde. As cargas são limitadas.", "El escáner revela lo que esconde una casilla cercana. Las cargas son limitadas.", "Lo scanner rivela cosa nasconde una casella vicina. Le cariche sono limitate.", "Der Scanner zeigt, was ein nahes Feld verbirgt. Die Ladungen sind begrenzt."),
    ("rules.unstable", "Unstable ground never hides a mine and holds one crossing. A scan sets it off.", "Área instável nunca esconde mina e aguenta uma travessia. Varrer a detona.", "El suelo inestable nunca esconde minas y aguanta un paso. Escanearlo lo detona.", "Il terreno instabile non nasconde mine e regge un passaggio. Una scansione lo fa esplodere.", "Instabiler Boden verbirgt nie eine Mine und hält einmal. Ein Scan sprengt ihn."),
    ("rules.cracked", "Once cracked, stepping on it again makes it explode.", "Depois de rachada, pisar nela de novo causa uma explosão.", "Una vez agrietado, volver a pisarlo provoca una explosión.", "Una volta crepato, calpestarlo di nuovo lo fa esplodere.", "Ist er einmal gerissen, explodiert er beim nächsten Schritt."),
    ("rules.crater", "Blasts set off mines and unstable ground next to them. Craters block the way.", "Explosões detonam minas e áreas instáveis vizinhas. Crateras bloqueiam o caminho.", "Las explosiones detonan minas y suelo inestable vecinos. Los cráteres bloquean el paso.", "Le esplosioni innescano mine e terreno instabile vicini. I crateri bloccano la via.", "Explosionen zünden Minen und instabilen Boden daneben. Krater versperren den Weg."),
    ("rules.checkpoint", "Visit every checkpoint before the destination, in any order.", "Visite todos os pontos de controle antes do destino, em qualquer ordem.", "Visita todos los puntos de control antes del destino, en cualquier orden.", "Visita tutti i punti di controllo prima della destinazione, in qualsiasi ordine.", "Besuche vor dem Ziel alle Kontrollpunkte, egal in welcher Reihenfolge."),
    ("rules.supply", "A crate gives one scanner charge.", "Uma caixa dá uma carga de scanner.", "Una caja da una carga de escáner.", "Una cassa dà una carica per lo scanner.", "Eine Kiste gibt eine Scannerladung."),

    // Campaign screen.
    ("campaign.title", "Campaign", "Campanha", "Campaña", "Campagna", "Kampagne"),
    ("campaign.locked", "Open the route of the previous mission first.", "Primeiro abra a rota da missão anterior.", "Primero abre la ruta de la misión anterior.", "Prima apri la via della missione precedente.", "Öffne zuerst den Weg des vorigen Einsatzes."),
    ("campaign.attempts", "Routes opened: {0} of {1}", "Rotas abertas: {0} de {1}", "Rutas abiertas: {0} de {1}", "Vie aperte: {0} su {1}", "Geöffnete Wege: {0} von {1}"),
    ("campaign.best", "Shortest route: {0} steps", "Rota mais curta: {0} passos", "Ruta más corta: {0} pasos", "Via più breve: {0} passi", "Kürzester Weg: {0} Schritte"),
    ("campaign.reset", "Reset campaign progress", "Apagar progresso da campanha", "Borrar progreso de la campaña", "Azzera i progressi", "Fortschritt zurücksetzen"),
    ("campaign.resetConfirm", "Press again to erase", "Pressione de novo para apagar", "Pulsa otra vez para borrar", "Premi di nuovo per cancellare", "Nochmal drücken zum Löschen"),
    ("campaign.reset.help", "Erases every star and record. Settings are kept.", "Apaga todas as estrelas e recordes. As opções continuam.", "Borra todas las estrellas y récords. Las opciones se conservan.", "Cancella tutte le stelle e i record. Le opzioni restano.", "Löscht alle Sterne und Rekorde. Die Einstellungen bleiben."),
    ("campaign.back", "Back", "Voltar", "Volver", "Indietro", "Zurück"),
    ("campaign.help", "Every map can be crossed by logic alone, without guessing. Win a mission to open the next one. Stars: arrive, take a short route, and use few scans.", "Todo mapa pode ser atravessado só com lógica, sem chute. Vença uma missão para abrir a próxima. Estrelas: chegar, fazer uma rota curta e usar poucas varreduras.", "Todos los mapas se pueden cruzar solo con lógica, sin adivinar. Gana una misión para abrir la siguiente. Estrellas: llegar, hacer una ruta corta y usar pocos escaneos.", "Ogni mappa si può attraversare con la sola logica, senza tirare a indovinare. Vinci una missione per aprire la successiva. Stelle: arrivare, fare una via breve e usare poche scansioni.", "Jede Karte lässt sich allein mit Logik durchqueren, ohne Raten. Gewinne einen Einsatz, um den nächsten zu öffnen. Sterne: ankommen, kurzer Weg und wenige Scans."),

    // Briefing.
    ("briefing.number", "Mission {0} of {1}", "Missão {0} de {1}", "Misión {0} de {1}", "Missione {0} di {1}", "Einsatz {0} von {1}"),
    ("briefing.seed", "Map {0}", "Mapa {0}", "Mapa {0}", "Mappa {0}", "Karte {0}"),
    ("briefing.start", "Start mission", "Iniciar missão", "Iniciar misión", "Inizia missione", "Einsatz starten"),
    ("briefing.preparing", "Preparing the map...", "Preparando o mapa...", "Preparando el mapa...", "Preparazione della mappa...", "Karte wird vorbereitet..."),
    ("briefing.back", "Back", "Voltar", "Volver", "Indietro", "Zurück"),
    ("briefing.mines", "Mines: {0}", "Minas: {0}", "Minas: {0}", "Mine: {0}", "Minen: {0}"),
    ("briefing.scans", "Scanner charges: {0} (range {1})", "Cargas do scanner: {0} (alcance {1})", "Cargas del escáner: {0} (alcance {1})", "Cariche dello scanner: {0} (portata {1})", "Scannerladungen: {0} (Reichweite {1})"),
    ("briefing.armor", "Armor: {0}", "Blindagem: {0}", "Blindaje: {0}", "Corazza: {0}", "Panzerung: {0}"),
    ("briefing.vision", "Night: you read numbers up to {0} squares away", "Noite: você lê números a até {0} casas", "Noche: lees números hasta a {0} casillas", "Notte: leggi i numeri fino a {0} caselle", "Nacht: Zahlen sind bis {0} Felder weit lesbar"),
    ("briefing.rations", "Step limit: {0}", "Limite de passos: {0}", "Límite de pasos: {0}", "Limite di passi: {0}", "Schrittlimit: {0}"),
    ("briefing.stars", "Stars: arrive  ·  at most {0} steps  ·  scans used, at most: {1}", "Estrelas: chegar  ·  no máximo {0} passos  ·  varreduras, no máximo: {1}", "Estrellas: llegar  ·  como máximo {0} pasos  ·  escaneos, como máximo: {1}", "Stelle: arrivare  ·  al massimo {0} passi  ·  scansioni, al massimo: {1}", "Sterne: ankommen  ·  höchstens {0} Schritte  ·  Scans, höchstens: {1}"),

    // Missions: name, story and what is new.
    ("mission.BootCamp", "Boot Camp", "Treinamento", "Entrenamiento", "Addestramento", "Ausbildung"),
    ("mission.BootCamp.story", "The war is over, but the mines did not get the message. Your training starts on a small field.", "A guerra acabou, mas ninguém avisou as minas. Seu treinamento começa num campo pequeno.", "La guerra terminó, pero nadie avisó a las minas. Tu entrenamiento empieza en un campo pequeño.", "La guerra è finita, ma nessuno ha avvisato le mine. L'addestramento comincia su un campo piccolo.", "Der Krieg ist vorbei, aber den Minen hat es keiner gesagt. Deine Ausbildung beginnt auf einem kleinen Feld."),
    ("mission.BootCamp.tip", "Read the numbers: each one counts the mines around it. If all the mines of a number are already found, the rest around it is safe. One wrong step ends the mission.", "Leia os números: cada um conta as minas em volta. Se todas as minas de um número já foram achadas, o resto em volta é seguro. Um passo errado encerra a missão.", "Lee los números: cada uno cuenta las minas de alrededor. Si ya encontraste todas las minas de un número, el resto es seguro. Un paso en falso termina la misión.", "Leggi i numeri: ognuno conta le mine intorno. Se hai già trovato tutte le mine di un numero, il resto intorno è sicuro. Un passo falso chiude la missione.", "Lies die Zahlen: Jede zählt die Minen ringsum. Sind alle Minen einer Zahl gefunden, ist der Rest sicher. Ein falscher Schritt beendet den Einsatz."),
    ("mission.FirstSweep", "First Sweep", "Primeira Varredura", "Primer Rastreo", "Prima Scansione", "Erste Suche"),
    ("mission.FirstSweep.story", "A village needs its road back. The field is more crowded than the training ground.", "Um vilarejo precisa da estrada de volta. O campo é mais cheio que o do treinamento.", "Un pueblo necesita recuperar su camino. El campo está más lleno que el de entrenamiento.", "Un villaggio rivuole la sua strada. Il campo è più affollato di quello di addestramento.", "Ein Dorf braucht seine Straße zurück. Das Feld ist voller als der Übungsplatz."),
    ("mission.FirstSweep.tip", "When the numbers are not enough, use the scanner: it reaches 3 squares and never lies.", "Quando os números não bastarem, use o scanner: ele alcança 3 casas e nunca mente.", "Cuando los números no basten, usa el escáner: alcanza 3 casillas y nunca miente.", "Quando i numeri non bastano, usa lo scanner: arriva a 3 caselle e non mente mai.", "Wenn die Zahlen nicht reichen, nimm den Scanner: Er reicht 3 Felder weit und lügt nie."),
    ("mission.OldTown", "Old Town", "Cidade Velha", "Ciudad Vieja", "Città Vecchia", "Altstadt"),
    ("mission.OldTown.story", "The old town is rubble now. The clinic on the other side is still waiting for medicine.", "A cidade velha virou entulho. A clínica do outro lado ainda espera os remédios.", "La ciudad vieja es escombros. La clínica del otro lado aún espera las medicinas.", "La città vecchia è in macerie. La clinica dall'altra parte aspetta ancora le medicine.", "Die Altstadt liegt in Trümmern. Die Klinik auf der anderen Seite wartet noch auf Medizin."),
    ("mission.OldTown.tip", "Ruins block the way but never hide mines. Look for a way around before you spend charges.", "Ruínas bloqueiam o caminho, mas nunca escondem minas. Procure um desvio antes de gastar cargas.", "Las ruinas bloquean el paso, pero nunca esconden minas. Busca un rodeo antes de gastar cargas.", "Le rovine bloccano la via, ma non nascondono mine. Cerca una deviazione prima di usare cariche.", "Ruinen versperren den Weg, verbergen aber nie Minen. Such einen Umweg, bevor du Ladungen ausgibst."),
    ("mission.BareHands", "Side by Side", "Lado a Lado", "Lado a Lado", "Fianco a Fianco", "Seite an Seite"),
    ("mission.BareHands.story", "The farmers want their pasture back before spring. One number alone no longer tells you enough here.", "Os agricultores querem o pasto de volta antes da primavera. Aqui, um número sozinho já não diz o bastante.", "Los granjeros quieren recuperar su pasto antes de la primavera. Aquí, un número solo ya no dice lo suficiente.", "I contadini rivogliono il pascolo prima della primavera. Qui un numero da solo non dice più abbastanza.", "Die Bauern wollen ihre Weide vor dem Frühling zurück. Eine Zahl allein verrät hier nicht mehr genug."),
    ("mission.BareHands.tip", "Compare neighboring numbers: if one sees the same squares as another and a few more, the difference tells about the extra ones.", "Compare números vizinhos: se um vê as mesmas casas que o outro e mais algumas, a diferença fala das casas extras.", "Compara números vecinos: si uno ve las mismas casillas que otro y algunas más, la diferencia habla de las que sobran.", "Confronta numeri vicini: se uno vede le stesse caselle di un altro e qualcuna in più, la differenza riguarda quelle in più.", "Vergleiche benachbarte Zahlen: Sieht eine dieselben Felder wie die andere und ein paar mehr, verrät der Unterschied etwas über die übrigen."),
    ("mission.LooseGround", "Loose Ground", "Terreno Instável", "Suelo Inestable", "Terreno Instabile", "Loser Boden"),
    ("mission.LooseGround.story", "Shelling left the ground full of buried charges. The striped squares are marked, not solved.", "Os bombardeios deixaram cargas enterradas. As casas listradas estão marcadas, não resolvidas.", "Los bombardeos dejaron cargas enterradas. Las casillas rayadas están marcadas, no resueltas.", "I bombardamenti hanno lasciato cariche sepolte. Le caselle a strisce sono segnate, non risolte.", "Der Beschuss ließ vergrabene Ladungen zurück. Die gestreiften Felder sind markiert, nicht geräumt."),
    ("mission.LooseGround.tip", "Striped ground holds one crossing: do not count on coming back. Scanning it sets it off from afar, which clears the mines next to it.", "O chão listrado aguenta uma travessia: não conte com a volta. Varrer detona de longe, o que elimina as minas ao lado.", "El suelo rayado aguanta un paso: no cuentes con volver. Escanearlo lo detona de lejos y elimina las minas de al lado.", "Il terreno a strisce regge un passaggio: non contare sul ritorno. Scansionarlo lo fa esplodere da lontano ed elimina le mine accanto.", "Gestreifter Boden hält einmal: Rechne nicht mit dem Rückweg. Ein Scan sprengt ihn aus der Ferne und räumt die Minen daneben."),
    ("mission.ChainReaction", "Chain Reaction", "Reação em Cadeia", "Reacción en Cadena", "Reazione a Catena", "Kettenreaktion"),
    ("mission.ChainReaction.story", "An ammunition depot blew up here. Half of it is still in the ground.", "Um depósito de munição explodiu aqui. Metade dele ainda está no chão.", "Aquí explotó un depósito de munición. La mitad sigue bajo tierra.", "Qui è saltato in aria un deposito di munizioni. Metà è ancora sotto terra.", "Hier flog ein Munitionslager in die Luft. Die Hälfte liegt noch im Boden."),
    ("mission.ChainReaction.tip", "Each blast sets off everything explosive next to it. Before you light a chain, check where it ends, and stand clear.", "Cada explosão detona tudo o que for explosivo ao lado. Antes de iniciar uma cadeia, veja onde ela termina e fique longe.", "Cada explosión detona todo lo explosivo de al lado. Antes de iniciar una cadena, mira dónde termina y aléjate.", "Ogni esplosione innesca tutto ciò che è esplosivo lì accanto. Prima di avviare una catena, guarda dove finisce e stai lontano.", "Jede Explosion zündet alles Explosive daneben. Bevor du eine Kette auslöst, prüf, wo sie endet, und halte Abstand."),
    ("mission.Checkpoints", "Checkpoints", "Pontos de Controle", "Puntos de Control", "Punti di Controllo", "Kontrollpunkte"),
    ("mission.Checkpoints.story", "Two radio relays must work again before the convoy can leave.", "Dois repetidores de rádio precisam voltar a funcionar antes de o comboio partir.", "Dos repetidores de radio deben volver a funcionar antes de que salga el convoy.", "Due ripetitori radio devono tornare a funzionare prima che il convoglio parta.", "Zwei Funkrelais müssen wieder laufen, bevor der Konvoi losfahren kann."),
    ("mission.Checkpoints.tip", "Visit both blue markers, in any order, and then the destination. Do not burn a bridge you still need.", "Visite os dois marcadores azuis, em qualquer ordem, e depois o destino. Não queime uma ponte de que ainda precise.", "Visita los dos marcadores azules, en cualquier orden, y luego el destino. No quemes un puente que aún necesites.", "Visita i due segnali blu, in qualsiasi ordine, e poi la destinazione. Non bruciare un ponte che ti serve ancora.", "Besuche beide blauen Marken, egal in welcher Reihenfolge, und dann das Ziel. Brich keine Brücke ab, die du noch brauchst."),
    ("mission.SupplyDrop", "Supply Drop", "Suprimentos", "Suministros", "Rifornimenti", "Nachschub"),
    ("mission.SupplyDrop.story", "The scanner batteries fell from the plane, all over the field, of course.", "As baterias do scanner caíram do avião. No meio do campo, é claro.", "Las baterías del escáner cayeron del avión. En medio del campo, por supuesto.", "Le batterie dello scanner sono cadute dall'aereo. In mezzo al campo, ovviamente.", "Die Scannerbatterien fielen aus dem Flugzeug. Quer über das Feld, natürlich."),
    ("mission.SupplyDrop.tip", "You start with only 2 charges. Crates give one more each, and a crate never hides a mine.", "Você começa com só 2 cargas. Cada caixa dá mais uma, e caixas nunca escondem minas.", "Empiezas con solo 2 cargas. Cada caja da una más, y las cajas nunca esconden minas.", "Cominci con solo 2 cariche. Ogni cassa ne dà un'altra, e le casse non nascondono mine.", "Du beginnst mit nur 2 Ladungen. Jede Kiste gibt eine weitere, und unter Kisten liegt nie eine Mine."),
    ("mission.WeakSignal", "Weak Signal", "Sinal Fraco", "Señal Débil", "Segnale Debole", "Schwaches Signal"),
    ("mission.WeakSignal.story", "Something in the soil disturbs the scanner. It barely sees past your boots.", "Algo no solo interfere no scanner. Ele mal enxerga além das suas botas.", "Algo en el suelo interfiere con el escáner. Apenas ve más allá de tus botas.", "Qualcosa nel suolo disturba lo scanner. Vede appena oltre i tuoi stivali.", "Etwas im Boden stört den Scanner. Er sieht kaum weiter als bis zu deinen Stiefeln."),
    ("mission.WeakSignal.tip", "The scanner only reaches the 8 squares around you, so setting off unstable ground with it will hit you. Get close, and plan.", "O scanner só alcança as 8 casas em volta, então detonar uma área instável com ele atinge você. Chegue perto e planeje.", "El escáner solo alcanza las 8 casillas de alrededor, así que detonar suelo inestable con él te alcanzará. Acércate y planea.", "Lo scanner arriva solo alle 8 caselle intorno, quindi far esplodere con esso il terreno instabile ti colpirà. Avvicinati e pianifica.", "Der Scanner erreicht nur die 8 Felder um dich. Sprengst du damit instabilen Boden, trifft es dich. Geh nah heran und plane."),
    ("mission.NightWatch", "Night Watch", "Vigília Noturna", "Guardia Nocturna", "Guardia Notturna", "Nachtwache"),
    ("mission.NightWatch.story", "The convoy moves tonight, so you do too. No lights beyond your lantern.", "O comboio parte hoje à noite, então você também. Nenhuma luz além da sua lanterna.", "El convoy sale esta noche, así que tú también. Ninguna luz aparte de tu linterna.", "Il convoglio parte stanotte, quindi anche tu. Nessuna luce oltre alla tua lanterna.", "Der Konvoi fährt heute Nacht, also gehst du auch. Kein Licht außer deiner Laterne."),
    ("mission.NightWatch.tip", "Numbers farther than 3 squares go dark. Remember them, or leave flags, which stay visible.", "Números a mais de 3 casas somem no escuro. Memorize ou deixe bandeiras, que continuam visíveis.", "Los números a más de 3 casillas quedan a oscuras. Memorízalos o deja banderas, que siguen visibles.", "I numeri oltre le 3 caselle spariscono nel buio. Ricordali o lascia bandiere, che restano visibili.", "Zahlen, die mehr als 3 Felder weg sind, liegen im Dunkeln. Merk sie dir oder setz Flaggen, die sichtbar bleiben."),
    ("mission.LastRations", "Last Rations", "Últimas Rações", "Últimas Raciones", "Ultime Razioni", "Letzte Rationen"),
    ("mission.LastRations.story", "Food for one day, a field for two. Every step counts now.", "Comida para um dia, campo para dois. Agora cada passo conta.", "Comida para un día, campo para dos. Ahora cada paso cuenta.", "Cibo per un giorno, campo per due. Ora ogni passo conta.", "Essen für einen Tag, ein Feld für zwei. Jetzt zählt jeder Schritt."),
    ("mission.LastRations.tip", "There is a step limit. A scan at the right place is cheaper than a long walk to look.", "Há um limite de passos. Uma varredura no lugar certo sai mais barata que uma longa caminhada.", "Hay un límite de pasos. Un escaneo en el lugar justo cuesta menos que una larga caminata.", "C'è un limite di passi. Una scansione nel punto giusto costa meno di una lunga camminata.", "Es gibt ein Schrittlimit. Ein Scan an der richtigen Stelle ist billiger als ein langer Marsch."),
    ("mission.SafeRoute", "The Safe Route", "A Rota Segura", "La Ruta Segura", "La Via Sicura", "Der sichere Weg"),
    ("mission.SafeRoute.story", "The last field between the valley and the border. Open this one, and people can go home.", "O último campo entre o vale e a fronteira. Abra este, e as pessoas poderão voltar para casa.", "El último campo entre el valle y la frontera. Abre este y la gente podrá volver a casa.", "L'ultimo campo tra la valle e il confine. Apri questo, e la gente potrà tornare a casa.", "Das letzte Feld zwischen dem Tal und der Grenze. Öffne es, und die Menschen können heim."),
    ("mission.SafeRoute.tip", "Everything you learned: checkpoints, crates, unstable ground, a short-range scanner, darkness and rations.", "Tudo o que você aprendeu: pontos de controle, caixas, áreas instáveis, scanner de curto alcance, escuridão e rações.", "Todo lo que aprendiste: puntos de control, cajas, suelo inestable, escáner de corto alcance, oscuridad y raciones.", "Tutto ciò che hai imparato: punti di controllo, casse, terreno instabile, scanner a corto raggio, buio e razioni.", "Alles, was du gelernt hast: Kontrollpunkte, Kisten, instabiler Boden, ein Scanner mit kurzer Reichweite, Dunkelheit und Rationen."),

    // Quick mission.
    ("quick.title", "Quick mission", "Missão rápida", "Misión rápida", "Missione veloce", "Schneller Einsatz"),
    ("quick.start", "Prepare mission", "Preparar missão", "Preparar misión", "Prepara missione", "Einsatz vorbereiten"),
    ("quick.size", "Field", "Campo", "Campo", "Campo", "Feld"),
    ("size.Small", "Small (10 x 8)", "Pequeno (10 x 8)", "Pequeño (10 x 8)", "Piccolo (10 x 8)", "Klein (10 x 8)"),
    ("size.Medium", "Medium (16 x 10)", "Médio (16 x 10)", "Mediano (16 x 10)", "Medio (16 x 10)", "Mittel (16 x 10)"),
    ("size.Large", "Large (22 x 12)", "Grande (22 x 12)", "Grande (22 x 12)", "Grande (22 x 12)", "Groß (22 x 12)"),
    ("quick.mines", "Mines", "Minas", "Minas", "Mine", "Minen"),
    ("quick.mines.Low", "Few", "Poucas", "Pocas", "Poche", "Wenige"),
    ("quick.mines.Normal", "Normal", "Normal", "Normal", "Normale", "Normal"),
    ("quick.mines.High", "Many", "Muitas", "Muchas", "Molte", "Viele"),
    ("quick.scans", "Scanner charges", "Cargas do scanner", "Cargas del escáner", "Cariche dello scanner", "Scannerladungen"),
    ("quick.scans.Low", "Few", "Poucas", "Pocas", "Poche", "Wenige"),
    ("quick.scans.Normal", "Normal", "Normal", "Normal", "Normale", "Normal"),
    ("quick.scans.High", "Many", "Muitas", "Muchas", "Molte", "Viele"),
    ("quick.unstable", "Unstable ground", "Área instável", "Suelo inestable", "Terreno instabile", "Instabiler Boden"),
    ("quick.unstable.Low", "None", "Nenhuma", "Nada", "Nessuno", "Keiner"),
    ("quick.unstable.Normal", "Some", "Um pouco", "Un poco", "Un po'", "Etwas"),
    ("quick.unstable.High", "A lot", "Bastante", "Mucho", "Molto", "Viel"),
    ("quick.armor", "Armor", "Blindagem", "Blindaje", "Corazza", "Panzerung"),
    ("quick.seed", "Map number", "Número do mapa", "Número de mapa", "Numero della mappa", "Kartennummer"),
    ("quick.seed.help", "Type a number to play the same map as someone else. Empty: a random map.", "Digite um número para jogar o mesmo mapa que outra pessoa. Vazio: mapa aleatório.", "Escribe un número para jugar el mismo mapa que otra persona. Vacío: mapa aleatorio.", "Scrivi un numero per giocare la stessa mappa di un altro. Vuoto: mappa casuale.", "Tippe eine Zahl ein, um dieselbe Karte wie jemand anderes zu spielen. Leer: Zufallskarte."),
    ("quick.help", "Quick missions do not change the campaign.", "Missões rápidas não alteram a campanha.", "Las misiones rápidas no cambian la campaña.", "Le missioni veloci non cambiano la campagna.", "Schnelle Einsätze ändern die Kampagne nicht."),
    ("quick.briefing", "A new field, checked by the solver: there is a route that needs no guessing.", "Um campo novo, verificado pelo solucionador: existe uma rota que não exige chute.", "Un campo nuevo, comprobado por el solucionador: hay una ruta que no exige adivinar.", "Un campo nuovo, verificato dal risolutore: esiste una via che non richiede di indovinare.", "Ein neues Feld, vom Löser geprüft: Es gibt einen Weg ganz ohne Raten."),
    ("quick.back", "Back", "Voltar", "Volver", "Indietro", "Zurück"),

    // Bar above the board: short labels.
    ("hud.scans", "SCANNER", "SCANNER", "ESCÁNER", "SCANNER", "SCANNER"),
    ("hud.armor", "ARMOR", "BLINDAGEM", "BLINDAJE", "CORAZZA", "PANZERUNG"),
    ("hud.mines", "MINES LEFT", "MINAS", "MINAS", "MINE", "MINEN"),
    ("hud.checkpoints", "CHECKPOINTS", "CONTROLES", "CONTROLES", "CONTROLLI", "KONTROLLEN"),
    ("hud.steps", "STEPS", "PASSOS", "PASOS", "PASSI", "SCHRITTE"),
    ("hud.rations", "STEPS LEFT", "RESTAM", "QUEDAN", "RIMASTI", "ÜBRIG"),

    // Messages during a mission.
    ("say.mineFound", "Mine located.", "Mina localizada.", "Mina localizada.", "Mina localizzata.", "Mine geortet."),
    ("say.cracked", "The ground cracked. It will not hold a second time.", "O chão rachou. Não vai aguentar uma segunda vez.", "El suelo se agrietó. No aguantará una segunda vez.", "Il terreno si è crepato. Non reggerà una seconda volta.", "Der Boden ist gerissen. Ein zweites Mal hält er nicht."),
    ("say.chain", "Chain reaction: {0} explosions!", "Reação em cadeia: {0} explosões!", "Reacción en cadena: ¡{0} explosiones!", "Reazione a catena: {0} esplosioni!", "Kettenreaktion: {0} Explosionen!"),
    ("say.armorHit", "Your armor absorbed the blast.", "Sua blindagem absorveu a explosão.", "Tu blindaje absorbió la explosión.", "La corazza ha assorbito l'esplosione.", "Deine Panzerung hat die Explosion abgefangen."),
    ("say.checkpoint", "Checkpoint reached. There is more to visit.", "Ponto de controle alcançado. Ainda há mais.", "Punto de control alcanzado. Aún quedan más.", "Punto di controllo raggiunto. Ce ne sono altri.", "Kontrollpunkt erreicht. Es gibt noch mehr."),
    ("say.checkpointsDone", "All checkpoints reached. Head for the destination.", "Todos os pontos de controle alcançados. Siga para o destino.", "Todos los puntos de control alcanzados. Ve al destino.", "Tutti i punti di controllo raggiunti. Vai alla destinazione.", "Alle Kontrollpunkte erreicht. Auf zum Ziel."),
    ("say.supply", "One more scanner charge.", "Mais uma carga de scanner.", "Una carga más de escáner.", "Una carica in più per lo scanner.", "Eine Scannerladung mehr."),
    ("refused.Blocked", "There is no known way there.", "Não há caminho conhecido até lá.", "No hay camino conocido hasta allí.", "Non c'è una via conosciuta fin lì.", "Dorthin gibt es keinen bekannten Weg."),
    ("refused.Flagged", "There is a flag there. Remove it first.", "Há uma bandeira ali. Tire-a primeiro.", "Hay una bandera ahí. Quítala primero.", "Lì c'è una bandiera. Prima toglila.", "Dort steht eine Flagge. Entferne sie zuerst."),
    ("refused.KnownMine", "The scanner found a mine there.", "O scanner achou uma mina ali.", "El escáner encontró una mina ahí.", "Lo scanner ha trovato una mina lì.", "Der Scanner hat dort eine Mine gefunden."),
    ("refused.NoScans", "No scanner charges left.", "As cargas do scanner acabaram.", "No quedan cargas de escáner.", "Le cariche dello scanner sono finite.", "Keine Scannerladungen mehr."),
    ("refused.OutOfRange", "Out of the scanner's range.", "Fora do alcance do scanner.", "Fuera del alcance del escáner.", "Fuori dalla portata dello scanner.", "Außerhalb der Reichweite des Scanners."),
    ("refused.NothingToDo", "There is nothing to find out there.", "Não há nada a descobrir ali.", "No hay nada que descubrir ahí.", "Non c'è nulla da scoprire lì.", "Dort gibt es nichts herauszufinden."),
    ("refused.CheckpointsLeft", "Visit the checkpoints before the destination.", "Visite os pontos de controle antes do destino.", "Visita los puntos de control antes del destino.", "Visita i punti di controllo prima della destinazione.", "Besuche vor dem Ziel die Kontrollpunkte."),

    // Endings.
    ("end.RouteOpened", "Route open", "Rota aberta", "Ruta abierta", "Via aperta", "Weg frei"),
    ("end.RouteOpened.detail", "The way is marked. Whoever comes next can walk without fear.", "O caminho está marcado. Quem vier depois pode andar sem medo.", "El camino está marcado. Quien venga después podrá andar sin miedo.", "La via è segnata. Chi verrà dopo potrà camminare senza paura.", "Der Weg ist markiert. Wer nach dir kommt, kann ohne Angst gehen."),
    ("end.Explosion", "Mission failed", "Missão fracassada", "Misión fallida", "Missione fallita", "Einsatz gescheitert"),
    ("end.Explosion.detail", "The explosion was too close.", "A explosão foi perto demais.", "La explosión fue demasiado cerca.", "L'esplosione era troppo vicina.", "Die Explosion war zu nah."),
    ("end.NoRoute", "No way through", "Sem passagem", "Sin paso", "Nessun passaggio", "Kein Durchkommen"),
    ("end.NoRoute.detail", "Craters, ruins, cracks and mines closed every route to what was left to visit.", "Crateras, ruínas, rachaduras e minas fecharam todas as rotas até o que faltava visitar.", "Cráteres, ruinas, grietas y minas cerraron todas las rutas hacia lo que faltaba visitar.", "Crateri, rovine, crepe e mine hanno chiuso ogni via verso ciò che restava da visitare.", "Krater, Ruinen, Risse und Minen haben jeden Weg zu den übrigen Zielen versperrt."),
    ("end.OutOfRations", "Out of rations", "Sem rações", "Sin raciones", "Razioni finite", "Keine Rationen"),
    ("end.OutOfRations.detail", "The food ran out before the destination. Shorter detours next time.", "A comida acabou antes do destino. Da próxima vez, desvios mais curtos.", "La comida se acabó antes del destino. La próxima vez, rodeos más cortos.", "Il cibo è finito prima della destinazione. La prossima volta, deviazioni più brevi.", "Das Essen ging vor dem Ziel aus. Nächstes Mal kürzere Umwege."),
    ("end.campaign", "The valley is open. The first families are already on the road you marked. Thank you, operator.", "O vale está aberto. As primeiras famílias já estão na estrada que você marcou. Obrigado, operador.", "El valle está abierto. Las primeras familias ya recorren el camino que marcaste. Gracias, operador.", "La valle è aperta. Le prime famiglie sono già sulla strada che hai segnato. Grazie, operatore.", "Das Tal ist offen. Die ersten Familien sind schon auf dem Weg, den du markiert hast. Danke."),

    // Result screen.
    ("result.star.arrival", "Arrived", "Chegou", "Llegada", "Arrivo", "Angekommen"),
    ("result.star.route", "Short route", "Rota curta", "Ruta corta", "Via breve", "Kurzer Weg"),
    ("result.star.thrift", "Few scans", "Econômico", "Pocos escaneos", "Poche scansioni", "Wenige Scans"),
    ("result.steps", "Steps: {0} (star: up to {1})", "Passos: {0} (estrela: até {1})", "Pasos: {0} (estrella: hasta {1})", "Passi: {0} (stella: fino a {1})", "Schritte: {0} (Stern: bis {1})"),
    ("result.scans", "Scans: {0} (star: up to {1})", "Varreduras: {0} (estrela: até {1})", "Escaneos: {0} (estrella: hasta {1})", "Scansioni: {0} (stella: fino a {1})", "Scans: {0} (Stern: bis {1})"),
    ("result.hits", "Blasts absorbed by the armor: {0}", "Explosões absorvidas pela blindagem: {0}", "Explosiones absorbidas por el blindaje: {0}", "Esplosioni assorbite dalla corazza: {0}", "Von der Panzerung abgefangen: {0}"),
    ("result.newBest", "Shortest route so far!", "Rota mais curta até agora!", "¡La ruta más corta hasta ahora!", "La via più breve finora!", "Bisher kürzester Weg!"),
    ("result.unlocked", "Unlocked: {0}", "Liberada: {0}", "Desbloqueada: {0}", "Sbloccata: {0}", "Freigeschaltet: {0}"),
    ("result.next", "Next: {0}", "Próxima: {0}", "Siguiente: {0}", "Prossima: {0}", "Weiter: {0}"),
    ("result.retry", "Try again", "Tentar de novo", "Intentar otra vez", "Riprova", "Nochmal versuchen"),
    ("result.newMap", "New map", "Novo mapa", "Mapa nuevo", "Nuova mappa", "Neue Karte"),
    ("result.back", "Back", "Voltar", "Volver", "Indietro", "Zurück"),
};

var root = args.Length > 0 ? args[0] : Directory.GetCurrentDirectory();
var folder = Path.Combine(root, "src", "MinezonePathfinder", "Content", "Lang");
Directory.CreateDirectory(folder);

var seen = new HashSet<string>();
foreach (var entry in texts)
{
    if (!seen.Add(entry.Key))
    {
        throw new InvalidOperationException($"Duplicate key: {entry.Key}");
    }
}

// Keep accents readable in the files instead of \u00e9 escapes.
var options = new JsonSerializerOptions { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
for (var language = 0; language < codes.Length; language++)
{
    var table = new Dictionary<string, string>();
    foreach (var entry in texts)
    {
        table[entry.Key] = language switch
        {
            0 => entry.En,
            1 => entry.Pt,
            2 => entry.Es,
            3 => entry.It,
            _ => entry.De,
        };
    }

    var path = Path.Combine(folder, $"{codes[language]}.json");
    File.WriteAllText(path, JsonSerializer.Serialize(table, options) + "\n");
    Console.WriteLine($"{path}: {table.Count} texts");
}
