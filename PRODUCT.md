# Product

<!-- impeccable:product-schema 1 -->

## Platform

web

## Users

Clientes procuram barbearias e reservam serviços pelo celular. Proprietários, profissionais e recepcionistas organizam agenda, serviços e horários em um painel de gestão.

## Product Purpose

Corteno é o nome adotado no protótipo de uma plataforma de agendamento e gestão para barbearias. O cliente escolhe serviço, profissional e horário, e a equipe acompanha o atendimento.

## Operating Context

O acesso público inclui descoberta, escolha de horários, confirmação e gestão da reserva. O painel permite acompanhar atendimentos, equipe, serviços e configurações de lembretes.

## Capabilities and Constraints

O frontend é React com dados de demonstração no navegador. A API em C#/.NET e o banco SQL Server serão evoluídos depois. Assinaturas, autenticação e mensagens são simuladas. Preços e métricas de demonstração não devem ser apresentados como fatos do produto.

## Brand Commitments

A identidade atual usa a logo Corteno escolhida pelo usuário, combinando o símbolo de cadeira e calendário com o nome em DM Sans. A referência escolhida pelo usuário orienta a repaginação com preto, dourado, imagens de barbearia e linguagem visual profissional. Preservar componentes e fluxos do sistema existente. Sete & Meio é a barbearia fictícia da demonstração.

## Product Principles

- Facilitar a descoberta e a reserva.
- Tornar disponibilidade e duração dos serviços compreensíveis.
- Apoiar a operação diária sem esconder informações importantes.
- Comunicar claramente estados, erros e ações simuladas.


## Estado do produto

Referência de evolução consolidada em 9 de dezembro de 2026. O nome provisório Hora de Corte foi substituído por Barberloop. Sete & Meio, seus profissionais, serviços e valores são fictícios.

O frontend existente demonstra a busca por serviço, localidade e data; a página pública da barbearia; a escolha de serviço, profissional, data e horário; a revisão e confirmação da reserva; o reagendamento e cancelamento; e a simulação de lembretes e resposta de presença. O painel demonstra agenda em régua ou lista, clientes derivados das reservas, equipe, serviços, bloqueios, perfil, lembretes e plano.

O catálogo público e o formulário de reserva usam cartões com nome, descrição quando disponível, duração e preço. A escolha do profissional mostra jornada, apresentação opcional e quantidade de horários de início disponíveis para a data e o serviço escolhidos. O proprietário pode editar a descrição do serviço e a apresentação do profissional na demonstração.

A busca da demonstração considera uma única barbearia fictícia. As escolhas de serviço e data na busca são encaminhadas para a reserva. Os dados são salvos em `localStorage` no navegador; a última reserva pública da sessão é identificada em `sessionStorage`. Eles não são compartilhados entre dispositivos e não representam reservas reais.

## Regras e decisões de produto discutidas

- A confirmação da reserva ocupa a agenda. Selecionar um horário durante o preenchimento não o bloqueia. A aplicação deve revalidar a disponibilidade no momento da confirmação.
- A disponibilidade considera o expediente, a jornada do profissional, os bloqueios, as reservas existentes e a duração do serviço. No frontend atual, o cálculo é uma simulação local e o expediente configurado não diferencia dias da semana.
- Na opção de qualquer profissional, o sistema atribui um profissional disponível e informa seu nome antes da confirmação.
- Uma remarcação só deve substituir a reserva original quando o novo horário estiver disponível. Um cancelamento devolve o horário à disponibilidade, respeitando os demais bloqueios e a jornada.
- O estado do atendimento e a confirmação de presença são informações distintas. O lembrete da demonstração pode confirmar presença ou iniciar o cancelamento.
- O frontend usa atualmente o limite de duas horas para o cancelamento e reagendamento públicos e mostra disponibilidade de até 30 dias. Esses valores são padrões da demonstração, sujeitos à validação comercial.
- A barbearia paga pela assinatura do SaaS. Um possível clube de cortes vendido ao consumidor final é um produto separado e não foi implementado.
- A recuperação de horários cancelados por uma lista de espera é uma hipótese para evolução após validação em campo. Não está implementada.

## Pesquisa e validação planejada

A pesquisa registrada na conversa foi exploratória, baseada em fontes públicas, não uma pesquisa de campo. As hipóteses principais são fragmentação da agenda entre canais, faltas, dificuldade de remarcação e interrupção do trabalho por problemas de assinatura. Uma oportunidade a testar é ajudar a preencher vagas canceladas e mostrar atendimentos efetivamente recuperados.

A proposta de validação é entrevistar estabelecimentos de tamanhos diferentes, observar como registram reservas e encaixes, medir a situação antes da ferramenta e acompanhar um piloto com cinco lojas. Conversar com clientes que agendam pelo celular e testar a conclusão do fluxo sem ajuda. Preço, conversão e impacto sobre faltas ainda precisam ser validados; os planos e valores exibidos no frontend são ilustrativos.

Referências públicas consultadas anteriormente: [Sebrae-SP — segmento de beleza e estética](https://sebrae.com.br/Sebrae/Portal%20Sebrae/UFs/SP/Anexos/beleza_estetica_2016.pdf), [Booksy — funcionalidades](https://biz.booksy.com/pt-br/recursos), [Booksy — preços](https://biz.booksy.com/pt-br/precos) e [BarbeiroApp](https://www.barbeiroapp.com/). Ofertas e preços dos concorrentes podem mudar.

## Arquitetura do banco proposta

A proposta discutida para SQL Server é um banco compartilhado com isolamento por `TenantId`. `Tenant` representa a empresa que contrata o SaaS; `Location` representa uma unidade. O modelo proposto inclui identidades e vínculos de acesso, profissionais, serviços e habilitações, clientes por empresa, jornadas, exceções e bloqueios, agendamentos, histórico, tokens de acesso, idempotência, notificações e assinaturas versionadas.

Essa arquitetura é uma proposta, ainda não aplicada ao modelo atual. O backend hoje usa `Shop` para concentrar empresa e unidade; possui `Member`, `Barber`, `Service`, `Shift`, `Block`, `Appointment`, `AppointmentEvent` e `Subscription`. O desenho futuro deve manter os dados históricos de preço, duração, nome do serviço e contato na reserva.

A proteção proposta contra sobreposição usa uma transação que adquire bloqueio, revalida a agenda e grava a reserva. A API atual já usa `sp_getapplock` por barbearia. A evolução para bloqueios mais granulares deve preservar a coordenação com alterações de jornada, bloqueios e remarcações. `rowversion` pode detectar edições concorrentes da mesma linha, mas não substitui a proteção contra intervalos sobrepostos.

Para comunicações futuras, separar confirmação inicial de lembrete; associar cada lembrete à versão vigente do agendamento; tornar respostas e eventos de provedor idempotentes; e registrar tentativas e resultados. O provedor e as políticas de reenvio permanecem em aberto.

## Decisões pendentes e próximos passos

1. Confirmar se uma empresa terá múltiplas unidades desde o lançamento.
2. Definir se a resposta negativa a um lembrete cancela imediatamente a reserva.
3. Definir o comportamento para reservas realizadas com menos antecedência que a configurada para o lembrete.
4. Escolher o provedor de WhatsApp, o canal alternativo para confirmação inicial e as políticas de falhas e reenvio.
5. Validar comercialmente os planos, limites, preços, política de inadimplência e regras de cancelamento.
6. Evoluir o modelo do banco e a API preservando dados existentes, depois integrar o frontend. O usuário determinou que banco e API continuariam depois da etapa de frontend.

## Evolução da demonstração frontend

A experiência pública ganhou navegação responsiva, tema claro/escuro persistido no navegador, busca com fotografia ilustrativa e imagem padrão para ausência ou falha de foto. A seleção de horários é dividida por períodos, e a revisão e a confirmação de reserva foram reorganizadas. As fotos da barbearia e dos profissionais são fictícias e geradas para a demonstração.

A rota `#/para-barbearias` apresenta a proposta do SaaS e os planos ilustrativos Solo e Equipe. `#/entrar` e `#/cadastro` são telas demonstrativas: não autenticam, não criam conta, não cobram e direcionam ao painel de demonstração. Os dados de agendamento continuam locais; API e banco permanecem para uma etapa posterior.

## Estratégia de produto aprovada — 10/12/2026

Após identificar um concorrente homônimo com proposta semelhante, o usuário aprovou a estratégia de diferenciação centrada em **agenda confiável, financeiro compreensível e operação simples e rápida**. O usuário escolheu Corteno e autorizou sua aplicação ao protótipo. A validação de marca e domínio permanece pendente antes do uso comercial.

Prioridades aprovadas para orientar as próximas decisões:

1. Agenda confiável: impedir sobreposições também em acessos simultâneos, considerar jornada, intervalos e bloqueios, manter histórico de alterações e comunicar conflitos claramente. A garantia depende do backend e do banco, não do frontend mockado.
2. Financeiro compreensível: vendas, descontos, formas de pagamento, abertura e fechamento de caixa, despesas e retiradas, comissões por profissional e serviço, situações pendente/paga e correções auditáveis. As regras de comissão e de incidência sobre descontos ainda precisam ser definidas e validadas.
3. Operação simples: reserva acessível pelo navegador, poucos passos, apresentação clara das informações e interface confiável com conteúdo real e sem provas sociais inventadas.
4. Comunicações e retenção: confirmações, lembretes configuráveis, respostas de clientes e acompanhamento de falhas de envio. Lista de espera e recuperação de vagas seguem como hipóteses a validar; consentimento promocional e preferência de canal devem ser respeitados.
5. Integrações a explorar: login com Google como opção; Google Agenda inicialmente do sistema para uma agenda selecionada, com atualização de remarcações e cancelamentos; opção .ics para Calendário da Apple, distinguindo assinatura de leitura de sincronização bidirecional; aplicativo posterior focado nos profissionais. Provedores, custos e escopo seguem em aberto.
6. Sequência proposta: pesquisa de campo e validação; base comercial real com isolamento entre barbearias, autenticação, permissões, assinaturas e agenda; financeiro básico; comunicações; integrações e aplicativo profissional. A estratégia não antecipa nem autoriza alterações no backend antes da retomada solicitada pelo usuário.

A pesquisa de concorrência foi baseada no site, termos e listagens públicas do BarberLoop, sem uso autenticado ou instalação dos aplicativos. Recursos anunciados, hipóteses de produto e problemas comprovados devem continuar identificados separadamente. Planos e preços do protótipo permanecem ilustrativos e precisam de validação comercial.

## Acompanhamento e dados no frontend

O usuário solicitou manter as tarefas do Trello atualizadas a cada trabalho, registrando no cartão o que foi feito e o que ainda falta. F08 e F12 estão em progresso. A fonte global do frontend agora é configurada por `VITE_DATA_MODE` (`mock` por padrão; `api` para dados reais), sem fallback silencioso para dados fictícios. A busca real depende de um novo endpoint de listagem; a agenda utiliza os endpoints existentes e ainda precisa de validação contra a API e SQL Server reais. Contratos e passos estão no README.
