# A single-file todo app in .NET C#

A server-rendered, interactive web app with backend and frontend in a single C# file.

This project (if you can call it that) simply explores the capabilities and developer-experience of [C# file-based apps](https://learn.microsoft.com/en-us/dotnet/core/sdk/file-based-apps). It is not advised to run it in production, unless you have unusually forgiving users.

## Run locally

Start the app:
> dotnet run todo.cs

Navigate to `http://localhost:5000`

## Run tests
You can run the file-based app tests with
> dotnet run todo.test.cs

## Build a native executable
> dotnet publish todo.cs

# Don't have .NET?
No worries. We have [AOT compiled](https://learn.microsoft.com/en-us/dotnet/core/deploying/native-aot/?tabs=windows%2Cnet8) native executables in stock. Grab one for yourself from the [releases page](https://github.com/TDMR87/single-file-todo-app/releases) before they run out.