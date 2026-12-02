# EcoCiclo · API de Gestão de Resíduos e Reciclagem (ASP.NET Core 8)

Web service RESTful em **ASP.NET Core 8 + Entity Framework Core + Oracle**, para o tema ESG
**"Gestão de Resíduos e Reciclagem"**, entregue na **Fase 4 do 2º ano da FIAP**. As regras de negócio
são as do backend do app Android [EcoCiclo](https://github.com/laisaf7/eco-ciclo), que transforma
recicláveis entregues em ecopontos em EcoMoedas para gastar no comércio do bairro.

Protótipo navegável da jornada (sem instalar nada): https://eco-ciclo-web.vercel.app/

📘 **Documentação técnica completa:** [`docs/DOCUMENTACAO.md`](docs/DOCUMENTACAO.md). Cobre arquitetura,
modelo de dados, regras de negócio, segurança, erros, exemplos de requisição e resposta,
migrações e testes.

## Origem: por que existe esta versão Oracle

Esta API é **derivada da API do app EcoCiclo**, que está em outro repositório
([`laisaf7/gestao-residuos-api`](https://github.com/laisaf7/gestao-residuos-api)):

| | API do app EcoCiclo (produção) | Esta API (entrega da FIAP) |
|---|---|---|
| Stack | Java 17 + Spring Boot 3 | C# + ASP.NET Core 8 |
| Banco | **PostgreSQL** (Neon) | **Oracle** (Oracle da FIAP ou Oracle XE no Docker) |
| Hospedagem | Render | Local / Docker |

- **Para publicar o app**, o banco precisa ser **PostgreSQL**: é o que a hospedagem gratuita usada (Render + Neon) oferece.
- **Para a entrega da Fase 4 do 2º ano da FIAP**, era obrigatório usar **.NET 8** e o **banco Oracle da FIAP**
  (ou SQL Server), com migrações.

Por isso, a API do app foi copiada para cá, migrada de PostgreSQL para Oracle e reescrita em ASP.NET Core 8,
mantendo as mesmas regras de negócio e os mesmos dados de exemplo. O app publicado continua usando a versão PostgreSQL.
Recursos do app fora do escopo da entrega, como artigos de reaproveitamento e a loja do artesão, não foram portados.

## O que a API resolve

- **Descarte com alertas e coleta automática:** cada descarte soma na ocupação do ponto.
  Ao passar do limite de alerta, o ponto vai para `ALERTA`/`CHEIO`, uma coleta é aberta sozinha e
  uma notificação é gerada. Resíduo errado para o ponto fica registrado como incorreto e também gera notificação.
- **Ciclo da coleta:** concluir a coleta registra o peso recolhido, zera o ponto e notifica.
- **Carteira EcoCiclo:** o ponto gera o QR Code da pesagem; o cidadão lê o QR e ganha EcoMoedas
  por kg (+50% em ateliê de artesão); as moedas viram voucher ou pagamento no comércio do bairro.
  O mesmo QR não é resgatado duas vezes e o saldo nunca fica negativo (`SELECT ... FOR UPDATE`).
- **Indicadores de sustentabilidade:** kg reciclado, taxa de descarte correto, pontos em alerta e
  coletas abertas, calculados no banco (`GROUP BY`/`COUNT`/`SUM`), com filtro por período.
- **Integração com o ViaCEP:** ao cadastrar ou atualizar um ponto informando só o CEP, a API consulta
  o [ViaCEP](https://viacep.com.br) e preenche o endereço, o bairro, a cidade e a UF que faltarem, sem sobrescrever o que veio
  na requisição. CEP inexistente dá 422. Veja abaixo o que acontece se o ViaCEP estiver fora do ar.

### Se o ViaCEP estiver fora do ar

O cadastro de pontos **não para**. A API foi feita para não depender de um serviço externo:

- **O ponto é salvo mesmo assim**, só com o CEP e os campos enviados. Endereço, bairro, cidade e UF
  ficam vazios (`null`) até alguém completar com `PUT /api/pontos-coleta/{id}`, informando os campos
  à mão ou reenviando o CEP quando o ViaCEP voltar. O preenchimento não acontece sozinho depois.
- **A resposta pode demorar até 5 s**: é o tempo máximo de espera pelo ViaCEP antes de seguir sem ele.
- O log da API registra o aviso `ViaCEP indisponivel para o CEP …`.
- **Na coleção do Postman, o teste "Criar ponto so com o CEP" falha**, porque espera o endereço vindo
  do ViaCEP. Os outros testes da coleção não dependem dele.
- **Os testes xUnit (`dotnet test`) não são afetados:** usam um ViaCEP simulado, inclusive fora do ar.

## Tecnologias

| Item | Uso |
|---|---|
| .NET 8 / ASP.NET Core | Web API com controllers |
| Entity Framework Core 8 + `Oracle.EntityFrameworkCore` | Acesso a dados e migrações (SQL compatível com Oracle 19c) |
| JWT Bearer + BCrypt | Autenticação e autorização por perfil |
| FluentValidation | Validação das requisições |
| Swashbuckle | Swagger em `/swagger` |
| `HttpClient` tipado (`IHttpClientFactory`) | Integração com a API pública do ViaCEP (`ViaCepService`) |
| xUnit + `WebApplicationFactory` + EF InMemory | Testes sem precisar do Oracle |
| Docker | Imagem multi-stage + `docker-compose` com Oracle XE |

## Arquitetura (MVVM)

```
EcoCiclo.Api/
├── Models/        Model: entidades do domínio mapeadas para as tabelas Oracle
├── ViewModels/    ViewModel: o que entra (…Request) e o que sai (…ViewModel) de cada endpoint,
│                  com a projeção Model → ViewModel feita no próprio SQL
├── Controllers/   View: expõem os ViewModels em JSON; não têm regra de negócio
├── Services/      Regras de negócio (descarte, coleta, carteira, indicadores), paginação e o cliente do ViaCEP
├── Validators/    FluentValidation dos …Request + resposta 400 em ProblemDetails
├── Data/          AppDbContext, migrações e dados de exemplo (Seed/DadosExemplo.sql)
└── Program.cs     Configuração: EF/Oracle, JWT, validação, tratamento de erros, Swagger
EcoCiclo.Api.Tests/  Testes xUnit
database/migracoes.sql  Script SQL idempotente das migrações (para aplicar sem o dotnet)
```

- O controller nunca devolve um Model: os services projetam direto para o ViewModel
  (`Select(XViewModel.Projecao)`), então o banco só lê as colunas da resposta.
- **Paginação** em todas as listagens: `?pagina=1&tamanho=10` (máximo 50), resposta
  `{ itens, pagina, tamanho, totalItens, totalPaginas }`.
- **Erros** em `application/problem+json`: 400 (validação, com a lista de campos), 401 (sem token
  ou token inválido), 403 (perfil sem permissão), 404 (não encontrado), 422 (regra de negócio).

## Como executar com Docker (recomendado)

1. Copie `.env.example` para `.env` e preencha as senhas e o `JWT_SECRET` (32+ caracteres).
2. Suba a API e o Oracle XE:
   ```
   docker compose up --build
   ```
3. A API fica em `http://localhost:8081` (Swagger em `http://localhost:8081/swagger`) e o Oracle XE em
   `localhost:1522/XEPDB1`. As duas portas só aceitam conexões da própria máquina.

Na subida, a API aplica as migrações do EF Core, inclusive os dados de exemplo
(`Database__MigrarNaSubida=true` no compose). Nas subidas seguintes, nada é reaplicado.
A imagem é multi-stage (`sdk:8.0` para o build, `aspnet:8.0` para rodar) e roda com o usuário sem privilégios `app`.

## Como executar localmente (sem Docker)

Requisitos: SDK do .NET 8 e um Oracle (o da FIAP ou um XE local).

```
dotnet tool restore
$env:ConnectionStrings__Oracle = "Data Source=oracle.fiap.com.br:1521/ORCL;User Id=<rm>;Password=<senha>"
$env:Jwt__Secret = "<chave com 32+ caracteres>"
dotnet ef database update --project EcoCiclo.Api
dotnet run --project EcoCiclo.Api
```

Em `ASPNETCORE_ENVIRONMENT=Development`, o `Jwt__Secret` pode ficar vazio: a API gera uma chave
aleatória a cada subida. As senhas nunca vão no `appsettings.json`, só em variáveis de ambiente.

## Migrações

| Migração | O que faz |
|---|---|
| `20261126135702_Inicial` | Cria as 9 tabelas, sequences, checks, índices e chaves estrangeiras |
| `20261126135708_DadosExemplo` | Carrega tipos de resíduo, pontos, histórico, comércios, usuários de teste e QR Codes de demonstração |

Três formas de aplicar: na subida do Docker (automático), `dotnet ef database update` ou rodando
`database/migracoes.sql` (script idempotente gerado com `dotnet ef migrations script --idempotent`)
em qualquer cliente SQL. No Oracle da FIAP, o schema não pode ter tabelas de fases anteriores com os
mesmos nomes (`TIPO_RESIDUO`, `PONTO_COLETA` etc.) nem constraints com os mesmos nomes.

## Usuários de teste

Criados pela migração `DadosExemplo` (só para desenvolvimento):

| username | senha | perfil |
|---|---|---|
| `admin` | `admin123` | ADMIN: leitura e escrita |
| `usuario` | `user123` | USER: leitura e carteira |
| `artesao` | `artesao123` | ARTESAO: USER + gerar QR no próprio ateliê |

`POST /api/auth/login` com `{"username": "...", "password": "..."}` devolve o token.
Nas demais rotas, envie `Authorization: Bearer <token>`. Só o login e o `/health` são públicos.

Códigos de QR de demonstração (reutilizáveis): `ECO-4821`, `ECO-7310` e `ATL-0550` (ateliê).

## Endpoints

| Método | Rota | Perfil | O que faz |
|---|---|---|---|
| POST | `/api/auth/login` | público | Login, devolve o JWT |
| GET | `/health` | público | Health check |
| GET | `/api/tipos-residuo` | logado | Lista paginada |
| GET | `/api/tipos-residuo/{id}` | logado | Busca por id |
| POST/PUT/DELETE | `/api/tipos-residuo[/{id}]` | ADMIN | Cria, atualiza, exclui |
| GET | `/api/pontos-coleta?status=&idTipoResiduo=` | logado | Lista paginada com filtros |
| GET | `/api/pontos-coleta/{id}` | logado | Busca por id |
| GET | `/api/pontos-coleta/{id}/historico-descartes` | logado | Descartes do ponto, paginado |
| POST/PUT/DELETE | `/api/pontos-coleta[/{id}]` | ADMIN | Cria, atualiza, exclui (só com o CEP, o endereço vem do ViaCEP) |
| GET | `/api/descartes` | logado | Lista paginada |
| GET | `/api/descartes/{id}` | logado | Busca por id |
| POST | `/api/descartes` | ADMIN | Registra o descarte (ocupação, alerta, coleta automática) |
| GET | `/api/coletas?status=` | logado | Lista paginada |
| GET | `/api/coletas/{id}` | logado | Busca por id |
| POST | `/api/coletas` | ADMIN | Agenda coleta manual |
| PUT | `/api/coletas/{id}` | ADMIN | Atualiza; `status: CONCLUIDA` registra o peso e zera o ponto |
| DELETE | `/api/coletas/{id}` | ADMIN | Cancela (mantém no histórico) |
| GET | `/api/notificacoes?naoLidas=` | logado | Lista paginada |
| GET | `/api/notificacoes/{id}` | logado | Busca por id |
| PUT | `/api/notificacoes/{id}/marcar-lida` | logado | Marca como lida |
| GET | `/api/indicadores-sustentabilidade?de=&ate=` | logado | Indicadores ESG, período opcional |
| GET | `/api/carteira` | logado | Saldo, kg desviados e últimas transações |
| GET | `/api/carteira/transacoes` | logado | Extrato paginado |
| POST | `/api/carteira/resgates` | logado | Lê o QR e credita as EcoMoedas |
| POST | `/api/carteira/pagamentos` | logado | `VOUCHER` (gera código único) ou `TRANSFERENCIA` |
| POST | `/api/entregas-qr` | ADMIN, ARTESAO | Gera o QR da pesagem |
| GET | `/api/comercios?categoria=` | logado | Comércios parceiros, paginado |

## Testes

```
dotnet test
```

São 53 testes xUnit, e nenhum precisa do Oracle: a `EcoCicloFactory` troca o Oracle por um banco em memória com dados de exemplo.

- `ControllersStatus200Tests`: pelo menos um teste por controller com `response.EnsureSuccessStatusCode()`, no formato do enunciado.
- `RegrasNegocioTests`: limite de ocupação, coleta automática, conclusão da coleta, bônus do ateliê, saldo insuficiente e filtro por período dos indicadores.
- `ViaCepTests`: endereço preenchido pelo CEP, CEP inexistente, ViaCEP fora do ar (sem rede: o `HttpClient` usa um handler falso).
- `TratamentoErrosTests` e `EndpointsTests`: validação, ProblemDetails e rotas protegidas.

## Coleção do Postman

`postman/ecociclo-api-dotnet.postman_collection.json` (também em `.zip`): 69 requisições em 10 pastas,
com 117 verificações automáticas. Cobre paginação, a integração com o ViaCEP, os erros 400/401/403/404/422, o fluxo
descarte → coleta automática → conclusão e o fluxo completo da carteira.

1. Suba a API com Docker. A variável `baseUrl` já aponta para `http://localhost:8081`.
2. No Postman: **Import** → selecione o arquivo → **Run collection**, com as pastas na ordem.
   A pasta **1. Autenticacao** salva os tokens sozinha, e a coleção pode ser rodada várias vezes no mesmo banco.

Pela linha de comando: `npx newman run postman/ecociclo-api-dotnet.postman_collection.json`

## Requisitos da entrega

| Requisito | Onde |
|---|---|
| 4+ endpoints RESTful com funcionalidade avançada | Descarte/coleta automática, carteira com QR e vouchers, indicadores, integração externa com o ViaCEP |
| Arquitetura MVVM | `Models/`, `ViewModels/`, `Controllers/` (seção Arquitetura) |
| Paginação nas listagens | Todas as rotas `GET` de lista (`?pagina=&tamanho=`, máx. 50) |
| Autenticação e autorização | JWT + perfis ADMIN/USER/ARTESAO |
| Validação e tratamento de exceções | FluentValidation + ProblemDetails |
| Banco com migrações | Oracle + EF Core Migrations (`EcoCiclo.Api/Data/Migrations`, `database/migracoes.sql`) |
| xUnit com status 200 por controller | `EcoCiclo.Api.Tests/ControllersStatus200Tests.cs` |
| Otimização de consultas | Projeção direta para ViewModel, agregações no banco, índices |
| Dockerfile | `Dockerfile` + `docker-compose.yml` |
| Projeto do Postman em .zip | `postman/ecociclo-api-dotnet.postman_collection.zip` |

A versão anterior da API, em Java/Spring Boot, foi removida deste repositório em dezembro de 2026
e continua no histórico do git. A referência das triggers PL/SQL da fase anterior, cujas regras
os services reproduzem, está em `docs/triggers_fase_anterior_referencia.sql`.
