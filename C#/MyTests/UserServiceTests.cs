using MyApp;
using Moq;
using Xunit;

namespace MyTests;

public class UserServiceTests
{
    private readonly Mock<IUserRepository> _repoMock = new();
    private readonly UserService _service;

    public UserServiceTests()
    {
        // xUnit llama al constructor antes de cada test
        _service = new UserService(_repoMock.Object);
    }

    [Fact]
    public async Task RegisterAsync_NewEmail_SavesUserAndReturnsIt()
    {
        // Arrange — el repositorio devuelve null (email no existe)
        _repoMock
            .Setup(r => r.FindByEmailAsync("nuevo@ejemplo.com"))
            .ReturnsAsync((User?)null);

        _repoMock
            .Setup(r => r.SaveAsync(It.IsAny<User>()))
            .Returns(Task.CompletedTask);

        // Act
        var user = await _service.RegisterAsync("Ana", "nuevo@ejemplo.com", "Secret123");

        // Assert
        Assert.Equal("nuevo@ejemplo.com", user.Email);
        Assert.Equal("user", user.Role);

        // Verificar que SaveAsync fue llamado exactamente una vez
        _repoMock.Verify(r => r.SaveAsync(It.IsAny<User>()), Times.Once);
    }

    [Fact]
    public async Task RegisterAsync_DuplicateEmail_ThrowsInvalidOperationException()
    {
        // Arrange — simular que el email ya existe
        _repoMock
            .Setup(r => r.FindByEmailAsync("existente@ejemplo.com"))
            .ReturnsAsync(new User(1, "Otro", "existente@ejemplo.com", "user"));

        // Act + Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.RegisterAsync("Nuevo", "existente@ejemplo.com", "pass")
        );

        // Verificar que SaveAsync NUNCA fue llamado
        _repoMock.Verify(r => r.SaveAsync(It.IsAny<User>()), Times.Never);
    }
}