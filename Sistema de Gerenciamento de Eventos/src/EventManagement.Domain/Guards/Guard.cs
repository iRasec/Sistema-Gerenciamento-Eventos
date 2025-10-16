namespace EventManagement.Domain.Guards;

/// <summary>
/// Classe responsável por validações defensivas de parâmetros.
/// Implementa Guard Clauses para prevenir estados inválidos.
/// </summary>
public static class Guard
{
    /// <summary>
    /// Valida se um valor não é nulo.
    /// </summary>
    /// <param name="value">O valor a ser validado.</param>
    /// <param name="paramName">Nome do parâmetro para mensagem de erro.</param>
    /// <exception cref="ArgumentNullException">Lançada quando o valor é nulo.</exception>
    public static void AgainstNull(object? value, string paramName)
    {
        if (value is null)
            throw new ArgumentNullException(paramName, $"{paramName} cannot be null.");
    }

    /// <summary>
    /// Valida se uma string não é nula ou vazia.
    /// </summary>
    /// <param name="value">A string a ser validada.</param>
    /// <param name="paramName">Nome do parâmetro para mensagem de erro.</param>
    /// <exception cref="ArgumentException">Lançada quando a string é nula, vazia ou contém apenas espaços.</exception>
    public static void AgainstNullOrEmpty(string? value, string paramName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException($"{paramName} cannot be null, empty, or whitespace.", paramName);
    }

    /// <summary>
    /// Valida se um valor inteiro é maior que zero.
    /// </summary>
    /// <param name="value">O valor a ser validado.</param>
    /// <param name="paramName">Nome do parâmetro para mensagem de erro.</param>
    /// <exception cref="ArgumentOutOfRangeException">Lançada quando o valor é menor ou igual a zero.</exception>
    public static void AgainstNegativeOrZero(int value, string paramName)
    {
        if (value <= 0)
            throw new ArgumentOutOfRangeException(paramName, 
                $"{paramName} must be greater than zero.");
    }

    /// <summary>
    /// Valida se uma data não está no passado.
    /// </summary>
    /// <param name="date">A data a ser validada.</param>
    /// <param name="paramName">Nome do parâmetro para mensagem de erro.</param>
    /// <exception cref="ArgumentException">Lançada quando a data está no passado.</exception>
    public static void AgainstPastDate(DateTime date, string paramName)
    {
        if (date < DateTime.Now)
            throw new ArgumentException(
                $"{paramName} cannot be in the past.", paramName);
    }

    /// <summary>
    /// Valida se um email é válido (contém '@').
    /// </summary>
    /// <param name="email">O email a ser validado.</param>
    /// <returns>True se o email é válido, false caso contrário.</returns>
    public static bool IsValidEmail(string? email)
    {
        return !string.IsNullOrWhiteSpace(email) && email.Contains('@');
    }

    /// <summary>
    /// Tenta converter uma string nullable em uma string não-vazia.
    /// Retorna true se a string contém texto válido (não nulo, não vazio, não apenas espaços).
    /// </summary>
    /// <param name="input">A string de entrada (pode ser null).</param>
    /// <param name="result">A string resultante (vazia se input for inválido).</param>
    /// <returns>True se a string é válida, false caso contrário.</returns>
    public static bool TryParseNonEmpty(string? input, out string result)
    {
        if (!string.IsNullOrWhiteSpace(input))
        {
            result = input;
            return true;
        }

        result = string.Empty;
        return false;
    }
}
