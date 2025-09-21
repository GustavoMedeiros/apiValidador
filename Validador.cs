using System.Text.RegularExpressions;
using System.Linq;

public static class Validador
{
    private static string ApenasDigitos(string s) => Regex.Replace(s ?? "", @"\D", "");
    private static bool TodosDigitosIguais(string s) => !string.IsNullOrEmpty(s) && s.All(c => c == s[0]);

    public static bool ValidarCPF(string cpfRaw)
    {
        string cpf = ApenasDigitos(cpfRaw);
        if (cpf.Length != 11) return false;
        if (TodosDigitosIguais(cpf)) return false;
        int[] nums = cpf.Select(c => c - '0').ToArray();

        int soma1 = 0;
        for (int i = 0, peso = 10; i < 9; i++, peso--)
            soma1 += nums[i] * peso;
        int resto1 = soma1 % 11;
        int dv1 = (resto1 < 2) ? 0 : 11 - resto1;
        if (dv1 != nums[9]) return false;

        int soma2 = 0;
        for (int i = 0, peso = 11; i < 10; i++, peso--)
            soma2 += nums[i] * peso;
        int resto2 = soma2 % 11;
        int dv2 = (resto2 < 2) ? 0 : 11 - resto2;
        if (dv2 != nums[10]) return false;

        return true;
    }

    public static bool ValidarCNPJ(string cnpjRaw)
    {
        string cnpj = ApenasDigitos(cnpjRaw);
        if (cnpj.Length != 14) return false;
        if (TodosDigitosIguais(cnpj)) return false;
        int[] nums = cnpj.Select(c => c - '0').ToArray();

        int[] pesos1 = {5,4,3,2,9,8,7,6,5,4,3,2};
        int soma1 = 0;
        for (int i = 0; i < 12; i++)
            soma1 += nums[i] * pesos1[i];
        int resto1 = soma1 % 11;
        int dv1 = (resto1 < 2) ? 0 : 11 - resto1;
        if (dv1 != nums[12]) return false;

        int[] pesos2 = {6,5,4,3,2,9,8,7,6,5,4,3,2};
        int soma2 = 0;
        for (int i = 0; i < 13; i++)
            soma2 += nums[i] * pesos2[i];
        int resto2 = soma2 % 11;
        int dv2 = (resto2 < 2) ? 0 : 11 - resto2;
        if (dv2 != nums[13]) return false;

        return true;
    }
}