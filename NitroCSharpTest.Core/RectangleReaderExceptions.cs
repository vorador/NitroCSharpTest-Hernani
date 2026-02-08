namespace NitroCSharpTest.Core;

public class RectangleIoException(string message, Exception inner) : Exception(message, inner);
public class RectangleParseException(string message, Exception inner) : Exception(message, inner);