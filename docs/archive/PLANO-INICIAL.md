> **Arquivado.** Este é o plano da criação do fork. As fases 0 a 5 estão concluídas (v1.0.0). O plano vivo é docs/PLANO-PEDIDOS.md.

# Plano: fork próprio do Jellio++ (renomear, manter o PR #41, trazer o melhor dos outros)

## O que é este projeto

Jellio é um plugin do Jellyfin 12. Ele faz o Stremio enxergar a biblioteca do Jellyfin como um addon.
Existem quatro forks em cadeia, cada um sobre o anterior:

| Plugin | Autor | Base | Estado |
|---|---|---|---|
| Jellio | Vanchaxy | original | parado |
| Jellio+ | InfiniteAvenger | Jellio | parado, só Jellyfin 10.11 |
| Jellio++ | wujekbogdan | Jellio+ | ativo, v1.8.1, Jellyfin 12 |
| Jellio+++ | hexSB | Jellio++ v1.7 | ativo, v1.9.6.0 |
| Jellio Direct | CXZP | Jellio+++ antigo | temporário, v1.2.0.0 |

Este repositório é o fork do Jellio++ em `PatrikGuerra/jellio-max`.
O branch `feat/original-file-stream` é o PR #41 enviado ao upstream. Ele cria a opção
"Original file stream": uma entrada com o arquivo original, com todas as faixas de áudio e legenda.

## Objetivo

Ter um plugin próprio, com nome e identidade próprios, que:

1. contém o PR #41;
2. recebe os melhores recursos do Jellio+++ e do Jellio Direct;
3. pode ser instalado ao lado do Jellio++ oficial sem conflito;
4. continua fácil de atualizar com o upstream.

## Decisões já tomadas

| Decisão | Escolha | Motivo |
|---|---|---|
| Código e nomes | inglês | regra do projeto |
| Namespace C# (`Jellyfin.Plugin.Jellio`) | **não muda** | muda só a identidade, para o merge com o upstream continuar barato |
| Branch do PR #41 | **não mexe** | o PR no upstream precisa ficar limpo |
| Branch do produto | `main` do fork passa a ser o produto | o upstream fica no remote `upstream` |
| Recursos dos outros forks | reescritos, não copiados com cherry-pick | eles divergiram do ++ na 1.7; cherry-pick dá conflito em todo arquivo |
| Licença | GPL v3, igual ao upstream | dar crédito de cada recurso no README |

## Pendência para o dono decidir

**Nome do plugin.** "Jellio Direct" já é do CXZP. Proposta: **Jellio Max** (slug `jelliomax`).
Troque o nome abaixo se quiser outro. Tudo no plano usa `<NAME>` e `<slug>`.

## Fase 0: base segura

- [ ] `git fetch upstream` e conferir que `main` do fork está igual ao `upstream/main`.
- [ ] Rodar `dotnet test` e, em `jellio-web`, `npm ci && npm test && npm run build`.
- [ ] Anotar o resultado como linha de base (esperado: 91 testes .NET e 35 testes web passam).
- [ ] Criar a branch `product/base` a partir de `main`.

## Fase 1: renomear

Identidade que muda (todos os pontos achados com `git grep -i "jelliopp|jellio++|e874be83"`):

| O que | Onde | Novo valor |
|---|---|---|
| Nome e descrição | `jprm.yaml`, `Plugin.cs` | `<NAME>` |
| GUID do plugin | `jprm.yaml`, `Plugin.cs` | **GUID novo** (senão sobrescreve o Jellio++) |
| `owner` | `jprm.yaml` | `PatrikGuerra` |
| Rotas `/jelliopp/...` | controllers (`AddonController`, `AuthController`, `SubtitleController`, `RequestController`, `WebController`), `Web/*.html` | `/<slug>/...` |
| ID do addon no Stremio | `AddonController.cs` | `<slug>` único |
| Base da UI | `jellio-web/vite.config.ts`, `index.html`, `src/lib/utils.ts`, `src/services/authHeaders.ts`, `useConfigStorage.ts`, `App.tsx` | `/<slug>/` |
| Textos | `header.tsx`, `faq.tsx`, `logsViewer.tsx`, `mocks/handlers.ts` | `<NAME>` |
| Testes que citam o nome | `*Tests.cs`, `*.spec.ts(x)` | ajustar junto |
| README | `README.md` | nome, instalação, créditos, URL do manifesto |
| Manifesto do repositório | `release.yml` | aponta para `PatrikGuerra/jellio-max`, branch `metadata` |

Feito quando:

- [ ] `git grep -i "jelliopp"` não acha nada fora de créditos no README.
- [ ] Os testes passam.
- [ ] O plugin instala no Jellyfin ao lado do Jellio++ oficial. Os dois aparecem, cada um com a sua página.
- [ ] Atenção: instalar os dois addons no Stremio duplica catálogos e streams. Avisar no README.

## Fase 2: trazer o PR #41

- [ ] Na `product/base`: `git merge --no-ff feat/original-file-stream`.
- [ ] Rodar os testes. O PR traz `OriginalFileStreamQuery`, o campo `OriginalFileStreamEnabled`
      e o checkbox na UI.
- [ ] Se o upstream aceitar o PR com mudanças, refazer o merge a partir da versão final.
- [ ] Não renomear nada dentro do branch do PR.

## Fase 3: recursos novos, em ordem

Cada item é uma branch própria a partir da `product/base`, com testes, e entra por PR no próprio fork.
Os recursos são reescritos em cima do código do ++ (que tem `Streams/`, `Subtitles/` e `Catalogs/` separados).

| # | Recurso | Origem | Esforço | Observação |
|---|---|---|---|---|
| 3.1 | Entrega do stream: "Direct + HLS", "Só Direct", "Só HLS" | Direct | pequeno | troca o checkbox do PR #41 por uma lista. O padrão deve manter o comportamento do PR |
| 3.2 | Resolução máxima do HLS (4K, 1440p, 1080p, 720p) | Direct | pequeno | vai em `HlsStreamQuery`; piso de bitrate de 2 Mbps |
| 3.3 | Modos de transcodificação de vídeo e de áudio (Adaptive, Force, No) e bitrate máximo | +++ / Direct | médio | `HlsStreamQuery` e `DeclaredCodecs`. Não copiar o ajuste feito para o projetor Hisense; deixar o Adaptive atual do ++ como padrão |
| 3.4 | Logos, fundos e descrição em texto simples no catálogo | Direct | pequeno | `MetaDto` e `AddonController` |
| 3.5 | Status do Jellyseerr (pedido, baixando, disponível) e bloqueio de pedido repetido | +++ 1.8 e 1.9.6 | médio | `RequestController`; cache de 24 h do ID do TMDB |
| 3.6 | Episódio com numeração diferente do IMDb (especiais, OVAs) e opção "Episode list" | Direct | médio | `Library/ItemResolver`; achar por nome ou data de exibição |
| 3.7 | Tela de configuração nova (seções na lateral) | Direct | grande | só depois de tudo; muda muitos arquivos de `jellio-web` |

Já existe no ++ e não precisa de trabalho: faixas de áudio separadas, HLS, hash do OpenSubtitles,
URL pública, legendas do Jellyfin, ordem por biblioteca, fMP4 para AV1/Opus/FLAC, visualizador de logs.

Fora do plano, de propósito:

- AV1 4K convertido para H.264 por padrão (ajuste de um aparelho específico). Pode virar opção depois.
- Qualquer coisa de rede remota (túnel, HTTPS). Isso fica no `pi-stremio-media`.

## Fase 4: verificação

Para cada fase e cada item da fase 3:

- [ ] `dotnet test` e `npm test`, `npm run lint`, `npm run build` em `jellio-web`.
- [ ] Teste com `docker compose up -d` (Jellyfin + Stremio locais) e arquivo com 2 áudios em `media/`.
- [ ] Teste no Jellyfin 12.4 do Orange Pi, com resposta 206 à requisição de faixa e `ffprobe` vendo as duas faixas.
- [ ] Teste no Stremio 5 do Windows: a entrada Direct toca, troca de áudio e busca no vídeo.

## Fase 5: publicar o fork

- [ ] Ajustar `release.yml` para criar release e gerar a branch `metadata` no fork.
- [ ] Etiquetar `v1.0.0` do `<NAME>`.
- [ ] Instalar pelo repositório de plugins do Jellyfin com a URL do manifesto do fork.
- [ ] Reinstalar o addon no Stremio (o ID mudou).

## Como manter em dia com o upstream

1. `git fetch upstream` toda semana.
2. `git merge upstream/main` na `product/base`. Como o namespace não mudou, os conflitos ficam só nos pontos da fase 1.
3. Se o upstream aceitar direct play (issue #14 deles) ou o PR #41, tirar o código duplicado do fork.

## Riscos

| Risco | O que fazer |
|---|---|
| Conflito de GUID ou rota com o Jellio++ oficial | GUID e `<slug>` novos; teste de instalação lado a lado |
| Merge do upstream fica caro depois do renome | renome só de identidade, nunca de namespace |
| O +++ e o Direct mudam rápido | portar recurso por recurso, com teste; não depender do código deles |
| Jellyfin 12 muda API | travar `targetAbi` e testar a cada versão menor |
| Duplicação de catálogo no Stremio | aviso no README e na FAQ da tela de configuração |

## Ordem de trabalho resumida

Fase 0 -> 1 -> 2 -> 3.1 -> 3.2 -> 3.4 -> 3.3 -> 3.5 -> 3.6 -> 3.7 -> 5.
A fase 4 roda a cada passo.
