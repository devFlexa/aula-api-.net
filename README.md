# API com .NET e Cliente HTML

Exemplo didático sobre controllers .net com cliente html. O código acompanha o nível indicado e mantém o conceito central visível para facilitar a leitura e a experimentação.

> **Categoria:** Material didático · intermediário  
> **Público:** Turma com fundamentos

## Objetivos de aprendizagem

- Compreender controllers .net com cliente html a partir dos arquivos deste exemplo.
- Identificar como as tecnologias listadas participam do fluxo.
- Alterar uma parte pequena e observar o resultado, mantendo o escopo da atividade.

## Sobre o projeto

Controllers .NET com cliente HTML. O repositório é voltado ao estudo guiado e à prática; não pressupõe uma arquitetura além do que o conceito pede.

## Tecnologias

- C#
- HTML
- .NET 8
- ASP.NET Core
- JavaScript

## Pré-requisitos

SDK do .NET 8

## Estrutura

```text
aula-api-.net/
├── Controllers/
├── Models/
├── Program.cs
├── Properties/
├── README.md
├── WeatherForecast.cs
├── appsettings.Development.json
├── appsettings.json
├── aula-api-27.csproj
├── aula-api-27.http
├── aula-api-27.sln
├── index.html
```

A árvore resume os principais itens da raiz; consulte as pastas para ver os arquivos internos.

## Como executar

Na raiz do repositório, execute o projeto desejado:

```bash
dotnet run --project "aula-api-27.csproj"
```

O cliente web está em `index.html`; abra esse arquivo em um navegador se a aula pedir o uso da interface.

Se houver mais de um arquivo .csproj, cada comando inicia um projeto independente.

## Como funciona

A finalidade deste projeto é **Controllers .NET com cliente HTML**. A sequência concreta depende dos arquivos e da implementação presentes; comece pelo ponto de entrada indicado em “Como executar” e acompanhe as chamadas e recursos usados por ele.

## Verificação

Não foi identificado um projeto de testes dedicado; os exemplos e exercícios devem ser conferidos conforme o objetivo da aula.

## Desafios de aprendizagem

- Faça uma pequena evolução relacionada ao objetivo da aula.
- Verifique entradas e resultados com casos diferentes.
- Registre o que mudou e como você validou.

As propostas não incluem soluções para preservar o exercício.

## Limitações e configuração

- As instruções refletem os arquivos disponíveis nesta revisão; confirme versões de ferramentas instaladas localmente.
- Configure chaves, senhas, banco de dados e serviços externos fora do código-fonte. Não publique credenciais.
- Em projetos didáticos, preserve o enunciado e a sequência de aprendizagem ao propor alterações.

---

Documentação em português do Brasil.
