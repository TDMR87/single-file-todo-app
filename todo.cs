#:sdk Microsoft.NET.Sdk.Web
using Microsoft.AspNetCore.Mvc;

var app = WebApplication.Create(args);

app.MapPost("/todo", ([FromForm] string todo) 
  => Results.Text($"<li>{todo}</li>", "text/html"));

app.MapGet("/", () => Results.Content(
"""
  <form 
    hx-post="/todo" 
    hx-target="#items" 
    hx-swap="beforeend"
    hx-on::after-request="this.reset()">
    <input name="todo">
    <button>Add</button>
  </form>

  <ul id="items"></ul>
  <script src="https://unpkg.com/htmx.org@2.0.7"></script>
""", "text/html"));

app.Run();