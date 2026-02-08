using Newtonsoft.Json;

namespace NitroCSharpTest.Core;

public class RectangleReader
{
    /// <summary>
    /// Streams Rectangles in from a json file up to rectangleLimit
    /// </summary>
    /// <param name="filePath">The path for the json file</param>
    /// <param name="rectangleLimit">Limits how many rectangles we read from the file</param>
    /// <returns>Rectangle representations</returns>
    /// <exception cref="RectangleIoException">Thrown when there's a problem reading from the provided file/stream</exception>
    /// <exception cref="RectangleParseException">Thrown when there's a problem parsing json rectangles from the stream</exception>
    public async IAsyncEnumerable<Rectangle> GetFromFileAsync(string filePath, int rectangleLimit)
    {
        FileStream stream;

        try
        {
            stream = File.OpenRead(filePath);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Security.SecurityException)
        {
            throw new RectangleIoException($"Could not open file at '{filePath}'.", ex);
        }

        await using (stream)
        using (var streamReader = new StreamReader(stream))
        {
            await foreach (Rectangle rect in GetFromReaderAsync(streamReader, rectangleLimit))
                yield return rect;
        }
    }

    /// <summary>
    /// Streams Rectangles in from a json string up to rectangleLimit
    /// </summary>
    /// <param name="jsonText">The string containing the json rectangles</param>
    /// <param name="rectangleLimit">Limits how many rectangles we read from the string</param>
    /// <returns>Rectangle representations</returns>
    /// <exception cref="RectangleIoException">Thrown when there's a problem reading from the provided stream</exception>
    /// <exception cref="RectangleParseException">Thrown when there's a problem parsing json rectangles from the stream</exception>
    public async IAsyncEnumerable<Rectangle> GetFromStringAsync(string jsonText, int rectangleLimit)
    {
        using var stream = new StringReader(jsonText);
        await foreach (Rectangle rect in GetFromReaderAsync(stream, rectangleLimit))
        {
            yield return rect;
        }
    }
    
    private static async IAsyncEnumerable<Rectangle> GetFromReaderAsync(TextReader textReader, int rectangleLimit)
    {
        await using var reader = new JsonTextReader(textReader) { CloseInput = false };
        var serializer = new JsonSerializer();

        while (await SafeReadAsync(reader))
            if (reader.TokenType == JsonToken.PropertyName && (string)reader.Value == "rects")
                break;
        
        await SafeReadAsync(reader); 

        var rectangleCount = 0;

        while (rectangleCount < rectangleLimit && await SafeReadAsync(reader))
        {
            if (reader.TokenType == JsonToken.EndArray)
                yield break;

            if (reader.TokenType != JsonToken.StartObject)
                continue;

            Rectangle rect;
            
            try
            {
                rect = serializer.Deserialize<Rectangle>(reader);
            }
            catch (JsonException)
            {
                yield break;
            }
            catch (IOException ex)
            {
                throw new RectangleIoException("Error reading stream during deserialization.", ex);
            }

            if (rect == null) 
                continue;
            
            rect.Id = ++rectangleCount;
            yield return rect;
        }
    }
    
    /// <summary>
    /// Wraps JsonTextReader.ReadAsync so we can throw exceptions in a yielding context
    /// </summary>
    /// <param name="reader">The JsonTextReader we're reading from</param>
    /// <returns>Whether something was read or not</returns>
    /// <exception cref="RectangleIoException">Thrown when there's a problem reading from the provided stream</exception>
    /// <exception cref="RectangleParseException">Thrown when there's a problem parsing json rectangles from the stream</exception>
    private static async Task<bool> SafeReadAsync(JsonTextReader reader)
    {
        try
        {
            return await reader.ReadAsync();
        }
        catch (JsonException ex)
        {
            throw new RectangleParseException("Error parsing JSON structure.", ex);
        }
        catch (IOException ex)
        {
            throw new RectangleIoException("Error reading from stream.", ex);
        }
    }
}