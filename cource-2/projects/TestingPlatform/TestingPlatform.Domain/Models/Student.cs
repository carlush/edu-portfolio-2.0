namespace TestingPlatform.Domain.Models;

/// <summary>
/// Студент
/// </summary>
public class Student
{
    /// <summary>
    /// Идентификатор
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Номер телефона
    /// </summary>
    public string Phone { get; set; }

    /// <summary>
    /// Ссылка на профиль в ВК
    /// </summary>
    public string VkProfileLink { get; set; }

    //TODO: практика, добавлено поле для хранения пути до картинки
    /// <summary>
    /// Путь до картинки
    /// </summary>
    public string? AvatarPath { get; set; }

    /// <summary>
    /// 1:1 к пользователю (обязателен для студента)
    /// </summary>
    public int UserId { get; set; }
    public User User { get; set; }

    /// <summary>
    /// Группы, в которых находится ученик
    /// </summary>
    public List<Group> Groups { get; set; }

    /// <summary>
    /// Какие были назначены тесты конкретному студенты
    /// </summary>
    public List<Test> Tests { get; set; }

    /// <summary>
    /// Попытки студента в прохождении тестов
    /// </summary>
    public List<Attempt> Attempts { get; set; }

    /// <summary>
    /// Итоговые баллы за тест
    /// </summary>
    public List<TestResult> TestResults { get; set; }
}

