| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 5. Áudio: sons e música sem arquivos de áudio

Todo som é **sintetizado em código** quando o jogo começa e entregue ao MonoGame como um
`SoundEffect`.

## Como um som é feito

`ToneGenerator` escreve uma lista de números (*amostras*), 44.100 por segundo:

1. **Oscilador:** uma onda *quadrada* zumbe, uma *triangular* é suave, e o *ruído* são valores
   aleatórios, para passos e explosões.
2. **Deslize de tom:** de uma frequência inicial a uma final. Subir soa como boa notícia; descer,
   como perda.
3. **Envelope:** uma subida de 4 ms evita cliques; depois, uma queda linear.
4. **PCM de 16 bits:** cada amostra vira um número entre -32768 e 32767.

**Como o ruído ganha tom:** cada valor aleatório é mantido por um ciclo da frequência. A 1500 Hz
ele muda 1500 vezes por segundo e chia; a 120 Hz, ronca. A explosão desliza de um ao outro em
0,75 s: `44100 x 0.75 = 33075` amostras. Os números aleatórios têm semente fixa, então o som é o
mesmo em toda execução.

## Os sons de uma missão

| Som | Receita | Sensação |
|---|---|---|
| `Step` | Ruído, 50 ms | Botas na terra; baixo, porque se repete |
| `OpenArea` | Triangular, 392 → 523 Hz | O chão se abre |
| `Scan` / `MineFound` | Triangular subindo / quadrada constante | Livre / perigo |
| `Crack` | Ruído, 2600 → 500 Hz | Chão cedendo |
| `Explosion` | Ruído, 1500 → 120 Hz, 0,75 s | Uma por cadeia; mais grave com mais de 3 explosões |
| `Checkpoint`, `Supply` | Triangular, uma oitava acima | Boa notícia |
| `Refused` | Triangular, 220 → 175 Hz | Um "não" discreto |
| `Won`, `Lost` | Subida longa, descida longa | O fim |

## A música

`Audio/Music/MenuTheme.cs` é a partitura: 16 compassos a 84 BPM em lá menor, lenta e vigilante.
Dois bumbos próximos e uma pausa formam uma batida de coração. `SongRenderer` transforma as notas
em amostras.

| Regra | Por quê | Verificada por |
|---|---|---|
| Melodia só em A C D E G (lá menor pentatônica) | Nenhuma nota conflitante | `MusicTests` |
| Nada acima de G5 (784 Hz) | Sons agudos cansam o ouvido | `MusicTests` |
| Ciclo completo de 64 tempos, com as notas dentro dele | O ciclo nunca tropeça | `MusicTests` |
| Timbres suaves, filtro passa-baixa, uma seção sem bateria | O ouvido descansa | — |

`MusicService` a toca nos menus e na pausa, e a silencia durante as missões: pensar pede silêncio.

Anterior: [4. Campanha e balanceamento](../04-campaign-and-balance/README.pt-BR.md) · Voltar ao [README](../../README.pt-BR.md)
