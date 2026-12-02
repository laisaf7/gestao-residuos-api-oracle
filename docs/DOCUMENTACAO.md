# EcoCiclo API (.NET 8 + Oracle) · Documentação técnica

Documentação da API de Gestão de Resíduos e Reciclagem entregue na **Fase 4 do 2º ano da FIAP**
(disciplina de Web Service com ASP.NET Core 8). Para instalar e rodar, veja o [README](../README.md).

**Sumário**

1. [Visão geral e origem](#1-visão-geral-e-origem)
2. [Tecnologias](#2-tecnologias)
3. [Arquitetura (MVVM)](#3-arquitetura-mvvm)
4. [Modelo de dados](#4-modelo-de-dados)
5. [Regras de negócio](#5-regras-de-negócio)
6. [Integração com o ViaCEP](#6-integração-com-o-viacep)
7. [Segurança](#7-segurança)
8. [Padrões da API: paginação, erros e formatos](#8-padrões-da-api-paginação-erros-e-formatos)
9. [Endpoints com exemplos](#9-endpoints-com-exemplos)
10. [Banco de dados e migrações](#10-banco-de-dados-e-migrações)
11. [Configuração e execução](#11-configuração-e-execução)
12. [Testes](#12-testes)
13. [Limitações conhecidas](#13-limitações-conhecidas)

---

## 1. Visão geral e origem

O **EcoCiclo** é um app Android que transforma recicláveis entregues em ecopontos em EcoMoedas,
que o cidadão gasta no comércio do bairro. Esta API cuida dos pontos de coleta, dos descartes,
das coletas, dos alertas, da carteira de EcoMoedas e dos indicadores de sustentabilidade.

**Esta é uma versão derivada.** A API que o app usa em produção é outra:

| | API do app EcoCiclo (produção) | Esta API (entrega da FIAP) |
|---|---|---|
| Repositório | `laisaf7/gestao-residuos-api` | `laisaf7/gestao-residuos-api-oracle` |
| Linguagem | Java 17 + Spring Boot 3 | C# + ASP.NET Core 8 |
| Banco | **PostgreSQL** (Neon) | **Oracle** (Oracle da FIAP ou Oracle XE no Docker) |
| Hospedagem | Render | Local / Docker |
| Migrações | Flyway | Entity Framework Core Migrations |

O motivo de existirem duas versões:

- **Para publicar o app**, o banco precisa ser **PostgreSQL**: é o banco disponível na hospedagem
  gratuita usada (Render + Neon).
- **Para esta entrega da Fase 4 do 2º ano**, a FIAP pede **.NET 8** e o **banco Oracle da FIAP**
  (ou SQL Server), com migrações.

Por isso, em novembro de 2026, a API do app foi copiada para este repositório, migrada de PostgreSQL
para Oracle e reescrita em ASP.NET Core 8. As regras de negócio são as mesmas do app. Os dados de
exemplo também são os mesmos, e os usuários de teste continuam com os mesmos logins e senhas.
O código Java foi removido daqui em dezembro de 2026 e continua no histórico do git.
Recursos do app que não fazem parte do escopo desta entrega, como artigos de reaproveitamento e a
loja do artesão, não foram portados.

As regras de descarte e de coleta vieram de triggers PL/SQL de uma fase anterior do projeto
(referência em [`triggers_fase_anterior_referencia.sql`](triggers_fase_anterior_referencia.sql)).
Nesta versão, elas estão nos services em C#.

## 2. Tecnologias

| Tecnologia | Para quê |
|---|---|
| .NET 8 / ASP.NET Core Web API | Controllers, injeção de dependência, pipeline HTTP |
| Entity Framework Core 8 + `Oracle.EntityFrameworkCore` | ORM e migrações. O SQL gerado é compatível com Oracle 19c (versão do Oracle da FIAP) |
| `Microsoft.AspNetCore.Authentication.JwtBearer` | Autenticação por token JWT |
| BCrypt.Net-Next | Hash das senhas |
| FluentValidation | Validação das requisições |
| `IHttpClientFactory` (HttpClient tipado) | Chamadas ao ViaCEP |
| Swashbuckle | Swagger/OpenAPI em `/swagger`, com o botão **Authorize** para o token |
| xUnit + `Microsoft.AspNetCore.Mvc.Testing` + EF Core InMemory | Testes automatizados sem Oracle |
| Docker (multi-stage) + `gvenzl/oracle-xe` | Execução da API e do banco em containers |

## 3. Arquitetura (MVVM)

```
Cliente (app, Postman, Swagger)
        │  JSON
        ▼
Controllers  ── View: recebem o …Request e devolvem o …ViewModel; sem regra de negócio
        │
        ▼
Services     ── regras de negócio, transações, paginação, integração com o ViaCEP
        │
        ▼
AppDbContext ── EF Core; Models mapeados para as tabelas Oracle
        │
        ▼
Oracle
```

| Pasta | Papel no MVVM | Conteúdo |
|---|---|---|
| `Models/` | **Model** | Entidades (`PontoColeta`, `Descarte`, `Coleta`…) e enums de status |
| `ViewModels/` | **ViewModel** | `…Request` (entrada) e `…ViewModel` (saída). Cada ViewModel traz uma `Projecao` (`Expression<Func<Model, ViewModel>>`) |
| `Controllers/` | **View** | Expõem os ViewModels em JSON. Uma linha por ação, delegando ao service |
| `Services/` | Lógica de negócio | Um service por assunto, mais `Paginacao`, as exceções de domínio e o `TratadorDeExcecoes` |
| `Validators/` | Validação | Um `AbstractValidator` por `…Request` |
| `Data/` | Acesso a dados | `AppDbContext`, migrações e `Seed/DadosExemplo.sql` |

Regras seguidas no código:

- **Nenhum controller recebe ou devolve um Model.** A conversão Model → ViewModel acontece na
  consulta (`.Select(PontoColetaViewModel.Projecao)`), então o Oracle só lê as colunas da resposta.
- **Controllers não acessam o banco**: só chamam services.
- **Erros de negócio são exceções de domínio** (`NaoEncontradoException`, `RegraNegocioException`,
  `AcessoNegadoException`), traduzidas em HTTP num lugar só (`TratadorDeExcecoes`).

## 4. Modelo de dados

9 tabelas, criadas pela migração `Inicial`. Os ids vêm de sequences `SEQ_<TABELA>`. Os enums são
gravados como texto, com `CHECK` limitando os valores. Campos booleanos são `CHAR(1)` com `'S'`/`'N'`.

| Tabela | Guarda | Ligações |
|---|---|---|
| `USUARIO` | Login, hash BCrypt, perfil (`ADMIN`, `USER`, `ARTESAO`) e saldo de EcoMoedas | |
| `TIPO_RESIDUO` | Material (papel, plástico, vidro…), destinação correta e `MOEDAS_POR_KG` | |
| `PONTO_COLETA` | Ecoponto ou ateliê: endereço, CEP, coordenadas, capacidade, ocupação, limite de alerta e status | `TIPO_RESIDUO`; `USUARIO` (artesão dono do ateliê, único) |
| `DESCARTE` | Cada entrega: kg, correto ou não, origem, observação | `PONTO_COLETA`, `TIPO_RESIDUO`, `USUARIO` (opcional) |
| `COLETA` | Coleta de caminhão: solicitação, agendamento, conclusão, kg coletados | `PONTO_COLETA` |
| `NOTIFICACAO` | Alertas: tipo, título, mensagem, prioridade, lida | `PONTO_COLETA`, `COLETA` (opcional) |
| `ENTREGA_QR` | QR da pesagem: código único, kg, quem resgatou e quando, cupom de ateliê, se é demo | `PONTO_COLETA`, `TIPO_RESIDUO`, `USUARIO` |
| `TRANSACAO_MOEDA` | Extrato: `CREDITO`, `VOUCHER`, `TRANSFERENCIA` (e `COMPRA`/`VENDA`, do app) | `USUARIO`, `COMERCIO` |
| `COMERCIO` | Comércios parceiros e o saldo recebido em transferências | |

**Status**

- Ponto: `DISPONIVEL`, `ALERTA`, `CHEIO`, `EM_COLETA`, `INATIVO`
- Coleta: `SOLICITADA`, `AGENDADA`, `EM_ANDAMENTO`, `CONCLUIDA`, `CANCELADA`
- Prioridade da notificação: `BAIXA`, `MEDIA`, `ALTA`

**Restrições e índices que importam**

- Únicos: `TIPO_RESIDUO.NOME`, `USUARIO.USERNAME`, `ENTREGA_QR.CODIGO`, `TRANSACAO_MOEDA.CODIGO_VOUCHER`
  e `PONTO_COLETA.ID_USUARIO_ARTESAO` (um ateliê por artesão).
- `CHECK`: capacidade > 0, ocupação ≥ 0, limite de alerta entre 0 e 100, descarte > 0 kg.
- Índices nas colunas de filtro e ordenação: status do ponto e da coleta, datas de descarte e de
  notificação, e `(ID_USUARIO, DATA_TRANSACAO)` para o extrato.

## 5. Regras de negócio

### 5.1 Descarte (`DescarteService`)

Ao registrar um descarte (`POST /api/descartes`):

1. O ponto precisa existir e estar ativo. Ponto inativo dá **422**.
2. **Tipo do resíduo diferente do tipo do ponto:** o descarte é gravado como incorreto, com a
   destinação correta na observação. Não ocupa o ponto e gera a notificação
   `DESTINACAO_INCORRETA` (prioridade ALTA).
3. **Tipo certo:** soma os kg na ocupação e recalcula:
   - `percentual = quantidade atual × 100 / capacidade` (2 casas decimais)
   - `status = CHEIO` se ≥ 100%, `ALERTA` se ≥ limite de alerta, senão `DISPONIVEL`
4. **Se o descarte fez o percentual cruzar o limite agora** (antes estava abaixo, agora está igual
   ou acima), abre uma coleta `SOLICITADA` e gera a notificação `LIMITE_COLETA` (prioridade ALTA).
   Exceção: ateliê de artesão não recebe caminhão.

Tudo é gravado num único `SaveChanges`, numa transação: ou o descarte, a ocupação, a coleta e a
notificação são gravados juntos, ou nada é gravado.

**Exemplo:** ponto de 100 kg com alerta em 80%. Um descarte de 50 kg leva a 50% (`DISPONIVEL`).
O seguinte, de 35 kg, leva a 85% (`ALERTA`) e abre a coleta automática.

### 5.2 Coleta (`ColetaService`)

- Coleta manual (`POST /api/coletas`): fica `AGENDADA` se tiver data, senão `SOLICITADA`. A data não pode estar no passado.
- **Concluir** (`PUT /api/coletas/{id}` com `"status": "CONCLUIDA"`): registra os kg recolhidos
  (a ocupação atual do ponto), zera o ponto, volta o status para `DISPONIVEL`, grava a data da última
  coleta e gera a notificação `COLETA_CONCLUIDA`.
- Coleta `CONCLUIDA` ou `CANCELADA` não pode ser alterada (**422**).
- `DELETE` cancela a coleta sem apagar o registro. Coleta concluída não pode ser cancelada.

### 5.3 Carteira EcoCiclo (`CarteiraService`)

1. **Gerar o QR da pesagem** (`POST /api/entregas-qr`): o ADMIN gera em qualquer ponto; o ARTESAO,
   só no próprio ateliê (senão **403**). O tipo do resíduo precisa ser o do ponto. A resposta traz o
   código (um GUID) e quantas moedas ele vale.
2. **Resgatar** (`POST /api/carteira/resgates`): o cidadão envia o código.
   - O QR é lido com `SELECT ... FOR UPDATE`. Duas leituras simultâneas não creditam duas vezes,
     e um QR já usado dá **422**.
   - O resgate registra um descarte (regras da seção 5.1) em nome do usuário.
   - `moedas = kg × MOEDAS_POR_KG`, com **+50%** em ateliê, arredondadas em 2 casas.
     Descarte incorreto não credita moedas.
   - Entrega correta em ateliê também libera um cupom de desconto nos produtos daquele ateliê.
   - **Códigos demo** (`ECO-4821`, `ECO-7310`, `ATL-0550`): cada leitura vira uma entrega nova, então
     podem ser usados à vontade, em qualquer conta.
3. **Pagar** (`POST /api/carteira/pagamentos`):
   - `VOUCHER`: debita e gera um código de 12 caracteres, único no banco, para trocar na loja.
   - `TRANSFERENCIA`: debita do usuário e credita no saldo do comércio.
   - Saldo menor que o valor dá **422 "Saldo insuficiente"**. O saldo nunca fica negativo, e o usuário
     é lido com `FOR UPDATE` para dois pagamentos simultâneos não gastarem o mesmo saldo.

### 5.4 Indicadores (`IndicadorService`)

`GET /api/indicadores-sustentabilidade` calcula tudo no banco, com 3 consultas agrupadas
(`GROUP BY` + `COUNT`/`SUM`) e um `COUNT`, sem carregar registros:

| Campo | Cálculo |
|---|---|
| `totalPontosColeta`, `pontosDisponiveis`, `pontosEmAlerta`, `pontosCheios` | Estado atual dos pontos (não usa o período) |
| `totalDescartes`, `descartesCorretos`, `descartesIncorretos` | Descartes do período |
| `taxaDescarteCorretoPercentual` | corretos × 100 / total |
| `totalRecicladoKgAcumulado` | Soma dos kg dos descartes corretos |
| `coletasSolicitadas`, `coletasAbertas`, `coletasConcluidas` | Coletas pedidas no período; abertas = SOLICITADA + AGENDADA + EM_ANDAMENTO |
| `notificacoesNaoLidas` | Notificações não lidas do período |

O período é opcional (`?de=2026-01-01&ate=2026-12-31`) e o dia do `ate` conta inteiro.
Com `de` depois de `ate`, a resposta é **422**.

## 6. Integração com o ViaCEP

Ao criar ou atualizar um ponto de coleta com o **CEP**, mas sem o endereço, o bairro, a cidade ou a UF,
o `ViaCepService` consulta `https://viacep.com.br/ws/{cep}/json/` e preenche **só os campos que faltam**.
O que veio na requisição nunca é sobrescrito. Se todos os campos vierem preenchidos, o ViaCEP nem é chamado.

| Resposta do ViaCEP | O que a API faz |
|---|---|
| Endereço encontrado | Preenche os campos que faltam e salva o ponto (**201**/**200**) |
| CEP com formato válido, mas inexistente (`{"erro": true}`) | Não salva e responde **422** "CEP … nao encontrado" |
| Fora do ar, lento (mais de **5 s**), erro de rede ou resposta inválida | **Salva o ponto sem os campos de endereço que faltavam** e registra um aviso no log |

**Se o ViaCEP estiver fora do ar:**

- O cadastro de pontos continua funcionando. A API não depende do ViaCEP para operar.
- O ponto fica só com o CEP e os campos enviados na requisição. Endereço, bairro, cidade e UF ficam
  vazios (`null`) até alguém completar com um `PUT /api/pontos-coleta/{id}`, informando os campos
  à mão ou reenviando o CEP quando o ViaCEP voltar.
- A requisição pode demorar até 5 s (o timeout) antes de responder.
- O log da API mostra `ViaCEP indisponivel para o CEP …; seguindo sem preencher o endereco`.
- Na coleção do Postman, o teste **"Criar ponto so com o CEP"** falha, porque espera o endereço
  vindo do ViaCEP. Os outros testes não dependem dele.
- Os testes xUnit **não** dependem do ViaCEP: usam um `HttpMessageHandler` falso, inclusive para
  simular o serviço fora do ar.

A decisão de não bloquear o cadastro foi proposital: o endereço é um complemento, e um serviço
externo instável não deve impedir o operador de cadastrar um ecoponto.

## 7. Segurança

- **Login:** `POST /api/auth/login` confere a senha com BCrypt e devolve um JWT HS256, válido por
  60 minutos, com as claims `sub` (username) e `role` (perfil).
- **Tudo exige token**, exceto o login, o `/health` e o Swagger (a `FallbackPolicy` exige usuário autenticado em toda rota sem `[AllowAnonymous]`).
- **Chave do JWT:** vem da variável de ambiente `Jwt__Secret`, com 32 ou mais caracteres; a API não
  sobe sem ela. Em `Development`, sem chave, a API gera uma aleatória a cada subida.
- **Quem é o usuário:** a carteira usa sempre o username do token, nunca um id vindo da requisição,
  então um usuário não acessa a carteira de outro.
- **Senhas e connection string** só em variáveis de ambiente ou `.env` (fora do git), nunca no `appsettings.json`.
- **Docker:** a API roda com um usuário sem privilégios, e as portas só aceitam conexões da própria máquina (`127.0.0.1`).

| Ação | ADMIN | USER | ARTESAO |
|---|:-:|:-:|:-:|
| Ler tipos, pontos, descartes, coletas, notificações, indicadores, comércios | ✅ | ✅ | ✅ |
| Criar/alterar/excluir tipos e pontos; registrar descarte; agendar/concluir/cancelar coleta | ✅ | ❌ 403 | ❌ 403 |
| Gerar QR da pesagem | ✅ qualquer ponto | ❌ 403 | ✅ só no próprio ateliê |
| Carteira: saldo, extrato, resgate, pagamento | ✅ | ✅ | ✅ |
| Marcar notificação como lida | ✅ | ✅ | ✅ |

## 8. Padrões da API: paginação, erros e formatos

### Paginação

Toda listagem aceita `?pagina=1&tamanho=10` (padrão 10, máximo **50**) e responde:

```json
{
  "itens": [ { "id": 7, "nome": "Ecoponto Centro" } ],
  "pagina": 1,
  "tamanho": 10,
  "totalItens": 23,
  "totalPaginas": 3
}
```

A paginação é feita no banco: um `COUNT` mais um `OFFSET … FETCH`, sempre com ordenação estável.
Página menor que 1 ou tamanho acima de 50 dá **400**.

### Erros (`application/problem+json`)

| Status | Quando |
|---|---|
| 400 | Validação (corpo ou parâmetros inválidos). Traz `errors` com a lista por campo |
| 401 | Sem token, token inválido/expirado ou login errado |
| 403 | Perfil sem permissão, ou artesão fora do próprio ateliê |
| 404 | Registro não encontrado |
| 409 | Conflito no banco (ex.: excluir um ponto que já tem descartes) |
| 422 | Regra de negócio (saldo insuficiente, QR já usado, coleta concluída, CEP inexistente…) |
| 500 | Erro inesperado (a mensagem não expõe detalhes internos) |

Exemplo de 400:

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "Dados invalidos",
  "status": 400,
  "detail": "Um ou mais campos estao invalidos. Veja a lista em 'errors'.",
  "instance": "/api/descartes",
  "errors": {
    "quantidadeKg": [ "A quantidade deve ser maior que zero" ]
  },
  "traceId": "00-b092084e…-00"
}
```

Exemplo de 422:

```json
{
  "type": "https://tools.ietf.org/html/rfc4918#section-11.2",
  "title": "Regra de negocio",
  "status": 422,
  "detail": "Saldo insuficiente",
  "instance": "/api/carteira/pagamentos"
}
```

### Formatos

- JSON em camelCase. Enums são texto (`"status": "ALERTA"`).
- Datas no formato ISO 8601 (`"2026-12-02T00:00:00"`). Nos filtros, basta `2026-12-02`.
- Valores em kg e em EcoMoedas são decimais com até 2 casas.

## 9. Endpoints com exemplos

A lista completa de rotas está no [README](../README.md#endpoints) e no Swagger (`/swagger`).
Abaixo, as rotas principais, com exemplos.

### Login

```http
POST /api/auth/login
{ "username": "admin", "password": "admin123" }
```
```json
{ "token": "eyJhbGciOi...", "tipo": "Bearer", "username": "admin", "role": "ADMIN" }
```

### Criar ponto de coleta só com o CEP

```http
POST /api/pontos-coleta
Authorization: Bearer <token ADMIN>
{ "idTipoResiduo": 1, "nome": "Ecoponto Paulista", "cep": "01310-100", "capacidadeKg": 100, "limiteAlertaPercentual": 80 }
```
```json
{
  "id": 8, "idTipoResiduo": 1, "nomeTipoResiduo": "PAPEL", "moedasPorKg": 2,
  "nome": "Ecoponto Paulista", "endereco": "Avenida Paulista", "bairro": "Bela Vista",
  "cidade": "São Paulo", "estado": "SP", "cep": "01310-100",
  "descricao": null, "latitude": null, "longitude": null,
  "capacidadeKg": 100, "quantidadeAtualKg": 0, "percentualOcupacao": 0, "limiteAlertaPercentual": 80,
  "status": "DISPONIVEL", "dataInstalacao": "2026-12-02T00:00:00", "dataUltimaColeta": null,
  "ativo": true, "artesao": false
}
```

Filtros da listagem: `GET /api/pontos-coleta?status=ALERTA&idTipoResiduo=1&pagina=1&tamanho=10`.

### Registrar descarte

```http
POST /api/descartes
Authorization: Bearer <token ADMIN>
{ "idPontoColeta": 8, "idTipoResiduo": 1, "quantidadeKg": 35, "origem": "Balança do ecoponto" }
```
```json
{
  "id": 41, "idPontoColeta": 8, "nomePontoColeta": "Ecoponto Paulista", "idTipoResiduo": 1,
  "nomeTipoResiduo": "PAPEL", "dataDescarte": "2026-12-02T00:00:00", "quantidadeKg": 35,
  "origem": "Balança do ecoponto", "descarteCorreto": true, "observacao": null
}
```

Se o descarte cruzar o limite, `GET /api/coletas?status=SOLICITADA` passa a mostrar a coleta
automática, e `GET /api/notificacoes?naoLidas=true` mostra a notificação `LIMITE_COLETA`.

### Concluir coleta

```http
PUT /api/coletas/12
Authorization: Bearer <token ADMIN>
{ "status": "CONCLUIDA", "destinoFinal": "Cooperativa do bairro" }
```
```json
{
  "id": 12, "idPontoColeta": 8, "nomePontoColeta": "Ecoponto Paulista",
  "dataSolicitacao": "2026-12-02T00:00:00", "dataAgendada": null, "dataColeta": "2026-12-02T00:00:00",
  "quantidadeColetadaKg": 85, "status": "CONCLUIDA", "destinoFinal": "Cooperativa do bairro",
  "observacao": "Coleta gerada automaticamente ao atingir 85% de ocupacao"
}
```

### Fluxo da carteira

```http
POST /api/entregas-qr                     (ADMIN)
{ "idPontoColeta": 8, "idTipoResiduo": 1, "quantidadeKg": 4 }
→ 201 { "codigo": "3f2c…", "nomePontoColeta": "Ecoponto Paulista", "nomeTipoResiduo": "PAPEL", "quantidadeKg": 4, "moedas": 8 }

POST /api/carteira/resgates               (USER)
{ "codigo": "3f2c…" }
→ 201 { "nomePontoColeta": "Ecoponto Paulista", "nomeTipoResiduo": "PAPEL", "quantidadeKg": 4,
        "descarteCorreto": true, "moedasCreditadas": 8, "saldo": 18, "descontoAtelie": false }

POST /api/carteira/pagamentos             (USER)
{ "idComercio": 1, "valor": 5, "tipo": "VOUCHER" }
→ 201 { "id": 90, "tipo": "VOUCHER", "valor": 5, "descricao": "Voucher para Padaria Pão do Bairro",
        "codigoVoucher": "A1B2C3D4E5F6", "dataTransacao": "2026-12-02T16:20:00" }

GET /api/carteira                         (USER)
→ 200 { "saldo": 13, "kgDesviados": 4, "transacoes": [ … últimas 20 … ], "ateliesComDesconto": [] }

GET /api/carteira/transacoes?pagina=1&tamanho=20   (USER, extrato completo paginado)
```

### Indicadores

```http
GET /api/indicadores-sustentabilidade?de=2026-01-01&ate=2026-12-31
```
```json
{
  "totalPontosColeta": 7, "pontosDisponiveis": 6, "pontosEmAlerta": 1, "pontosCheios": 0,
  "totalDescartes": 8, "descartesCorretos": 7, "descartesIncorretos": 1,
  "taxaDescarteCorretoPercentual": 87.5, "totalRecicladoKgAcumulado": 159.5,
  "coletasSolicitadas": 1, "coletasAbertas": 1, "coletasConcluidas": 6, "notificacoesNaoLidas": 3
}
```

## 10. Banco de dados e migrações

| Migração | O que faz |
|---|---|
| `20261126135702_Inicial` | Cria as 9 tabelas, as sequences, os `CHECK`s, os índices e as chaves estrangeiras |
| `20261126135708_DadosExemplo` | Executa `Data/Seed/DadosExemplo.sql` (recurso embutido na dll): tipos, pontos, histórico, comércios, usuários e códigos demo, iguais aos do app |

Formas de aplicar:

1. **Docker:** automático na subida (`Database__MigrarNaSubida=true`). É idempotente: nas subidas seguintes, nada é reaplicado.
2. **CLI:** `dotnet ef database update --project EcoCiclo.Api`.
3. **Script SQL:** `database/migracoes.sql`, gerado com `dotnet ef migrations script --idempotent`, para rodar em qualquer cliente Oracle (SQL Developer, por exemplo).

Cuidados no Oracle da FIAP:

- O schema não pode ter tabelas de fases anteriores com os mesmos nomes (`TIPO_RESIDUO`,
  `PONTO_COLETA` etc.).
- No Oracle, os nomes de constraint são únicos no schema inteiro. Uma tabela antiga que use, por
  exemplo, `PK_USUARIO` impede a criação da nova; renomeie a constraint antiga antes.
- O SQL gerado é compatível com Oracle 19c (`UseOracleSQLCompatibility(DatabaseVersion19)`).

## 11. Configuração e execução

| Variável | Para quê | Exemplo |
|---|---|---|
| `ConnectionStrings__Oracle` | Conexão com o Oracle | `Data Source=localhost:1521/XEPDB1;User Id=ecociclo;Password=…` |
| `Jwt__Secret` | Chave do JWT (32+ caracteres) | — |
| `Database__MigrarNaSubida` | Aplica as migrações ao subir | `true` (só no Docker) |
| `ViaCep__Url` | Endereço do ViaCEP (opcional) | `https://viacep.com.br/ws/` |
| `ASPNETCORE_ENVIRONMENT` | `Development` libera a chave JWT aleatória | `Development` |

No Docker, o `docker-compose.yml` monta essas variáveis a partir do `.env`
(`ORACLE_SYS_PASSWORD`, `DB_USERNAME`, `DB_PASSWORD`, `JWT_SECRET`). A API fica em
`http://localhost:8081` e o Oracle XE em `localhost:1522/XEPDB1`. O passo a passo está no
[README](../README.md#como-executar-com-docker-recomendado).

`GET /health` responde 200 quando a API está no ar (sem token).

## 12. Testes

`dotnet test` roda **53 testes xUnit** sem precisar do Oracle nem da internet:

| Arquivo | O que cobre |
|---|---|
| `ControllersStatus200Tests` | Pelo menos um teste de **status 200 por controller** (os 8), no formato do enunciado (`response.EnsureSuccessStatusCode()`), mais filtros e 403 |
| `RegrasNegocioTests` | Cálculo de ocupação e limite, coleta automática, descarte incorreto, ponto inativo, conclusão da coleta, bônus do ateliê, saldo insuficiente, indicadores por período |
| `ViaCepTests` | Endereço preenchido pelo CEP, campos informados preservados, CEP inexistente, ViaCEP fora do ar, endereço completo sem consulta |
| `TratamentoErrosTests` | Validação e respostas em ProblemDetails |
| `EndpointsTests` | `/health` público, rotas protegidas exigindo token |

A `EcoCicloFactory` (`WebApplicationFactory<Program>`) troca o Oracle por um banco em memória com
dados de exemplo, e o `ClienteLogadoAsync()` devolve um `HttpClient` já com o token.

A coleção do Postman (`postman/`) tem 69 requisições e 117 verificações, e roda contra a API real
no Docker. Só a requisição "Criar ponto so com o CEP" depende do ViaCEP estar no ar.

## 13. Limitações conhecidas

- **`FOR UPDATE` só no Oracle:** o resgate e o pagamento usam SQL do Oracle para travar as linhas.
  Por isso, esses dois fluxos são testados pela coleção do Postman (API real) e não pelos testes em
  memória. A regra do saldo é testada isoladamente (`CarteiraService.Debitar`).
- **ViaCEP fora do ar:** o ponto é salvo sem o endereço (seção 6). O preenchimento não acontece sozinho depois.
- **Sem cadastro de usuários:** os usuários vêm da migração de dados de exemplo, de propósito
  (o enunciado pede para não focar em manutenção de usuários).
- **Recursos do app fora do escopo:** artigos de reaproveitamento e a loja do artesão existem só na API do app.
