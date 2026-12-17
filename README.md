# Automação: busca de CEP e rastreamento

Teste em C# com Reqnroll, NUnit e Selenium. O cenário está em `Features/BuscaCorreios.feature`.

## Como rodar

Requisitos: .NET SDK 11 e Google Chrome.

```bash
dotnet test                       # modo simulado (padrão)
CORREIOS_MODE=real dotnet test    # site dos Correios, com uma pessoa no captcha
```

No PowerShell: `$env:CORREIOS_MODE="real"; dotnet test`.

## Por que existem dois modos

O site dos Correios usa captcha de imagem na busca de CEP e Cloudflare Turnstile no rastreamento. Essas proteções
existem para barrar robôs, então o projeto não tenta contorná-las.

| Modo | O que usa | O que garante |
|---|---|---|
| Simulado | Páginas locais em `Simulador/` | Roda sem intervenção, inclusive no CI. **Não valida o site real** |
| Real | Site dos Correios | Valida o site. A pessoa digita o captcha e clica em Buscar |

No modo real, se o Turnstile bloquear a consulta, o teste termina como **inconclusivo**, e não como aprovado.
Em um projeto real, eu pediria ao time do site um ambiente de teste com o captcha desligado.

## Os três tipos de check

| Tipo | Onde | Verificação |
|---|---|---|
| id | `PostalCodePage.Message` | CEP 80700000 não existe |
| XPath | `PostalCodePage.Street` e `City` | Rua Quinze de Novembro, São Paulo/SP |
| CSS | `TrackingPage.ReadAnswer` | Código SS987654321BR incorreto |

O código de rastreamento tem dígito verificador errado: pelo padrão S10, o último número deveria ser 6, e não 1.

## Decisões

- **Reqnroll no lugar do SpecFlow:** o SpecFlow foi descontinuado; o Reqnroll é o sucessor e usa a mesma sintaxe.
- **Tempo de execução:** esperas explícitas em vez de pausas fixas, carregamento `Eager`, um só navegador por cenário
  e modo headless na simulação.
- **Nome da rua com `StartWith`:** o site pode incluir um complemento, como "lado ímpar".
- **Falhas:** a tela é salva em `screenshots/`, dentro da pasta de saída do build.
