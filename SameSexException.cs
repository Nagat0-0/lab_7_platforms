using System;

public class SameSexException : Exception
{
    public SameSexException() : base("Зустрілися дві людини однакової статі!") { }
    
    public SameSexException(string message) : base(message) { }
}