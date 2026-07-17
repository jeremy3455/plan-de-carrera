using System;
using System.Collections.Generic;
using System.Text;

namespace ExamSystem.Domain.Exceptions;

public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }

    public DomainException(string message, Exception inner)
        : base(message, inner) { }
}