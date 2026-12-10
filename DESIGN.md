# Design

O Barberloop adota uma identidade de barbearia contemporânea inspirada na referência visual fornecida: preto carvão, dourado quente, tipografia leve e contemporânea em destaque e fotografia editorial.

## Cores

- Fundo escuro: #101114
- Superfície escura: #18191c
- Dourado de ação: #d4a65e
- Texto claro: #f7f4ef
- Superfície de trabalho: #f7f6f4
- Texto escuro: #1b1c1e
- Texto secundário: #62615e

## Tipografia e componentes

DM Sans para títulos, navegação, formulários e informações operacionais, com pesos moderados e hierarquia definida por tamanho e espaçamento. Botões e campos têm altura mínima de 44px. Nas áreas de trabalho, superfícies claras, bordas discretas e rótulos textuais preservam a leitura da agenda. Em páginas públicas, contraste entre fotografia escura e conteúdo claro cria hierarquia sem comprometer os fluxos existentes.

## Conteúdo e estados

Dados e barbearias são fictícios. Não inventar avaliações, endereços adicionais ou provas comerciais. Comunicar confirmação, cancelamento, disponibilidade e erros em texto, não apenas por cor.


## Aplicação atual

A identidade aprovada usa a logo Barberloop fornecida pelo usuário, presente em `frontend/public/images/barberloop-logo.png`. A imagem editorial de abertura, em `frontend/public/images/barbearia-editorial.png`, foi gerada para a demonstração; não representa uma barbearia real.

A página inicial combina uma abertura escura, fotografia, detalhes dourados e um painel claro de busca por serviço, localidade e data. A busca e o resultado de Sete & Meio usam dados fictícios. O painel administrativo usa o mesmo padrão de marca e cores, com superfícies claras para leitura da agenda. A régua horizontal e a lista por profissional são alternativas; em celular a lista é a visualização inicial.

Na página da barbearia, os serviços aparecem em cartões com descrição, duração e preço, e cada profissional tem um cartão com apresentação quando cadastrada e jornada. No formulário de reserva, cartões selecionáveis mostram serviço e profissional, a data controla as opções disponíveis e o profissional pode ser escolhido explicitamente ou atribuído pela opção de qualquer profissional. O estado selecionado é visível e também identificado por controles de formulário acessíveis.

Os estilos atuais estão em `frontend/src/v2.css`, `frontend/src/refined.css`, `frontend/src/polish.css` e `frontend/src/selection.css`, importados por `frontend/src/AppV2.jsx`. O ponto de entrada está em `frontend/index.html`. Os componentes existentes são a referência para alterações futuras.

Preservar a tipografia leve, o contraste legível, o foco visível, as indicações textuais de estado e a adaptação para celular. Serviços, descrições, horários, valores e identidades usados no protótipo são exemplos; não acrescentar avaliações ou resultados comerciais inventados.

## Atualização visual da experiência

O cabeçalho reúne busca de barbearias, apresentação para proprietários, entrada e cadastro. O modo escuro é compartilhado pela área pública e pelo painel, com preferência local em `barberloop-theme`. O painel de busca tem respiro antes da faixa de benefícios; a página da barbearia usa fotografia editorial e retratos fictícios da equipe. Para imagens ausentes ou com erro existe uma apresentação padrão. Os horários são agrupados por período, preservando a disponibilidade calculada pelo protótipo. Os ajustes adicionais estão em `frontend/src/experience.css`.
