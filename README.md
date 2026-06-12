# Magma3 Technical Assessment

Solução ASP.NET Core 8 para a avaliação técnica da Magma3, com consumo da API Force1, API REST de produtos, integração com MongoDB e exemplos de integrações Google Maps, DocuSign e Microsoft Graph.

## Como executar com Docker

1. Crie um arquivo `.env` a partir de `.env.example` e preencha as credenciais necessárias.
2. Suba a aplicação:

```bash
docker compose up --build
```

3. Acesse o Swagger:

```text
http://localhost:8087/swagger
```

A API também expõe `GET /health` para verificação simples.

## Como executar build e testes sem instalar .NET local

```bash
docker run --rm -v "$PWD":/workspace -w /workspace mcr.microsoft.com/dotnet/sdk:8.0 dotnet build
docker run --rm -v "$PWD":/workspace -w /workspace mcr.microsoft.com/dotnet/sdk:8.0 dotnet test
```

## Questões atendidas

### Questão 1 - Consumo da API Force1

Arquivos principais:

- `src/Magma3.Infrastructure/Force1/Force1ApiClient.cs`
- `src/Magma3.Application/Services/AssetCommunicationService.cs`
- `src/Magma3.Api/Controllers/Force1Controller.cs`

Endpoint:

```http
GET /force1/computadores-sem-comunicacao?dias=60
```

Fluxo implementado:

1. Autentica em `POST /v2/Auth/Login` com `Enterprise`, `Login` e `Password`.
2. Consulta `GET /v2/Force1/GetAssets?assetType=computador&pagination=N`.
3. Pagina até retorno menor que 100 itens.
4. Filtra pelo campo `Agent.DataLastCommunication`.
5. Retorna computadores com mais de 60 dias sem comunicação.

Variáveis:

```env
FORCE1_ENTERPRISE=magma3teste
FORCE1_LOGIN=provadev
FORCE1_PASSWORD=Provadev@123123
```

### Questão 2 - Controller de produtos

Arquivo principal:

- `src/Magma3.Api/Controllers/ProdutosController.cs`

Endpoints:

```http
GET /produtos
POST /produtos
```

Exemplo de POST:

```json
{
  "nome": "Notebook Dell",
  "preco": 4500.00
}
```

### Questão 3 - MongoDB

Arquivos principais:

- `src/Magma3.Domain/Models/Cliente.cs`
- `src/Magma3.Application/Interfaces/IClienteService.cs`
- `src/Magma3.Infrastructure/Mongo/MongoClienteService.cs`
- `src/Magma3.Api/Controllers/ClientesController.cs`

Contrato exigido:

```csharp
List<Cliente> ObterTodos();
void Adicionar(Cliente cliente);
```

Endpoints auxiliares para teste:

```http
GET /clientes
POST /clientes
```

### Questão 4 - Correção de código

Arquivo principal:

- `src/Magma3.Application/Examples/Questao4Examples.cs`

Correções aplicadas no exemplo:

- Método retorna `Task<IReadOnlyCollection<Ativo>>`.
- Usa `await` em chamadas assíncronas.
- Usa `ReadFromJsonAsync<List<Ativo>>()` com tipo explícito.
- Usa `EnsureSuccessStatusCode()`.
- Recebe `HttpClient` por injeção, evitando `new HttpClient()` no método.

### Questão 5 - Integrações com APIs/SDKs

Google Maps Geocoding:

- `src/Magma3.Infrastructure/Integrations/GoogleMapsService.cs`
- Métodos: `GeocodeAddressAsync`, `ReverseGeocodeAsync`, `GetFirstCoordinateAsync`.

DocuSign:

- `src/Magma3.Infrastructure/Integrations/DocuSignService.cs`
- Métodos: `CreateEnvelopeAsync`, `GetEnvelopeStatusAsync`, `ListEnvelopeRecipientsAsync`.

Microsoft Graph:

- `src/Magma3.Infrastructure/Integrations/MicrosoftGraphService.cs`
- Métodos: `GetMeAsync`, `ListUsersAsync`, `SendMailAsync`.

Endpoints demonstráveis ficam em:

- `src/Magma3.Api/Controllers/IntegrationsController.cs`

Quando credenciais externas não estão configuradas, a API retorna uma resposta clara de configuração inválida em vez de falhar silenciosamente.

## Estrutura

```text
src/
  Magma3.Api/             Controllers, Program.cs, appsettings
  Magma3.Application/     Interfaces, serviços e exemplos
  Magma3.Domain/          Modelos de domínio e DTOs
  Magma3.Infrastructure/  MongoDB, Force1 e integrações externas
tests/
  Magma3.Tests/           Testes unitários
```
