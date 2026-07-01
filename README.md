# EcoColetaApi

API RESTful desenvolvida em .NET 8 para apoio a praticas ESG de gestao de residuos e reciclagem.

O sistema permite controlar pontos de coleta seletiva, registrar residuos descartados, gerar alertas automaticos de capacidade e registrar coletas realizadas.

## Tecnologias

- .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- Oracle Database
- JWT Bearer Authentication
- xUnit
- Docker

## Estrutura do projeto

- `Models`: entidades do dominio.
- `ViewModels`: modelos de entrada e saida da API.
- `Data`: configuracao do Entity Framework Core, `DbContext` e seed data.
- `Repositories`: acesso a dados.
- `Services`: regras de negocio.
- `Controllers`: endpoints REST.
- `Middlewares`: tratamento global de excecoes.
- `tests`: testes automatizados com xUnit.

## Configuracao do banco Oracle

O projeto esta configurado para usar Oracle via Entity Framework Core.

No arquivo `src/EcoColetaApi/appsettings.json`, a connection string esta com valores genericos:

```json
"DefaultConnection": "User Id=SEU_RM;Password=SUA_SENHA;Data Source=oracle.fiap.com.br:1521/ORCL;"
```

Para executar localmente sem alterar o arquivo versionado, configure a connection string por variavel de ambiente:

```powershell
$env:ConnectionStrings__DefaultConnection="User Id=SEU_RM; Password=SUA_SENHA; Data Source=oracle.fiap.com.br:1521/ORCL;"
```

Substitua `SEU_RM` e `SUA_SENHA` pelas credenciais fornecidas pela FIAP.

## Restaurar pacotes

Na raiz do projeto, execute:

```powershell
dotnet restore
```

## Executar testes

```powershell
dotnet test
```

Os testes usam banco em memoria e validam que cada controller possui ao menos um endpoint retornando `200 OK`.

## Instalar EF Core CLI

Caso ainda nao tenha a ferramenta instalada:

```powershell
dotnet tool install --global dotnet-ef --version 8.0.11
```

Caso exista uma versao diferente instalada:

```powershell
dotnet tool uninstall --global dotnet-ef
dotnet tool install --global dotnet-ef --version 8.0.11
```

## Criar migration

```powershell
dotnet ef migrations add InitialCreateOracle --project src\EcoColetaApi --startup-project src\EcoColetaApi
```

## Aplicar migration no banco

Antes de aplicar a migration, confirme que a variavel `ConnectionStrings__DefaultConnection` foi configurada.

```powershell
dotnet ef database update --project src\EcoColetaApi --startup-project src\EcoColetaApi
```

## Executar a API

```powershell
$env:ASPNETCORE_ENVIRONMENT="Development"
dotnet run --project src\EcoColetaApi
```

Depois da execucao, acesse o Swagger na URL exibida no terminal, normalmente:

```text
https://localhost:5001/swagger
```

ou

```text
http://localhost:5000/swagger
```

## Executar no VS Code

Abra a pasta raiz do projeto no VS Code e instale a extensao oficial `C# Dev Kit`, se ainda nao estiver instalada.

Depois, pressione `F5` e selecione a configuracao `EcoColetaApi`. O projeto sera compilado e o navegador abrira automaticamente no Swagger.

## Autenticacao

Os endpoints criticos usam JWT.

Para gerar um token:

```http
POST /api/auth/token
Content-Type: application/json

{
  "usuario": "admin",
  "senha": "Eco@123"
}
```

Use o token retornado no header das requisicoes protegidas:

```http
Authorization: Bearer SEU_TOKEN
```

## Endpoints

### Listar pontos de coleta

```http
GET /api/pontos-coleta?pagina=1&tamanhoPagina=10
```

Retorna os pontos de coleta com paginacao e percentual de ocupacao.

### Registrar residuo

Endpoint protegido por JWT.

```http
POST /api/residuos
Authorization: Bearer SEU_TOKEN
Content-Type: application/json

{
  "pontoColetaId": 1,
  "tipoResiduoId": 1,
  "quantidadeKg": 25
}
```

Regras aplicadas:

- a quantidade deve ser maior que zero;
- a capacidade atual do ponto de coleta e atualizada;
- caso a ocupacao ultrapasse 80%, um alerta pendente e gerado automaticamente.

### Listar alertas

```http
GET /api/alertas?pagina=1&tamanhoPagina=10&status=Pendente
```

O filtro `status` e opcional.

### Registrar coleta

Endpoint protegido por JWT.

```http
POST /api/coletas
Authorization: Bearer SEU_TOKEN
Content-Type: application/json

{
  "pontoColetaId": 1,
  "status": "Realizada",
  "observacao": "Coleta realizada pela equipe responsavel."
}
```

Quando a coleta possui status `Realizada`, a capacidade atual do ponto e zerada e os alertas pendentes daquele ponto sao encerrados.

### Dashboard ESG

```http
GET /api/dashboard/resumo
```

Retorna:

- total de residuos registrados;
- total de pontos de coleta;
- pontos em alerta;
- quantidade total coletada por tipo de residuo.

## Docker

Build da imagem:

```powershell
docker build -t ecocoleta-api src\EcoColetaApi
```

Execucao:

```powershell
docker run -p 8080:8080 `
  -e ASPNETCORE_URLS=http://+:8080 `
  -e ConnectionStrings__DefaultConnection="User Id=SEU_RM;Password=SUA_SENHA;Data Source=oracle.fiap.com.br:1521/ORCL;" `
  ecocoleta-api
```

## Dados iniciais

O projeto possui seed data executado na inicializacao da API. Depois de aplicar a migration, execute a aplicacao uma vez para inserir automaticamente:

- tipos de residuos: papel, plastico, vidro, metal e organico;
- pontos de coleta: Centro, Zona Norte e Parque Sul.

## Colecao Postman

O arquivo `EcoColetaApi.postman_collection.json` pode ser importado no Postman para testar os endpoints principais da API.

Depois de gerar o token JWT no endpoint de autenticacao, copie o valor retornado para a variavel `token` da colecao.
