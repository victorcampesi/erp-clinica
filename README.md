# ERP Clínica

Este projeto é um ERP para clínicas de saúde, com foco na gestão dos processos essenciais do atendimento clínico: cadastro de pacientes e profissionais, agendamento de consultas, registro de evolução em prontuário e faturamento básico. A proposta é construir um sistema que reflita, de forma simplificada, o funcionamento real de uma clínica, desde a chegada do paciente na recepção até o registro do atendimento pelo profissional de saúde, servindo como base prática para explorar tanto arquitetura de software backend quanto particularidades do domínio de informática em saúde, como sigilo de dados sensíveis e estruturação de prontuário eletrônico.

## Contribuintes

- **Victor:** https://github.com/victorcampesi
- **Lucas:** https://github.com/Lucas-Fsi

## Stack técnica

- **Linguagens:** C#
- **Frameworks:** ASP.NET Core Web API e Entity Framework Core
- **Banco de dados:** PostgreSQL
- **Containerização:** Docker
- **Outros:** FluentValidation, ASP.NET Core Identity + JWT e xUnit

## Organização do projeto

```
erp-clinica/
  docs/                          // documentação de processo (visão, requisitos, modelagem, ADRs)
  src/
    ErpClinica.Domain/           // entidades, regras de negócio puras
    ErpClinica.Application/      // casos de uso (CQRS via MediatR), validações
    ErpClinica.Infrastructure/   // EF Core, acesso a dados, Identity
    ErpClinica.Api/              // Web API, autenticação JWT, endpoints
  tests/
    ErpClinica.Tests/            // testes automatizados (xUnit)
  ErpClinica.sln
```

## Pré-requisitos:
- [.NET SDK](https://dotnet.microsoft.com/) instalado
- Docker Desktop
- Postgres

## Processo e desenvolvimento

O desenvolvimento segue uma sequência de fases, priorizando entendimento e planejamento antes da implementação:
1. Entendimento de domínio: Mapeamento dos processos reais de uma clínica (atores, fluxos de atendimento, restrições regulatórias como LGPD) para embasar decisões técnicas posteriores.
2. Requisitos: Levantamento dos casos de uso principais e das regras de negócio que o sistema precisa respeitar, com definição clara do escopo do MVP.
3. Modelagem: Definição das entidades de domínio, seus relacionamentos e regras, seguida da tradução para o modelo de dados relacional (PostgreSQL).
4. Arquitetura: Estruturação do backend em camadas (Domain, Application, Infrastructure, API), definição de padrões (CQRS, autenticação, validação) e decisões técnicas registradas como ADRs.
5. Implementação incremental: Construção do sistema em pequenos incrementos testáveis, começando pelo núcleo do domínio e avançando para persistência, endpoints da API e, por fim, integração com o front-end.
