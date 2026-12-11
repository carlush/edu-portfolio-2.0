namespace practice.Requests.Attempt;

/// <summary>
/// Модель начала попытки
/// </summary>
public class CreateAttemptRequest
{
    /// <summary>
    /// Идентификатор теста
    /// </summary>
    public int TestId { get; set; }

    // удалили поле StudentId
}

