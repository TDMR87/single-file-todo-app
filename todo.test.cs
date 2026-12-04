#:sdk Microsoft.NET.Sdk.Web
#:property StaticWebAssetsEnabled=false
#:package TUnit@*
#:ref todo.cs

using System.Net;
namespace Todo.Tests;

internal sealed class TodoTests
{
  [Test]
  public async Task TestTodos()
  {
    // Arrange
    var builder = WebApplication.CreateBuilder();
    var app = builder.Build().AddTodoApp();
    
    app.Urls.Add("http://127.0.0.1:0");
    app.StartAsync();

    // Act
    var url = new Uri(app.Urls.Single() + "/");
    using var client = new HttpClient{ BaseAddress = url };
    using var response = await client.GetAsync("/");

    // Assert
    await Assert
      .That(response.StatusCode)
      .IsEqualTo(HttpStatusCode.OK);
      
    await app.StopAsync();
    await app.DisposeAsync();
  }
}