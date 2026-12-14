namespace Core;

public sealed class DomainException : Exception
{
    public DomainException(string message) // конструктор, який приймає повідомлення про помилку
        : base(message)
    {
    }

    public DomainException(string message, Exception inner) // конструктор, який зберігає початковий виняток через параметр inner
        : base(message, inner)
    {
    }
}