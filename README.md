# az204-DIO-Bootcamp-valida-cpf

## 📋 Descrição do Projeto

Projeto desenvolvido para o Bootcamp da DIO, utilizando Azure Functions para criar uma aplicação de validação de CPF.
Este projeto tem como objetivo principal desenvolver um microsserviço eficiente, escalável e econômico para validação de CPFs, utilizando a arquitetura serverless. A aplicação foi construída com base em princípios modernos de computação em nuvem, garantindo alta disponibilidade, baixo custo operacional (utilizando o Plano de Consumo) e facilidade de manutenção.

## 🚀 Tecnologias e Ferramentas Utilizadas

    C# / .NET SDK (Versão 8)
    Azure Functions (Gatilho HTTP / HttpTrigger)
    Azure CLI e Azure Function Core Tools
    Visual Studio Code (com a extensão do Azure Functions)
    Extensão Codex (OpenAI) no VS Code para suporte na geração de código

## ⚙️ Pré-requisitos

Para rodar este projeto localmente, certifique-se de ter as seguintes ferramentas instaladas na sua máquina:

    Visual Studio Code (ou Visual Studio 2022).
    .NET SDK versão 8.
    Azure CLI.
    Azure Function Core Tools.

## 🛠️ Passos de Criação do Projeto (Histórico)

A construção inicial deste repositório seguiu as seguintes etapas:

    Utilizando a extensão Azure Functions no VS Code, foi criada uma nova função chamada validacpfv1 utilizando os parâmetros C# e .NET 8.
    No terminal do VS Code, o projeto foi inicializado e a função criada com os seguintes comandos:
    No assistente de criação, foi selecionado o template HTTP trigger e a função foi nomeada como validaCPFv1.
    O código C# para a validação do CPF (validaCPFv1.cs) foi gerado com o auxílio da extensão Codex (OpenAI), a partir de um prompt específico para a lógica de validação.

## 💻 Como executar o projeto localmente

    Clone este repositório para a sua máquina.
    Abra o terminal na pasta do projeto e inicie a Azure Function com o comando:
    O terminal exibirá a URL local da API (ex: http://localhost:7071/api/validaCPFv1).

## 🧪 Como testar

A função espera receber o CPF no corpo (body) da requisição via método POST.
Usando uma ferramenta como o Postman, faça uma requisição POST para a URL local da sua function enviando um JSON com o parâmetro CPF:
Exemplo de Corpo da Requisição (JSON):

{
"CPF": "000.000.000-00"
}

Possíveis Retornos:

    Falha/Falta de Parâmetro: Retornará um Bad Request com a mensagem "Por favor, informe pro CPF" se o CPF não for enviado.
    CPF Inválido: Retornará "CPF inválido".
    CPF Válido: Retornará uma mensagem de sucesso como "CPF válido e não consta restrição...".

## ☁️ Publicação (Deploy no Azure)

O projeto pode ser publicado diretamente no Azure através do VS Code ou utilizando o comando via Azure CLI:

func azure functionapp publish <NomeDaSuaFunctionApp> ou utilizando a opção dispónível no workspace da extensão do azure function

🎞️ Screen shots do processo (da construção ao Deploy)

[1. clonando repositório](./screenshots/clonando%20repositorio.png)

[2. ciando a app function na azure](./screenshots/criando%20a%20app%20function%20na%20azure.png)

[3. função criada](./screenshots/função%20criada.png)

[4. usando codex para gerar código de validação de cpf metodo post](./screenshots/usando%20codex%20para%20gera%20código.png)

[5. testando localhost no postman](./screenshots/testando%20localhost%20no%20postman.png)

[6. deploy do app na azure](./screenshots/deploy%20da%20app%20na%20azure.png)

[7. obtendo a url com chave do host](./screenshots/utrl%20com%20chave%20do%20host.png)

[8. testando url(host) com chave do host](./screenshots/testando%20url%20azure%20no%20postman.png)
