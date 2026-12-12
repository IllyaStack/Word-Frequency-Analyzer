
# Word Frequency Analyzer

A C# console application that analyses text files, calculates
word frequencies and exports the results.

The project was developed as an individual programming
assignment at IT STEP Computer Academy, with a focus on
object-oriented programming, collections, LINQ and file handling.

## Features

- Reading text from external files
- Basic text tokenization
- Case-insensitive word frequency counting
- Total word count calculation
- Alphabetical sorting in ascending order
- Alphabetical sorting in descending order
- Sorting by word frequency
- Console output
- Exporting analysis results to a text file
- Handling missing input files

## Architecture

The application is organized into several components:

| Component | Responsibility |
| :--- | :--- |
| `IWord` | Interface defining word data access |
| `WordFrequence` | Individual word and frequency representation |
| `DictionaryFrequence` | Text processing, frequency counting and file export |
| `ProcessDictionary` | Sorting and processing word collections |
| `DelimiterChars` | Definition of supported text delimiters |
| `Program` | Application entry point |

## Technologies and concepts

- C#
- .NET 6
- LINQ
- Object-oriented programming
- Interfaces
- Generic collections
- Dictionaries
- Delegates and lambda expressions
- Indexers
- Operator overloading
- Enumerations
- File I/O

## Getting started

### Requirements

- .NET 6 SDK or a compatible environment
- Visual Studio or Visual Studio Code (optional)

### Running the application

Open a terminal in the directory containing the `.csproj` file.

Ensure that an `input.txt` file is present in the working
directory.

    dotnet build
    dotnet run

The application reads the text, displays word frequencies
and creates an `output.txt` file containing the results.

## Example

### Input

    Hello world. Hello C#.

### Word frequencies

    hello: 2
    world: 1
    c#: 1

### Exported results

    Global count of word`s: 4
        hello: 2
        world: 1
        c#: 1

The application also displays sorted word collections
in the console.

## Project status

Original academic project.

The implementation demonstrates basic text analysis and
several C# language features. The tokenizer currently supports
a limited set of delimiters and is not designed for advanced
linguistic analysis.

## Planned improvements

- Support additional punctuation and Unicode whitespace
- Accept input files through command-line arguments
- Improve handling of large text files
- Separate application logic into individual source files
- Add CSV and JSON export
- Add frequency statistics
- Introduce unit tests
- Update the target .NET version

## Author

Illia Sobotovych

[GitHub](https://github.com/IllyaStack)
