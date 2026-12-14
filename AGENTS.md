# Diretrizes do Corteno

Leia [PRODUCT.md](PRODUCT.md), [DESIGN.md](DESIGN.md) e [README.md](README.md) para retomar as decisões de produto, identidade visual e desenvolvimento.

## API

Use o Zendar como referência para evoluir a arquitetura da API. O fluxo preferido é **controller → interface de service → service → interface de repository → repository EF Core**, com composição por injeção de dependências em `App`. A [comparação com o Zendar](README.md#referência-no-zendar) registra o exemplo consultado e como ele foi aplicado no Corteno.

Mantenha HTTP nos controllers, regras e coordenação dos casos de uso em `Business` e consultas, transações e migrações em `Data`. Preserve os contratos usados pelo frontend e a coordenação transacional da agenda ao evoluir essas camadas.

Agrupe ViewModels por funcionalidade em `Business/ViewModels` e coloque os respectivos validadores FluentValidation em `Business/Validations/ViewModels`. Registre os validadores no DI e chame-os nos services na etapa apropriada do caso de uso. Mantenha conflitos que dependem de dados, permissões ou estado nos services e nas regras de negócio. Use os recursos `.resx` em `Business/Resources` para mensagens e siga as convenções de formatação do `backend/.editorconfig`.

## Continuidade

O [quadro Corteno — Desenvolvimento](https://trello.com/b/edvDdMVo/corteno-desenvolvimento) acompanha o trabalho. Ao concluir um card, registre a entrega e as verificações na descrição, seguindo o formato dos cards concluídos, e mova-o para **Concluído**.

O [B01](https://trello.com/c/d6sIfdWS/) consolidou a arquitetura da API. A evolução do modelo multiempresa e multiunidade e do esquema do banco está nos cards B02 e B03.
