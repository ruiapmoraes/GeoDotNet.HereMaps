# 🌍 GeoDotNet.HereMaps

Repositório de apoio da série de conteúdos para a comunidade sobre **Geolocalização com .NET e HERE Maps**.

O objetivo desta trilha é evoluir desde os fundamentos matemáticos de coordenadas e sistemas de referência espacial até integrações completas com APIs de Geocoding, Routing e serviços REST em ASP.NET Core.

---

## 📂 Estrutura da Solution

O repositório está organizado em uma única Solution (`GeoDotNet.HereMaps.sln`) com projetos independentes para cada lição e um arquivo `Directory.Build.props` na raiz para padronizar a versão do .NET (`net8.0`), *Nullable Reference Types* e pacotes de configuração:

```text
GeoDotNet.HereMaps/
├── Directory.Build.props                          # Configurações e pacotes compartilhados
├── GeoDotNet.HereMaps.sln                         # Solution principal
├── README.md
└── GeoDotNet.HereMaps.Licao01.Coordenadas/        # Lição 01: WGS 84 (EPSG:4326), DMS, GeoJSON e HERE REST
```

---

## 🔑 Configuração da API Key (HERE Maps)

Para executar os exemplos que interagem com os serviços do **HERE Platform**, você precisará de uma **API Key** gratuita (disponível no [Portal de Desenvolvedores HERE](https://developer.here.com/)).

A aplicação resolve a chave seguindo esta ordem de prioridade (Fail-Fast):

1. **Variável de Ambiente `HERE_API_KEY` (Padrão recomendado):** Evita o risco de enviar chaves sensíveis para o controle de versão (Git).
2. **`appsettings.json` (Segunda opção / Fallback):** Caso a variável de ambiente não esteja definida, a aplicação lê a propriedade `HereMaps:ApiKey` dentro do `appsettings.json` do projeto.
3. **Validação:** Se ambas estiverem vazias, a aplicação interrompe a execução com uma `InvalidOperationException`.

### Opção 1: Configurando via Variável de Ambiente (Recomendado)

* **Windows (PowerShell):**
  ```powershell
  $env:HERE_API_KEY="sua_chave_real_aqui"
  ```

* **Linux / macOS / Git Bash:**
  ```bash
  export HERE_API_KEY="sua_chave_real_aqui"
  ```

### Opção 2: Configurando via `appsettings.json`

Caso prefira não usar variáveis de ambiente localmente, preencha a chave no arquivo `appsettings.json` do projeto da lição *(lembre-se de não comitar sua chave)*:

```json
{
  "HereMaps": {
    "ApiKey": "sua_chave_real_aqui",
    "RevGeocodeBaseUrl": "https://revgeocode.search.hereapi.com/v1/revgeocode"
  }
}
```

---

## 🚀 Como Executar

1. **Clone o repositório:**
   ```bash
   git clone https://github.com/seu-usuario/GeoDotNet.HereMaps.git
   cd GeoDotNet.HereMaps
   ```

2. **Defina a sua `HERE_API_KEY` no terminal** (conforme instrução acima).

3. **Execute o projeto da lição desejada:**
   ```bash
   dotnet run --project GeoDotNet.HereMaps.Licao01.Coordenadas
   ```

---

## 📚 Índice das Lições

* **Lição 01 — Coordenadas Geográficas e WGS 84 (EPSG:4326):** Validação de limites de Latitude/Longitude, conversão de DMS para Graus Decimais, prevenção de inversão de eixos com GeoJSON (`[lng, lat]` vs `lat,lng`) e formatação para APIs REST do HERE Maps.