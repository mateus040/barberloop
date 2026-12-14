# Barberloop

Primeira versão de um SaaS de agendamento para barbearias. A API usa C#, ASP.NET Core com destino `net10.0`, EF Core 10 e SQL Server. A demonstração em React funciona de forma independente, com dados de exemplo persistidos no navegador.

## Abrir a demonstração

```powershell
cd frontend
npm ci
npm run dev
```

Abra http://127.0.0.1:5173 e busque por serviço, cidade ou bairro e data. A demonstração contém a barbearia fictícia Sete & Meio. Abra o resultado, escolha profissional e horário, revise a reserva e informe nome e WhatsApp fictícios. Depois, use **Simular lembrete** para confirmar presença, ou reagende e cancele pela tela da reserva.

O botão **Acessar painel** apresenta o acesso simulado. Use **Explorar painel sem cadastro** para abrir a gestão. Na agenda, selecione a data reservada para ver o atendimento. O painel permite usar a régua ou lista, criar agendamentos, gerenciar bloqueios, profissionais, serviços, expediente, lembretes e plano.

Os dados são armazenados em `localStorage` no navegador. A reserva mais recente da sessão fica disponível na página da barbearia. Login, cadastro, envio de mensagens e contratação são simulações. A demonstração é local e usa dados fictícios. A disponibilidade é calculada no navegador e não oferece controle transacional entre dispositivos.

## Estado do desenvolvimento

O frontend é uma demonstração independente da API. A busca pública filtra serviço, região e data no conjunto local de dados, atualmente com uma única barbearia fictícia. O catálogo e a reserva mostram cartões detalhados de serviço e profissional. A descrição do serviço e a apresentação do profissional podem ser alteradas no painel e são salvas localmente.

A API existente já possui autenticação por cookie, catálogo, jornada, bloqueios, reserva, remarcação, cancelamento, estados, exportação e assinatura simulada. Ela usa a migration inicial existente e um banco compartilhado com isolamento por barbearia. Ainda não implementa o modelo multiempresa e multiunidade proposto na conversa.

O backend agora organiza os endpoints existentes em controllers, services e repositories. O inventário de rotas e as lacunas para as próximas etapas estão na seção [Arquitetura da API](#arquitetura-da-api). A proposta de banco e as decisões pendentes estão em [PRODUCT.md](PRODUCT.md). A identidade visual está em [DESIGN.md](DESIGN.md).

## Estrutura do frontend

- `frontend/index.html` carrega `src/AppV2.jsx`, que contém as rotas por hash e as telas públicas e administrativas.
- `frontend/src/demo.js` contém dados iniciais, funções de data e cálculo local de disponibilidade.
- `frontend/src/v2.css`, `refined.css`, `polish.css` e `selection.css` compõem os estilos atuais.
- `frontend/public/images` contém a logo fornecida e a imagem editorial gerada.

A interface usa a chave `hora-de-corte-demo-v2` no armazenamento local. A chave permanece com o nome anterior por compatibilidade com dados de demonstração existentes.

## Executar a API

Necessário um SDK .NET com suporte a `net10.0` e SQL Server ou LocalDB. A configuração padrão aponta para `(localdb)\MSSQLLocalDB`. Para outra instância, defina `ConnectionStrings__Cadeira` no ambiente. Mantenha credenciais fora do código.

Na raiz do projeto:

```powershell
$env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet build Cadeira.slnx
dotnet run --project backend/App -- --init-db
dotnet run --project backend/App -- --urls http://127.0.0.1:5080
```

Confira `GET http://127.0.0.1:5080/health`. A configuração de desenvolvimento acima permite testar em HTTP local. Em produção, sirva a API por HTTPS.

## Arquitetura da API

O fluxo **controller → interface de service → service → interface de repository → repository EF Core** segue o padrão usado no Zendar. O registro das implementações por requisição fica em `App/Configurations/DependencyInjectionConfig.cs`.

| Camada | Responsabilidade |
|---|---|
| App | Controllers em `Api/Controllers`, rotas, cookie, cabeçalhos, CSV e conversão de erros para HTTP |
| Business | Casos de uso em `Services`, contratos em `Interfaces/Services` e `ViewModels`, validações, disponibilidade e regras de agenda e planos |
| Data | Interfaces e implementações dos repositories, consultas por barbearia, unidade de trabalho, EF Core e migrações |
| Domain | Entidades e estados do negócio compartilhados pelas demais camadas |

Os services recebem os dados do caso de uso e o identificador da equipe. Os controllers cuidam da leitura de claims e da emissão do cookie. As consultas do EF Core retornam dados materializados aos services. O mesmo `ShopDb` da requisição é compartilhado entre os repositories e a unidade de trabalho. Nas escritas de agenda e painel, ela mantém o bloqueio SQL por barbearia durante a revalidação e a gravação.

| Área e prefixo | Endpoints disponíveis | Próxima evolução |
|---|---|---|
| `/api/auth` | `POST /register`, `POST /login`, `POST /logout` | B04–B05 tratam cadastro e gestão de acesso do MVP |
| `/api/panel` | `GET/PUT /shop`, `GET /catalog`, `POST /barbers`, `PUT /barbers/{id}`, `PUT /barbers/{id}/services`, `POST /members`, `DELETE /members/{id}`, `POST /services`, `PUT /services/{id}`, `PUT /schedule`, `POST /blocks`, `DELETE /blocks/{id}` | B05–B08 evoluem permissões, modelos de catálogo e jornada |
| `/api/public/shops/{slug}` | `GET /`, `GET /availability`, `POST /appointments`, `GET /appointments/{id}`, `POST /appointments/{id}/confirm`, `POST /appointments/{id}/cancel`, `POST /appointments/{id}/reschedule` | B09 acrescenta a listagem pública; B10–B11 aprofundam concorrência, histórico e operações de reserva |
| `/api/panel/appointments` | `GET /`, `POST /`, `GET /export`, `PATCH /{id}/status`, `POST /{id}/reschedule` | B12 amplia a gestão da agenda e o histórico de clientes |
| `/api/panel/subscription` | `GET /`, `POST /cancel`, `POST /simulate` em Development | B13–B14 evoluem planos e cobrança |
| `/health` | `GET /` | B15 aprofunda observabilidade e operação |

Erros de regra retornam Problem Details com `status`, `title` e `code`. Conflitos de jornada, bloqueio ou desativação com reservas afetadas retornam `409` com `message` e `affected`. O painel usa o cookie `cadeira.team`, e o acesso público a uma reserva usa `X-Booking-Token`.

A migration inicial e os dados existentes formam a base desta etapa. Para B02–B03, a decisão de multiunidade em D02 orienta o desenho de empresa e unidade. O primeiro passo da migração é mapear cada `Shop` existente e seus vínculos, preservar IDs e histórico e ensaiar a conversão em uma cópia do banco. D03 orienta as próximas mudanças nas políticas de agenda e comunicação.

### Referência no Zendar

A referência consultada fica em `C:\PROJETOS\Zendar` nesta máquina. O fluxo de **Cidade** mostra a divisão usada como base para o B01.

| Zendar | Aplicação no Corteno |
|---|---|
| `src/Zendar.APP/Api/Controllers/CidadeController.cs` recebe a requisição e usa services injetados | Os controllers em `backend/App/Api/Controllers` traduzem rotas, cookies, claims e cabeçalhos e chamam os casos de uso |
| `ICidadeService` em `Zendar.Business/Interfaces/Services` e `CidadeService` em `Zendar.Business/Services/V1` | Interfaces em `backend/Business/Interfaces/Services` e implementações em `backend/Business/Services`, com regras e validações compartilhadas pela API pública e pelo painel |
| `CadastrarCidadeViewModel` e `CadastrarCidadeViewModelValidation` em pastas da funcionalidade | ViewModels de entrada e saída em `backend/Business/ViewModels` e validadores FluentValidation em `backend/Business/Validations/ViewModels`, organizados pela mesma funcionalidade |
| `ResourceValidacao.resx` e `ResourceMensagem.resx` | `ValidationMessages.resx` e `ApiMessages.resx` em `backend/Business/Resources`, com acesso tipado às mensagens em português |
| `ICidadeRepository` em `Zendar.Data/Interfaces/Aplicacao` e `CidadeRepository` em `Zendar.Data/Repository/Aplicacao` | Interfaces em `backend/Data/Interfaces` e implementações EF Core em `backend/Data/Repository`. Os services usam as interfaces e recebem consultas materializadas |
| `src/Zendar.APP/Configurations/DependencyInjectionConfig.cs` registra services e repositories com escopo de requisição | `backend/App/Configurations/DependencyInjectionConfig.cs` registra as implementações e o `ShopDb` compartilhado por requisição |

O Corteno concentra as escritas de agenda na unidade de trabalho de `Data`, que mantém o bloqueio por barbearia durante a revalidação e a gravação. O B01 foi validado no LocalDB com dados criados pela API anterior, repetição idempotente e reservas concorrentes.

### Manutenção de um caso de uso

1. Encontre o controller e o contrato do service da funcionalidade. Por exemplo, a alteração do expediente começa em `ScheduleController` e passa por `IScheduleService`.
2. Ajuste a entrada ou a resposta no ViewModel correspondente. No expediente, a entrada é `ViewModels/Schedule/SetScheduleViewModel.cs`. Os ViewModels de resposta expõem explicitamente os campos enviados ao frontend.
3. Ajuste as regras de entrada no validator da mesma pasta funcional e registre novos validadores em `DependencyInjectionConfig.cs`. O service converte a primeira falha do validator no Problem Details já usado pela API. No expediente, o validator verifica os períodos e o service consulta reservas existentes na unidade de trabalho antes de alterar a jornada.
4. Mantenha as mensagens de validação em `ValidationMessages.resx` e as mensagens de conflito e de operação em `ApiMessages.resx`, com o membro correspondente na classe de recursos. Preserve o código de erro quando mudar apenas a redação.

Os modelos e enums do domínio têm arquivos próprios. O `backend/.editorconfig` define indentação, quebras de linha e estilo de namespaces para o backend.

## Primeiro cadastro pela API

1. Faça `POST /api/auth/register` com `name`, `slug`, `address`, `email` e `password` (mínimo de 10 caracteres). A operação abre um teste de 14 dias e retorna o cookie para o painel. Use o mesmo cookie nos passos administrativos.
2. Faça `POST /api/panel/barbers` com `name`. Faça `POST /api/panel/services` com `name`, `minutes`, `price` e `bufferMinutes`. Vincule os serviços com `PUT /api/panel/barbers/{id}/services`, passando um array de IDs.
3. Faça `PUT /api/panel/schedule` com `barberId` igual a `null` para o expediente e repita com o ID do profissional para a jornada. Passe `periods` com itens como `{"day":"Tuesday","start":"09:00:00","end":"18:00:00"}`.
4. Faça `PUT /api/panel/shop` com `name`, `address`, `published: true` e `paused: false`. A API verifica se existe pelo menos um horário público disponível antes de publicar.
5. Consulte `GET /api/public/shops/{slug}/availability?serviceId=...&date=AAAA-MM-DD`. Opcionalmente passe `barberId`. A API retorna o início em UTC e o profissional de cada opção.
6. Faça `POST /api/public/shops/{slug}/appointments` com `serviceId`, `barberId` (opcional), `start` em ISO 8601 com fuso ou `Z`, `customerName` e `contact`. Envie `Idempotency-Key` (ID único do pedido) e `X-Booking-Token` (32 bytes aleatórios em 64 caracteres hexadecimais). Guarde o token no cliente e repita a mesma chave e o mesmo token se houver dúvida sobre o resultado de uma tentativa.
7. Consulte `GET /api/public/shops/{slug}/appointments/{id}` com o token. Na mesma rota, use `POST /confirm`, `POST /cancel` ou `POST /reschedule` com o token. Na remarcação, informe `barberId` e `start`. Para reservas pelo balcão, a rota autenticada `POST /api/panel/appointments` usa o mesmo corpo e os dois cabeçalhos.

A agenda do painel aceita `from` e `to` em ISO 8601, com intervalo de até 93 dias. O dono pode baixar a mesma janela em CSV com `GET /api/panel/appointments/export`.

A versão inicial trabalha com uma unidade por conta. A API aplica o período de teste e os limites de plano quando existe uma assinatura provisionada, e permite marcar o cancelamento ao fim do período. Em ambiente Development, o dono pode simular uma contratação de 30 dias com `POST /api/panel/subscription/simulate` e `{"plan":"Solo"}` ou `{"plan":"Team"}`. A interface React tem sua própria simulação local. Gateway de pagamento, verificação de contato, envio de mensagens e lista de espera são integrações futuras. Use dados fictícios na demonstração e mantenha a API em ambiente de desenvolvimento até concluir essas integrações.

### Verificar a refatoração

Defina `ConnectionStrings__Cadeira` com um banco local de teste e siga os passos de execução e primeiro cadastro. Use uma data futura com expediente cadastrado para os cenários a seguir.

1. Cadastre uma conta na versão anterior, abra a API atual com o mesmo banco e faça login. Confira `GET /api/panel/shop` com o cookie retornado.
2. Faça uma reserva e repita o pedido com o mesmo corpo, chave e token. Confira se o `id` se mantém. Envie dois pedidos simultâneos com chaves diferentes para outro horário livre e o mesmo profissional. Espere um `201` e um `409`.
3. Consulte a reserva pública com token válido e inválido. Confirme presença, tente remarcar para um horário ocupado e confira se o horário original foi mantido. Remarque para um horário livre e cancele.
4. Com uma reserva futura ativa, tente bloquear seu intervalo ou alterar a jornada de forma a invalidá-la. Confira o `409` com o ID da reserva em `affected`. Exporte a agenda e confira o contato no CSV do dono.
5. Use o cookie de outra barbearia para consultar a agenda e tentar alterar a reserva. Confira a agenda isolada e o `404` na alteração. Rode a API em Production e confira o `404` ao chamar a simulação de assinatura.

## Fonte de dados do frontend: mock ou API

A aplicação usa `VITE_DATA_MODE=mock` por padrão: todos os dados de demonstração permanecem no navegador. Para testar a API, copie `frontend/.env.example` para `frontend/.env.local`, configure `VITE_DATA_MODE=api` e reinicie o Vite. `VITE_API_BASE_URL=/api` usa a mesma origem; no desenvolvimento, `VITE_API_PROXY_TARGET=http://127.0.0.1:5080` encaminha `/api` à API .NET e permite o uso dos cookies sem CORS. Em produção é necessário proxy reverso equivalente ou configuração adequada de CORS, cookies e HTTPS. Variáveis `VITE_` são públicas: nunca coloque segredos nelas. Os arquivos `.env` e `.env.*` estão no `.gitignore`; apenas `.env.example` pode ser versionado.

No modo API, a busca pública está preparada para `GET /api/public/shops` com filtros opcionais `q`, `location`, `service`, `date`, e `page`/`pageSize` (página inicia em 1). Contrato esperado em JSON: `{ "items": [{ "id": "...", "slug": "...", "name": "...", "address": "...", "imageUrl": null, "services": [{ "name": "Corte" }] }], "total": 1 }`; `address`, `imageUrl` e `services` podem ser omitidos. O endpoint de listagem ainda não existe na API atual e precisa ser implementado no F08: até lá a interface exibe indisponibilidade, sem dados fictícios. O link do resultado leva à rota de barbearia, ainda em integração no modo API.

A agenda em modo API usa login com slug, e-mail e senha da API existente; consulta `GET /api/panel/shop`, `/api/panel/catalog` e `/api/panel/appointments`, converte os limites de data para o fuso da barbearia e disponibiliza ações de status, remarcação, agendamento de balcão e bloqueios nos endpoints existentes. A visão por profissional é agrupada em lista; a régua gráfica e as demais telas reais ainda estão em integração. Dados da API não substituem nem se misturam com o localStorage do mock. Erros, sessão expirada e resposta de API indisponível são apresentados de forma explícita.
