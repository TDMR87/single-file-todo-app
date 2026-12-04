#:sdk Microsoft.NET.Sdk.Web

using Microsoft.AspNetCore.Mvc;

var app = WebApplication.Create(args);

app.AddTodoApp();

app.Run();

public static class TodoApp
{
  extension(WebApplication app)
  {
    public WebApplication AddTodoApp()
    {
      app.MapGet("/", () => Results.Content(
        """
          <input id="todo-input" type="text" name="todo">
          <button
            hx-post="/todo" 
            hx-include="#todo-input"
            hx-target="#todos" 
            hx-swap="beforeend"
            hx-on:htmx:after:request="document.getElementById('todo-input').value = ''">
            Add
          </button>
          <ul id="todos"></ul>
          <script src="https://cdn.jsdelivr.net/npm/htmx.org@4.0.2/dist/htmx.min.js"></script>
        """, "text/html"
      ));
      
      app.MapPost("/todo", ([FromForm] string todo)
        => Results.Text($"<li>{todo}</li>", "text/html"));

      return app;
    }
  }
}