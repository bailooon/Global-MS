# 📘 Projeto Global_MS

## 🏗️ Estrutura do Projeto

```
GS2/
├── Controllers/
│   └── PromptController.cs
├── Domain/
│   └── Prompt.cs
├── Repository/
│   ├── IPromptRepository.cs
│   └── PromptRepository.cs
├── Service/
│   ├── ICacheService.cs
│   └── CacheService.cs
└── Program.cs
```

---

## 📦 Modelagem do Domínio (Branch: `Modelagem-do-Domínio`)

Nesta etapa foi criada a **classe de domínio principal** e configurada a **conexão com o banco de dados** utilizando o **Dapper**.

### 🧱 Classe `Prompt`

```csharp
namespace GS2.Domain
{
    public class Prompt
    {
        public int Id { get; set; }
        public string NomeUsuario { get; set; }
        public string DescPrompt { get; set; }
        public DateTime DataPrompt { get; set; }
    }
}
```

💾 Banco de Dados

A estrutura da tabela foi criada no schema fiap, conforme o modelo abaixo:

```
CREATE TABLE fiap.Prompt (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    NomeUsuario VARCHAR(255) NOT NULL,
    DescPrompt VARCHAR(255) NOT NULL,
    DataPrompt DATETIME DEFAULT NOW()
);
```


A conexão com o banco é realizada através do MySqlConnector, configurada no arquivo Program.cs.
A classe PromptRepository é responsável por executar as operações de acesso a dados com o Dapper.

# ⚙️ Implementação do Core (Branch: Implementação-do-Core-e-validações)
## 🗂️ Repositório

Foram implementadas:

IPromptRepository: interface que define as operações CRUD (GET, POST, PUT, DELETE);

PromptRepository: classe que implementa essas operações e interage diretamente com o banco de dados.

## 🌐 Controller

A classe PromptController gerencia os endpoints da API, permitindo:

Cadastrar novos prompts;

Buscar e atualizar registros (funcionalidades futuras).

## 🧠 Camada de Serviço

Foi criada a abstração ICacheService e sua implementação CacheService, responsável por manter um cache em memória, melhorando a performance das requisições.

## ✅ Validações

As operações são encapsuladas com blocos try/catch, garantindo o tratamento de exceções e a integridade do sistema.

## 🚀 Tecnologias Utilizadas

.NET 6+

Dapper

MySqlConnector

C#

API RESTful

In-memory Cache

# 👩‍💻 Autores

Matheus Bailon

Kaique Aleixo
