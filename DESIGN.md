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

A identidade atual utiliza o símbolo Corteno escolhido pelo usuário, extraído da referência em `frontend/public/images/corteno-referencia.png`, acompanhado de nome composto em DM Sans. A imagem editorial de abertura, em `frontend/public/images/barbearia-editorial.png`, foi gerada para a demonstração; não representa uma barbearia real.

A página inicial combina uma abertura escura, fotografia, detalhes dourados e um painel claro de busca por serviço, localidade e data. A busca e o resultado de Sete & Meio usam dados fictícios. O painel administrativo usa o mesmo padrão de marca e cores, com superfícies claras para leitura da agenda. A régua horizontal e a lista por profissional são alternativas; em celular a lista é a visualização inicial.

Na página da barbearia, os serviços aparecem em cartões com descrição, duração e preço, e cada profissional tem um cartão com apresentação quando cadastrada e jornada. No formulário de reserva, cartões selecionáveis mostram serviço e profissional, a data controla as opções disponíveis e o profissional pode ser escolhido explicitamente ou atribuído pela opção de qualquer profissional. O estado selecionado é visível e também identificado por controles de formulário acessíveis.

Os estilos atuais estão em `frontend/src/v2.css`, `frontend/src/refined.css`, `frontend/src/polish.css` e `frontend/src/selection.css`, importados por `frontend/src/AppV2.jsx`. O ponto de entrada está em `frontend/index.html`. Os componentes existentes são a referência para alterações futuras.

Preservar a tipografia leve, o contraste legível, o foco visível, as indicações textuais de estado e a adaptação para celular. Serviços, descrições, horários, valores e identidades usados no protótipo são exemplos; não acrescentar avaliações ou resultados comerciais inventados.

## Atualização visual da experiência

O cabeçalho reúne busca de barbearias, apresentação para proprietários, entrada e cadastro. O modo escuro é compartilhado pela área pública e pelo painel, com preferência local em `barberloop-theme`. O painel de busca tem respiro antes da faixa de benefícios; a página da barbearia usa fotografia editorial e retratos fictícios da equipe. Para imagens ausentes ou com erro existe uma apresentação padrão. Os horários são agrupados por período, preservando a disponibilidade calculada pelo protótipo. Os ajustes adicionais estão em `frontend/src/experience.css`.

## Exploração de marca — Corteno

Em 10/12/2026, após descoberta de concorrente com nome BarberLoop, iniciou-se a exploração da marca **Corteno**, sem adoção definitiva. O nome é criação de marca inspirada no português “corte”; o final foi escolhido por sonoridade, não representa uma etimologia ou significado estabelecido. A ideia a comunicar é organização do tempo e cuidado com o trabalho da barbearia. A disponibilidade e registrabilidade precisam ser pesquisadas no INPI, em domínios e redes sociais; foi identificado um pedido de marca CORTENO nos EUA em outra categoria, sem conclusão sobre direitos no Brasil.

A direção visual mantém carvão, dourado quente e branco ou creme, tipografia contemporânea legível e símbolo próprio simples. As alternativas de logo produzidas são conceitos para avaliação, não ativos finais nem validação jurídica. O usuário autorizou a aplicação de Corteno no protótipo; a validação de marca e domínio permanece pendente. Um descritor curto, como “Gestão para barbearias”, pode acompanhar a marca em contextos de apresentação; para ícones e cabeçalhos pequenos, priorizar legibilidade e não tornar o texto inferior obrigatório.

## Referência de logo e estudo tipográfico

O usuário escolheu como direção de logo a primeira proposta de Corteno: símbolo de cadeira com calendário em dourado e nome claro sobre fundo escuro. Referência em `docs/marca/corteno/logo-referencia-escolhida.png`. Ainda é um conceito visual, não um arquivo vetorial final; a adoção comercial do nome depende da verificação de marca e domínio.

O usuário pediu que a Pentagram seja uma referência para as próximas decisões tipográficas. Em pesquisa exploratória, os projetos [Satalia](https://www.pentagram.com/work/satalia) e [Guggenheim](https://www.pentagram.com/work/guggenheim-3) mostram a coordenação entre logotipo e família de texto. Isso é inspiração para o processo, não atribuição à Pentagram nem autorização para copiar projetos ou fontes proprietárias. Um comparativo de DM Sans, Manrope e Plus Jakarta Sans está em `docs/marca/corteno/comparativo-tipografia.png`; a DM Sans foi aprovada pelo usuário para a marca e a interface. O símbolo usado no comparativo é um recorte da referência e os textos foram compostos com fontes reais para avaliação, sem alterar o frontend.


## Aplicação da identidade Corteno

A aplicação utiliza o símbolo escolhido em `frontend/public/images/corteno-referencia.png` e o nome em texto DM Sans no componente `Logo` compartilhado pelo cabeçalho, rodapé e painel. Títulos usam peso regular ou médio; textos mantêm peso regular e ações, horários e dados usam pesos médio ou semibold conforme contexto. A imagem é uma referência raster, ainda não um símbolo vetorial final. A chave histórica `barberloop-theme` permanece para preservar a preferência de tema.

## Interações dos botões

Os botões da área pública e do painel usam transições breves de cor, borda e profundidade em `frontend/src/button-interactions.css`. Ações principais têm elevação de 1 px ao passar o ponteiro; setas avançam discretamente. Controles da agenda priorizam mudança de cor sem deslocamento. Os estados de foco, pressionado e desabilitado permanecem visíveis e as animações respeitam movimento reduzido. A referência de interação foi o Linear, adaptada à paleta e aos formatos existentes da Corteno.

## Seletores e legibilidade

O frontend usa o seletor compartilhado `Select.jsx`, com lista visual no padrão da Corteno e select nativo preservado para envio dos formulários. A escala de textos de apoio e formulários foi ampliada em `fields.css`; o menu móvel do cabeçalho possui transição e respeita movimento reduzido. Campos de data e hora mantêm os seletores nativos do dispositivo. A integração com API está isolada em `api.js` e `RealApp.jsx`; a aparência continua compartilhando os estilos existentes.
