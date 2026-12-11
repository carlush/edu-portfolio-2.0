using System.ComponentModel.DataAnnotations;

namespace practice.Requests.Answer;

//TODO: практика, реализована модель создания ответа
public class CreateAnswerRequest
{
    /// <summary>
    /// Текст ответа
    /// </summary>
    [Required]
    public string Text { get; set; }

    /// <summary>
    /// Флаг правильного ответа
    /// </summary>
    [Required]
    public bool IsCorrect { get; set; }

    /// <summary>
    /// Идентификатор вопроса
    /// </summary>
    [Required]
    public int QuestionId { get; set; }
}

