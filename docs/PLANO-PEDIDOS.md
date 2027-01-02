# Plano: atender os PRs e pedidos abertos do upstream

Fonte: PRs e issues abertos em [wujekbogdan/jellio-plus-plus](https://github.com/wujekbogdan/jellio-plus-plus), lidos em 2026-12-27.
Este plano diz o que falta no Jellio Max para cobrir cada pedido.

**Atualizado em 2026-12-28.** Versão atual: [v1.2.0](https://github.com/PatrikGuerra/jellio-max/releases/tag/v1.2.0). Feitos: itens 1, 2, 3 e 5. Faltam: itens 4, 6 e 7.

## Estado hoje

| Pedido | Situação no Jellio Max |
|---|---|
| PR #41 arquivo original | feito (v1.0.0) |
| Issue #12 transcodifica o que a TV toca | feito: arquivo original e "Never transcode". Não testado com Dolby Vision. |
| Issue #38 lista de episódios do Jellyfin | feito (v1.1.0): opção "Episode list" e arquivo com 2 episódios. O arquivo com 2 episódios só tem teste unitário, não foi testado com um arquivo real. |
| PR #21 e PR #17 direct play | feito em parte: é opção, não é o padrão. Depende do item 7. |
| PR #14 HDR e descrição do direct play | feito em parte (v1.1.0): descrição com codec, resolução, HDR e bitrate, e log por fonte. Falta o aviso "(SDR)" nas entradas HLS. |
| Issue #16 Nuvio TV | não testado (item 7) |
| Issue #36 legendas `mov_text` | feito (v1.2.0): conversão de `mov_text`, idiomas preferidos e limite. Só testei no Pi com arquivo de teste. |
| Issue #40 tela em branco com biblioteca mista | feito (v1.2.0): a tela aceita biblioteca sem tipo e o manifesto dá 2 catálogos. |
| Issue #39 um stream só / áudio preferido | falta (item 4) |
| Issue #35 perfil do Radarr/Sonarr | falta (item 6) |

## Divulgação

Comentários já postados nas issues do upstream, em inglês e sem pressão, dizendo o que o Jellio Max tem e o que não foi testado:

| Issue | Comentário |
|---|---|
| [#38](https://github.com/wujekbogdan/jellio-plus-plus/issues/38) | [comentário](https://github.com/wujekbogdan/jellio-plus-plus/issues/38#issuecomment-8297350195): Episode list, arquivo com 2 episódios |
| [#12](https://github.com/wujekbogdan/jellio-plus-plus/issues/12) | [comentário](https://github.com/wujekbogdan/jellio-plus-plus/issues/12#issuecomment-8297350481): entrada do arquivo original e sua descrição |

Regra para os próximos: comentar só depois de existir uma release com o recurso, dizer o que foi testado e o que não foi, e oferecer mandar como PR para o Jellio++. Ainda sem comentário: #36 (legendas) e #40 (biblioteca mista), que saíram na v1.2.0. Quando o item 4 (#39) sair, comentar nela também.

## Ordem de trabalho

Uma branch por item, cada uma sobre a anterior, com testes. Mesma regra da fase 3 do `docs/archive/PLANO-INICIAL.md`.

| # | Item | Esforço | Situação |
|---|---|---|---|
| 1 | Legendas: `mov_text` e legendas preferidas (#36) | médio | **feito na v1.2.0.** Regra final: havendo idioma preferido, só as faixas dele são oferecidas; sem nenhuma, vale "oferecer todas" ou "nenhuma". |
| 2 | Biblioteca mista (#40) | médio | **feito na v1.2.0.** Os dois catálogos usam o mesmo ID com tipos diferentes, então nenhuma URL antiga mudou. |
| 3 | Arquivo com 2 episódios (#38) | pequeno | **feito na v1.1.0.** A lista do modo Jellyfin continua com 1 linha por arquivo. |
| 4 | Menos streams / áudio preferido (#39) | médio | **falta.** Vem depois do item 1. |
| 5 | Descrição e HDR no arquivo original (#14) | pequeno | **feito na v1.1.0**, sem o sufixo "(SDR)" nas entradas HLS: não consegui provar quando o Jellyfin converte o HDR. |
| 6 | Perfil do Radarr/Sonarr pelo Jellyseerr (#35) | grande | **falta.** Risco: depende da API do Jellyseerr, e não há um no Pi. |
| 7 | Testes de player e `notWebReady` (#16, #21, #17) | médio | **falta.** Decide o padrão. |

O item 4 usa os apelidos de idioma do item 1, então vem depois dele. O item 7 deve vir antes de mexer no padrão de entrega. Os itens 1, 2 e 7 são independentes entre si.

## Próximo passo sugerido

1. Item 7 (testes de player), porque é só teste e decide se o padrão muda. Precisa de você na frente do Stremio.
2. Item 4 (um stream só / áudio preferido), que reaproveita os apelidos de idioma do item 1.
3. Item 6 (perfil do Radarr/Sonarr), só depois de ter um Jellyseerr para testar.
## 1. Legendas: `mov_text` e legendas preferidas (#36)

### Como funciona hoje

1. O Stremio pergunta ao addon quais legendas existem para o vídeo.
2. `Subtitles/EmbeddedTextSubtitles.cs` lista as faixas de texto do arquivo. `Subtitles/SubtitleFormats.cs` diz em que formato entregar cada uma.
3. Para cada faixa aceita, o plugin monta a URL do Jellyfin `/Videos/{id}/{fonte}/Subtitles/{faixa}/0/Stream.srt`, e o Stremio baixa por ela.

### Problema

`SubtitleFormats.ToDeliver` só entrega `subrip`/`srt`, `webvtt`/`vtt`, `ass` e `ssa`. Uma faixa `mov_text` (legenda de MP4) cai em `_ => null` e some. O exemplo da issue é um filme com 41 faixas `mov_text`, e o plugin devolve `{"subtitles":[]}`.

### Mudança 1: aceitar `mov_text`

- Mapear `mov_text` para `SubtitleFormat.Srt`. O Jellyfin converte sozinho quando a URL pede `Stream.srt`. O autor da issue já testou isso à mão.
- Uma opção liga e desliga essa conversão (ver as configurações).

### Mudança 2: legendas preferidas

O `mov_text` é o caso extremo, mas qualquer arquivo com muitas legendas enche a lista do Stremio. Um filtro por idioma resolve as duas coisas: a lista fica curta e poucas conversões lentas acontecem.

**Configurações novas** (tela: seção **Streams**, bloco "Legendas"):

| Configuração | Tipo | Padrão |
|---|---|---|
| Converter legendas de MP4 (`mov_text`) | ligado/desligado | ligado |
| Idiomas de legenda preferidos | lista de códigos (`por`, `eng`...) | vazia (todos) |
| Se nenhum idioma combinar | mostrar todas / mostrar nenhuma | mostrar todas |
| Máximo de legendas por vídeo | número | 0 (sem limite) |

Com a lista vazia nada muda para quem já usa.

**Regras:**
- Vale para todos os codecs, não só `mov_text`.
- A ordem da lista de idiomas é a ordem das legendas no Stremio. Os idiomas preferidos vêm primeiro, na ordem digitada. O resto vem depois, se "mostrar todas" estiver valendo.
- O limite máximo corta depois da ordenação.
- O campo é separado do idioma de áudio do item 4. Quem vê em inglês com legenda em português tem idiomas diferentes.

**Códigos de idioma:**
- O Jellyfin e o Stremio usam ISO de 3 letras (`por`, `eng`).
- `Subtitles/SubtitleLanguages.cs` hoje só devolve o código da faixa, ou `und`. Não há apelidos.
- Criar um apelido simples: `pt`, `pt-BR` e `por` valem o mesmo, e `en` e `eng` também. A lista pequena fica num só lugar, e o item 4 usa o mesmo.

**Onde muda no código:**
- `Configuration/PluginConfiguration.cs`, `Models/ConfigResponse.cs`, `Models/SaveConfigRequest.cs` e a tela (`jellio-web`, um campo novo). Mesmo caminho dos itens da fase 3.
- O filtro e a ordem entram onde `SubtitleSelection.cs` e `TrackRanks.cs` escolhem as faixas.

### Testes

- **Unitários:**
  - `mov_text` devolve SRT, e um codec desconhecido continua sem entrega.
  - Filtro por idioma, ordem, limite máximo.
  - "Nenhum idioma combina" com as duas opções.
  - Os apelidos `pt`, `pt-BR` e `por`.
- **Web:** `serverConfig.spec.ts` com os 4 campos novos e seus padrões.
- **Real, no Pi:** um MP4 com `mov_text`.
  1. Com a lista vazia: devolve todas as faixas.
  2. Com `por,eng`: a lista cai para poucas, com `por` primeiro.
  3. Medir o tempo da 1ª e da 2ª chamada da URL de uma legenda.
  4. Abrir no Stremio e escolher a legenda.

### Riscos

- **Tempo da primeira conversão:** o Jellyfin lê o arquivo inteiro para tirar a faixa. Na issue, um MP4 de 2160p levou 44 s na 1ª vez e foi rápido depois. O Stremio pode desistir antes. Só medindo no Pi se sabe. Se for lento, o limite máximo e os idiomas preferidos reduzem o problema, mas não o eliminam.
- **Código de idioma errado:** um idioma mal digitado deixaria a lista vazia. Por isso o padrão de "nenhum combina" é mostrar todas, e a tela lista os códigos aceitos.
- **Legenda de imagem (PGS, VobSub):** o Jellyfin só converte texto. Essas ficam só no arquivo original, pelo player.
- **`mov_text` com estilo:** vira SRT simples.

## 2. Biblioteca mista (#40)

- **Problema:** dois pontos excluem a biblioteca mista.
  - Servidor: `Helpers/LibraryHelper.cs` só aceita `tvshows` e `movies`. Uma biblioteca mista tem `CollectionType` vazio.
  - Tela: `jellio-web/src/services/backendService.ts` exige `CollectionType: z.string()`. Com valor vazio o parser falha e a tela fica em branco.
- **Mudança:**
  1. Tela: aceitar `CollectionType` nulo (`z.string().nullish()`) e mostrar "Mixed".
  2. Servidor: incluir pastas sem tipo. No manifesto, uma biblioteca mista gera **2 catálogos** (filmes e séries) sobre a mesma pasta.
  3. No catálogo, filtrar por `IncludeItemTypes` (`Movie` ou `Series`) em vez de pelo tipo da pasta.
  4. Ordem de catálogo: vale para os dois catálogos da mesma biblioteca.
- **Teste:** unitário do manifesto com biblioteca mista. Real: criar uma biblioteca mista no Pi e abrir a tela.
- **Risco:** o `GUID` do catálogo hoje é o da biblioteca. Dois catálogos com o mesmo GUID precisam de sufixo (`:movie`, `:series`) e isso muda as rotas. Testar a URL antiga de quem já instalou.

## 3. Arquivo com 2 episódios (#38)

- **Problema:** `Library/ItemResolver.cs` acha o episódio por `IndexNumber == N`. Um arquivo "Episódios 2-3" tem `IndexNumber=2` e `IndexNumberEnd=3`, então o episódio 3 não é achado.
- **Mudança:** buscar por temporada, e filtrar na memória `IndexNumber <= N <= (IndexNumberEnd ?? IndexNumber)`.
  No modo "Episode list = Jellyfin", o `meta` deve listar os dois números apontando para o mesmo arquivo.
- **Teste:** unitário do filtro. Real: juntar 2 episódios de teste no Pi.
- **Risco:** a duração do vídeo fica o dobro do episódio. O Stremio marca como assistido o episódio que pediu, não os dois.

## 4. Menos streams e áudio preferido (#39)

- **Problema:** hoje há uma entrada por faixa de áudio (`Streams/AudioTrackSelection.cs`). Clientes como o AIOStreams mostram todas.
- **Mudança:** nova opção "Entradas por fonte":
  - Uma por faixa de áudio (padrão de hoje).
  - Só as faixas dos idiomas preferidos. Se nenhuma combinar, cai para a faixa padrão do arquivo.
  - Uma só, com a faixa padrão.
- **Config:** `AudioEntries` (enum) e `PreferredAudioLanguages` (lista de códigos ISO, como `eng`, `por`). Campo de texto na seção **Streams**, ao lado do bloco "Legendas" do item 1.
- **Reaproveita o item 1:** os apelidos de idioma (`pt`, `pt-BR`, `por`) e o tratamento de lista vazia e de "nenhum combina" ficam no mesmo código. O item 1 deve vir antes.
- **Teste:** unitário em `AudioTrackSelection` com 4 faixas (o caso da issue).
- **Risco:** o arquivo original (PR #41) não é afetado, ele já é um só.

## 5. Descrição e HDR no arquivo original (#14)

- **Problema:** a entrada do arquivo original diz só "Original file · all audio and subtitle tracks". No PR #14, ela mostra codec, resolução, bitrate, HDR e áudio.
- **Mudança:** criar `StreamLabelFormatter` (o nome vem do PR #14, o código será nosso) que monta a descrição, por exemplo `HEVC · 2160p · HDR10 · 45 Mbps · TrueHD 7.1`.
  Para fontes HDR, a entrada HLS ganha o sufixo "(SDR)" para ninguém tocar sem querer.
  Log por fonte: codec e faixa de HDR (como no PR #14).
- **Teste:** unitário com fontes H.264 SDR, HEVC HDR10 e Dolby Vision.
- **Risco:** o `Stream.description` aceita várias linhas no Stremio, mas alguns clientes cortam. Manter a 1ª linha curta.

## 6. Perfil do Radarr/Sonarr pelo Jellyseerr (#35)

- **Problema:** o pedido ao Jellyseerr não manda perfil, então vale o padrão do servidor. Quem tem perfis de 1080p e de 4K não escolhe.
- **Mudança:**
  1. Tela, seção **Jellyseerr**: botão "Buscar perfis". O servidor chama `GET /api/v1/settings/radarr` e `/sonarr` no Jellyseerr e devolve servidores e perfis.
  2. Config: um servidor e um perfil por tipo (filme, série), mais a pasta raiz.
  3. `RequestController`: mandar `serverId`, `profileId` e `rootFolder` no `POST /api/v1/request`.
  4. Opcional: duas entradas de pedido, "Pedir em 1080p" e "Pedir em 4K" (o Jellyseerr tem `is4k`).
- **Teste:** unitário do corpo do pedido. Real: só com um Jellyseerr de verdade. **Hoje não há um no Pi.**
- **Risco:** é o item mais incerto. Eu conheço a API de cabeça, então o 1º passo é ler a documentação do Jellyseerr da versão instalada.
  O status do pedido (item 3.5 da fase 3) deve continuar valendo com mais de um servidor.

## 7. Testes de player e o valor de `notWebReady` (#16, #21, #17)

- **Pergunta 1:** o Nuvio TV toca o arquivo original? A issue #16 falhou porque o player não detectou o HLS. A URL direta deve funcionar, mas ninguém testou.
- **Pergunta 2:** com `notWebReady: true` (como está hoje na entrada do arquivo original), o Stremio abre um player externo? O PR #21 diz que sim, e nesse caso as legendas do addon não aparecem.
- **Teste:** uma tabela com 4 linhas.

| Player | Tocou? | Trocou o áudio? | Legenda do addon? |
|---|---|---|---|
| Stremio 5, PC | | | |
| Stremio, Mibox | | | |
| Nuvio TV | | | |
| Stremio Web | | | |

- **Decisão que depende do resultado:**
  - Se `notWebReady: false` funcionar em todos, trocar o valor da entrada do arquivo original.
  - Se só alguns tocarem, deixar como opção.
  - **Padrão de entrega:** hoje é "HLS only". Os PRs #21 e #17 pedem direct play como padrão. Só mudar se os 4 players tocarem. Decisão sua.

## O que não vou fazer

- Trocar o HLS por direct play à força (PR #21 e #17 fazem isso). Muitos aparelhos não tocam o arquivo direto.
- Copiar código dos PRs. Eles têm conflito com o upstream e cada item aqui é reescrito sobre a nossa base.

## Depois de cada item

1. `dotnet test`, `npm test`, `npm run lint`, `npm run build`.
2. Instalar no Pi pelo repositório de plugins e rodar o teste de séries e filmes.
3. Uma release nova (v1.1.0 para o item 1 ao 5, v1.2.0 se o item 6 entrar).
4. Atualizar o README e os prints, se a tela mudou.
