#  Weather Dashboard - .NET

Sistema Web desenvolvido em .NET (C#) que exibe dados climatológicos históricos das capitais brasileiras, utilizando a API pública OpenWeather.

O sistema é composto por:
- **Backend** em ASP.NET Core Web API
- **Frontend** em Blazor Server
- **Banco de dados em memória** para persistência das consultas
- **Dashboard interativo** com gráficos e estatísticas diárias

---

##  Funcionalidades

- Seleção de capitais brasileiras
- Consulta de dados climáticos em tempo real
- Atualização automática dos dados a cada **15 minutos**
- Persistência de **todas as consultas** no banco em memória
- Dashboard com:
  - Temperatura média, máxima e mínima do dia
  - Umidade média
  - Gráfico de temperatura por cidade
  - Gráfico de umidade por cidade
  - Histórico combinado das leituras
  - Dashboard funciona apenas quando possui 2 ou mais dados
- Interface responsiva (desktop, tablet e mobile)

---

##  Arquitetura do Sistema

### Arquitetura lógica e física

- **Frontend (Blazor Server)**  
  Interface do usuário e visualização dos dados

- **Backend (ASP.NET Core Web API)**  
  Responsável pelas regras de negócio, consumo da API externa e persistência

- **Banco em Memória (InMemory Database)**  
  Armazena o histórico de consultas

- **API Externa**  
  OpenWeather API

 O diagrama da arquitetura está disponível no repositório como imagem.

---

##  Tecnologias Utilizadas

- .NET 7 / 8
- ASP.NET Core Web API
- Blazor Server
- Entity Framework Core (InMemory)
- OpenWeather API
- Radzen Charts
- MudBlazor
- HTML5 e CSS

---

##  Como rodar o projeto localmente

### Pré-requisitos

- .NET SDK 7 ou superior
- Visual Studio 2022 ou VS Code
- Conta gratuita no OpenWeather

---

##  Arquitetura da Aplicação

[Diagrama da Arquitetura](docs/architecture-diagram.png)

/BackWeatherMap → Backend (.NET Web API)
/FrontWeatherMap → Frontend (Blazor Server)
/docs → Documentação e diagramas

## Atualização automática dos dados

- O backend executa uma coleta automática a cada **15 minutos**
- Todas as capitais configuradas são consultadas nesse intervalo
- Cada consulta é persistida no banco em memória
- O frontend pode atualizar os dados automaticamente ou via ação do usuário


