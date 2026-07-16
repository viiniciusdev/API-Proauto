# PROAUTO - Atualização Cadastral de Associados

API RESTful em C# / ASP.NET Core para o desafio técnico da PROAUTO.

O associado se autentica com CPF + Placa, visualiza seus dados (Nome, CPF, Placa,
Endereço, Telefone) e só pode atualizar o Endereço.

## Tecnologias
- C# / ASP.NET Core (.NET 8)
- Entity Framework Core + SQL Server
- Autenticação via JWT
- xUnit (testes automatizados)
- Swagger (documentação/teste dos endpoints)

## Como rodar
1. Abrir a solução `API-Proauto.sln` no Visual Studio
2. Ajustar a connection string em `appsettings.json` se necessário (usa `localhost` por padrão, com Autenticação do Windows)
3. No Console do Gerenciador de Pacotes: `Update-Database` (cria o banco e a tabela, caso ainda não existam)
4. Rodar o projeto `API-Proauto` (F5) — abre o Swagger automaticamente

## Como rodar os testes
Menu **Teste** → **Executar Todos os Testes** (ou `Ctrl+R, A`)

## Endpoints

### Login
`POST /api/auth/login`
```json
{ "cpf": "14000552835", "placa": "CDT456" }
```
Retorna um token JWT.

### Consultar meus dados
`GET /api/associados/me`
Header: `Authorization: Bearer {token}`

### Atualizar meu endereço
`PUT /api/associados/me/endereco`
Header: `Authorization: Bearer {token}`
```json
{ "endereco": "Novo endereço do Associado" }
```

## Decisões de projeto
- SQL Server foi usado por iniciativa própria (não era exigido pelo desafio), para
  demonstrar conhecimento prático de configuração de banco de dados, connection
  string e Entity Framework com um banco relacional real.
- DTOs separados do Model: o associado só pode enviar o campo Endereço na
  atualização, e a resposta expõe só Nome, CPF, Placa, Endereço, Telefone (sem Id interno).
- Autenticação via JWT: garante que cada associado só acesse os próprios dados.

## Próximos passos
- **Front-end**: construir uma tela simples para consumir essa API (login, visualização
  e atualização de endereço), hoje disponível apenas via Swagger/REST.
- **Segurança**: mover a chave JWT para variável de ambiente, adicionar limite de
  tentativas de login, e validar o dígito verificador do CPF.
- **Testes**: adicionar testes de integração dos Controllers (requisição HTTP completa)
  e testes do TokenService, além dos testes de Service já existentes.