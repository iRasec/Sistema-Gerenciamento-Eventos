# 🎯 Sistema de Gerenciamento de Eventos

Sistema robusto para gerenciamento de eventos, conferências e workshops, desenvolvido com foco em **Programação Defensiva** e **Null Safety** utilizando C# 13 e .NET 9.0.

## 📋 Descrição

Este projeto implementa um sistema completo para gerenciamento de eventos corporativos, permitindo o cadastro e controle de:
- **Palestrantes** (Speakers) com informações profissionais
- **Locais de Eventos** (Venues) físicos e virtuais
- **Eventos** com data, duração e participantes

O sistema foi desenvolvido aplicando técnicas avançadas de validação e null safety para garantir código seguro, robusto e manutenível.

## 🚀 Tecnologias Utilizadas

- **.NET 9.0** - Framework principal
- **C# 13** - Linguagem de programação com nullable reference types
- **xUnit 2.9.0** - Framework de testes unitários
- **Microsoft.NET.Test.Sdk 17.11.0** - SDK para execução de testes

## 🏗️ Arquitetura

O projeto segue uma arquitetura em camadas limpa:

```
EventManagement/
├── src/
│   ├── EventManagement.Domain/         # Camada de domínio (lógica de negócio)
│   │   ├── Guards/                     # Validações defensivas
│   │   │   └── Guard.cs
│   │   └── Entities/                   # Entidades de negócio
│   │       ├── Speaker.cs
│   │       ├── Venue.cs
│   │       └── Event.cs
│   └── EventManagement.Console/        # Aplicação de demonstração
│       └── Program.cs
├── tests/
│   └── EventManagement.Domain.Tests/   # Testes unitários
│       ├── SpeakerSpecs.cs
│       ├── VenueSpecs.cs
│       └── EventSpecs.cs
└── docs/
    └── EXPLICACAO.md                   # Documentação técnica detalhada
```

### Princípios Aplicados

- **Domain-Driven Design (DDD)**: Entidades de domínio ricas com comportamento
- **Guard Clauses**: Validações antecipadas de parâmetros
- **Null Safety**: Uso extensivo de nullable reference types
- **Immutability**: Propriedades imutáveis onde aplicável
- **Single Responsibility**: Cada classe tem uma responsabilidade clara

## ⚙️ Como Executar

### Pré-requisitos

- **.NET SDK 9.0+** instalado ([Download](https://dotnet.microsoft.com/download/dotnet/9.0))
- Editor de código (Visual Studio, VS Code, Rider)

### Passos

#### 1. Clonar o repositório

```bash
git clone https://github.com/seu-usuario/event-management-system.git
cd event-management-system
```

#### 2. Restaurar dependências

```bash
dotnet restore
```

#### 3. Executar testes

```bash
dotnet test
```

**Resultado esperado:** ✅ 50+ testes passando com sucesso

#### 4. Executar a aplicação de demonstração

```bash
dotnet run --project src/EventManagement.Console
```

A aplicação exibirá exemplos práticos de todas as funcionalidades implementadas.

#### 5. Compilar em modo Release

```bash
dotnet build -c Release
```

## 🧪 Testes

O projeto possui cobertura completa de testes unitários:

### Estatísticas de Testes

| Classe | Testes | Cobertura |
|--------|--------|-----------|
| **Speaker** | 18 testes | 100% |
| **Venue** | 18 testes | 100% |
| **Event** | 25 testes | 100% |
| **Total** | **61 testes** | **100%** |

### Executar testes com cobertura

```bash
dotnet test --collect:"XPlat Code Coverage"
```

### Categorias de Testes

- ✅ **Testes de Validação**: Verificam guard clauses e regras de negócio
- ✅ **Testes de Comportamento**: Validam métodos e propriedades
- ✅ **Testes de Null Safety**: Verificam atributos `[AllowNull]`, `[DisallowNull]` e `[MemberNotNull]`
- ✅ **Testes de Identidade**: Validam `Equals()` e `GetHashCode()`
- ✅ **Testes de Lazy Loading**: Verificam carregamento sob demanda

## 📚 Conceitos Aplicados

### 1. Guard Clauses

Validações defensivas no início dos métodos para prevenir estados inválidos:

```csharp
Guard.AgainstNegativeOrZero(speakerId, nameof(speakerId));
Guard.AgainstNullOrEmpty(fullName, nameof(fullName));
Guard.AgainstPastDate(eventDate, nameof(eventDate));
```

### 2. TryParseNonEmpty

Pattern para validação de strings sem lançar exceções:

```csharp
if (Guard.TryParseNonEmpty(biography, out var validBiography))
{
    Biography = validBiography;
}
else
{
    Biography = null;
}
```

### 3. [MemberNotNull] - Lazy Loading

Garante que propriedades lazy não retornam null:

```csharp
[MemberNotNull(nameof(_venue))]
public Venue Venue
{
    get
    {
        _venue ??= Venue.Default; // Carrega sob demanda
        return _venue;
    }
}
```

### 4. [DisallowNull]

Propriedades que nunca retornam null (mas podem receber null):

```csharp
[DisallowNull]
public string EventCode
{
    get => _eventCode;
    private set => _eventCode = value ?? string.Empty;
}
```

### 5. [AllowNull]

Propriedades que aceitam null mas nunca retornam null:

```csharp
[AllowNull]
public string Company 
{ 
    get => _company; 
    set => _company = value ?? string.Empty; 
}
```

### 6. Métodos de Identidade

Implementação de `Equals()` e `GetHashCode()` baseados em ID:

```csharp
public override bool Equals(object? obj)
{
    if (obj is not Speaker other)
        return false;
    return SpeakerId == other.SpeakerId;
}

public override int GetHashCode() => SpeakerId.GetHashCode();
```

## 🎯 Regras de Negócio

### Speaker (Palestrante)
- ✅ SpeakerId deve ser >= 1
- ✅ FullName não pode ser nulo, vazio ou apenas espaços
- ✅ Email deve conter '@'
- ✅ Biography aceita null (opcional)
- ✅ Company/LinkedInProfile nunca retornam null

### Venue (Local)
- ✅ VenueId deve ser >= 1
- ✅ Name e Address não podem ser vazios
- ✅ Capacity deve ser > 0
- ✅ Existe uma propriedade estática `Default` para eventos online
- ✅ Description aceita null (opcional)

### Event (Evento)
- ✅ EventId deve ser >= 1
- ✅ Title não pode ser vazio
- ✅ EventDate não pode estar no passado
- ✅ Duration deve ser >= 30 minutos
- ✅ Venue usa lazy loading (carrega Default automaticamente)
- ✅ MainSpeaker é opcional (pode ser null)
- ✅ EventCode nunca retorna null ([DisallowNull])
- ✅ Requirements/Notes aceitam null mas retornam string vazia ([AllowNull])

## 📖 Documentação Adicional

Para entender em detalhes a implementação de cada conceito, consulte:

📄 **[docs/EXPLICACAO.md](docs/EXPLICACAO.md)** - Documentação técnica completa com:
- Análise detalhada de cada Guard Clause
- Explicação do TryParseNonEmpty
- Demonstração de Lazy Loading
- Comparação entre [DisallowNull] e [AllowNull]
- Estratégia de testes
- Desafios e soluções

## 👤 Autor

**Desenvolvido como projeto educacional**  
Desafio de Programação Defensiva e Null Safety - 2025

## 📄 Licença

Este projeto é de código aberto para fins educacionais.

---

## 🎓 Objetivos de Aprendizagem Alcançados

✅ Aplicar Guard Clauses para validação robusta  
✅ Utilizar TryParseNonEmpty para validação sem exceções  
✅ Implementar lazy loading com [MemberNotNull]  
✅ Diferenciar e usar [DisallowNull] e [AllowNull]  
✅ Criar métodos de identidade (Equals/GetHashCode)  
✅ Escrever testes unitários abrangentes  
✅ Documentar código e decisões técnicas  
✅ Organizar projeto seguindo boas práticas  

---

**Sistema desenvolvido com ❤️ e muito aprendizado!**
