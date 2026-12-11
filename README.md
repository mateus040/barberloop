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

O próximo trabalho de backend é consolidar as decisões abertas e evoluir o banco e a API antes de integrar o frontend. A proposta e as decisões pendentes estão em PRODUCT.md. A aparência e os caminhos dos recursos visuais estão em DESIGN.md.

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

| Camada | Responsabilidade |
|---|---|
| App | API HTTP, autenticação por cookie e coordenação dos casos de uso |
| Business | Disponibilidade, sobreposição, transições e regras dos planos |
| Data | EF Core, SQL Server, migrações, consultas isoladas por barbearia e transações |
| Domain | Entidades e estados do negócio |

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

## Fonte de dados do frontend: mock ou API

A aplicação usa `VITE_DATA_MODE=mock` por padrão: todos os dados de demonstração permanecem no navegador. Para testar a API, copie `frontend/.env.example` para `frontend/.env.local`, configure `VITE_DATA_MODE=api` e reinicie o Vite. `VITE_API_BASE_URL=/api` usa a mesma origem; no desenvolvimento, `VITE_API_PROXY_TARGET=http://127.0.0.1:5080` encaminha `/api` à API .NET e permite o uso dos cookies sem CORS. Em produção é necessário proxy reverso equivalente ou configuração adequada de CORS, cookies e HTTPS. Variáveis `VITE_` são públicas: nunca coloque segredos nelas. Os arquivos `.env` e `.env.*` estão no `.gitignore`; apenas `.env.example` pode ser versionado.

No modo API, a busca pública está preparada para `GET /api/public/shops` com filtros opcionais `q`, `location`, `service`, `date`, e `page`/`pageSize` (página inicia em 1). Contrato esperado em JSON: `{ "items": [{ "id": "...", "slug": "...", "name": "...", "address": "...", "imageUrl": null, "services": [{ "name": "Corte" }] }], "total": 1 }`; `address`, `imageUrl` e `services` podem ser omitidos. O endpoint de listagem ainda não existe na API atual e precisa ser implementado no F08: até lá a interface exibe indisponibilidade, sem dados fictícios. O link do resultado leva à rota de barbearia, ainda em integração no modo API.

A agenda em modo API usa login com slug, e-mail e senha da API existente; consulta `GET /api/panel/shop`, `/api/panel/catalog` e `/api/panel/appointments`, converte os limites de data para o fuso da barbearia e disponibiliza ações de status, remarcação, agendamento de balcão e bloqueios nos endpoints existentes. A visão por profissional é agrupada em lista; a régua gráfica e as demais telas reais ainda estão em integração. Dados da API não substituem nem se misturam com o localStorage do mock. Erros, sessão expirada e resposta de API indisponível são apresentados de forma explícita.
