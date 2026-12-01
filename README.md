# Clínica Veterinária

Trabalho prático da disciplina Desenvolvimento em C# e .NET Core (Sistemas de Informação, UNIPAM).

## Identificação

- **Integrante:** Gabriel Marra Meireles
- **Domínio:** Clínica Veterinária

O sistema cadastra os tutores e os animais atendidos pela clínica. Um tutor pode ter vários animais (1:N).

| Entidade | Propriedades |
|----------|--------------|
| Tutor    | Id, Nome, Telefone, DataNascimento |
| Animal   | Id, Nome, Especie, Peso, TutorId |

## Regras de negócio

1. O tutor precisa ter pelo menos 18 anos.
2. Não é possível excluir um tutor que tenha animais cadastrados.
3. O peso do animal deve ser maior que zero e no máximo 2000 kg.
4. O animal precisa estar ligado a um tutor que existe.

As regras ficam na camada Service e lançam `RegraDeNegocioException`, tratada pelos controllers.

## Estrutura

- `ClinicaVeterinaria.Domain`: entidades, interfaces dos repositórios e exceção de negócio.
- `ClinicaVeterinaria.Data`: contexto do Entity Framework, repositórios e migrations.
- `ClinicaVeterinaria.Service`: regras de negócio e validações.
- `ClinicaVeterinaria.Web`: telas MVC e API REST.

## Como executar

É necessário ter o .NET 10 SDK e o PostgreSQL rodando na máquina.

A conexão está em `ClinicaVeterinaria.Web/appsettings.json`:

```
Host=localhost;Database=trabalho_dotnet;Username=postgres;Password=postgres
```

Na pasta raiz do projeto:

1. Restaurar os pacotes e a ferramenta do Entity Framework:

```bash
dotnet restore
dotnet tool restore
```

2. Criar o banco e as tabelas:

```bash
dotnet ef database update --project ClinicaVeterinaria.Data --startup-project ClinicaVeterinaria.Web
```

3. Iniciar a aplicação:

```bash
dotnet run --project ClinicaVeterinaria.Web
```

4. Acessar http://localhost:5080

## API REST

| Método | Rota                | Descrição        | Respostas     |
|--------|---------------------|------------------|---------------|
| GET    | `/api/animais`      | Lista os animais | 200           |
| GET    | `/api/animais/{id}` | Busca por id     | 200, 404      |
| POST   | `/api/animais`      | Cadastra         | 201, 400      |
| PUT    | `/api/animais/{id}` | Atualiza         | 200, 400, 404 |
| DELETE | `/api/animais/{id}` | Exclui           | 200, 404      |

Antes de testar o POST, cadastre um tutor em http://localhost:5080/Tutores e use o id dele em `tutorId` (o primeiro tutor recebe o id 1).

Exemplo de POST em `/api/animais`:

```json
{
  "nome": "Rex",
  "especie": "Cachorro",
  "peso": 12.5,
  "tutorId": 1
}
```

Exemplo de PUT em `/api/animais/1`:

```json
{
  "nome": "Rex",
  "especie": "Cachorro",
  "peso": 14.2,
  "tutorId": 1
}
```

Os mesmos exemplos estão no arquivo `requisicoes.http`.
