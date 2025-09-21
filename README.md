# Validador de CPF/CNPJ

Um projeto simples em **C#** que permite validar **CPFs** e **CNPJs**. Pode ser utilizado como **aplicação de console** ou como uma **mini-API**. O projeto também exibe as regras de validação para cada tipo de documento.

---

## Funcionalidades

- Validação de **CPF**.
- Validação de **CNPJ**.
- Exibição das regras de validação de cada documento.
- Modo **Console** ou **API** (opcional).

---

## Regras de Validação

### CPF
- Deve conter 11 dígitos numéricos.
- Não pode ter todos os dígitos iguais (ex.: 111.111.111-11 é inválido).
- O último dígito é um dígito verificador, calculado a partir dos 9 primeiros números.
- Exemplo de formato válido: `123.456.789-09`.

### CNPJ
- Deve conter 14 dígitos numéricos.
- Não pode ter todos os dígitos iguais (ex.: 00.000.000/0000-00 é inválido).
- Os dois últimos dígitos são dígitos verificadores, calculados a partir dos 12 primeiros números.
- Exemplo de formato válido: `12.345.678/0001-95`.

---

## Como Usar

### Console
1. Clone o repositório:
```bash
git clone https://github.com/seu-usuario/validador-cpf-cnpj.git
```
2. Abra o projeto no **Visual Studio** ou **VS Code**.
3. Compile e execute o projeto:
```bash
dotnet run
```
4. Insira o CPF ou CNPJ que deseja validar.
5. Veja o resultado e as regras de validação aplicadas.

**Exemplo em C#:**
```csharp
Console.WriteLine("Digite o CPF ou CNPJ:");
string documento = Console.ReadLine();

bool valido = Validador.Validar(documento);
Console.WriteLine(valido ? "Documento válido!" : "Documento inválido!");
```

### Mini-API (Opcional)
- Exemplo de endpoint usando ASP.NET Core:
```
GET /validar?documento=12345678909
```
- Retorno esperado:
```json
{
  "documento": "12345678909",
  "tipo": "CPF",
  "valido": true,
  "mensagem": "CPF válido"
}
```

---

## Tecnologias Utilizadas
- C#  
- .NET 7 (ou superior)  
- Console Application / ASP.NET Core (para API)

---

## Contribuição
Contribuições são bem-vindas! Abra um **Pull Request** ou crie uma **Issue** para sugerir melhorias.

---

## Licença
MIT License © [Seu Nome]

