# NitroCSharpTest-Hernani

## Building the solution
```shell
dotnet build
```

## Running the main project (Console Application)
```shell
cd NitroCSharpTest-Hernani/ 
dotnet run <some-file-containing-json-rectangles>
```

## Considerations and choices made

### Extra libraries
- `System.Linq.Async` - Used because most of the program is running async and streaming results from the provided file
- `Newtonsoft.Json` - I could have used `System.Text.Json` and it probably would have even been more performant nowadays,
but because I'm streaming json from the input file or string, I wanted to use the library I was more familiar with.
I had previously used Newtonsoft's JsonTextReader and was familiar with its tokens and objects.
I was not very familiar with `System.Text.Json`'s `Utf8JsonReader`.
- `NUnit` - For unit testing I was also more familiar with `NUnit`, so I used it.

### `RectangleReader`
Streaming from the file/string avoids OutOfMemory errors when loading whole files into memory or blocking the 
application when calling combination calculations for big numbers of rectangles.

It also complicates logic a bit because I can't really catch exceptions or do some other things in the engine 
when trying to yield results.

I used some wrapper methods and moved logic around a bit to make it work and I'm mostly happy with it, but it certainly 
is a bit ugly.

### `CombinationEngine`
My CombinationEngine is using a recursive backtracking algorithm to find all possible combinations for a list of items.

For this test it means the output will not be in the same order as what was found in provided pdf.

I investigated iterative alternatives and even some bit masking algorithms, but they were more unfamiliar to me.

### `IntersectionEngine`
Originally I was not going to bother with creating my own `Rectangle` structure and was going to use
`System.Drawing.Rectangle` and its Intersection method, but because we are looking for intersections resulting from higher
than two Rectangles, creating my own structure and Intersection method that would use multiple rectangles Max/Min seemed
more efficient.

### Async in general and `IAsyncEnumerable`
I'm happy with how it turned out and I think this program is pretty resilient because of it.

It also looks pretty good when intersection results are streaming into the console.

I had to bring the whole rectangle list into memory (at `Program.cs`) to show  complete rectangle Input the same way as 
shown in the provided pdf, and if I knew it didn't matter I would probably have brought rectangle Input inline with
intersection printing.

All of the "Library" code is still using `IAsynEnumerable`, so this can be easily changed.