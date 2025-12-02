using FluentAssertions;
using Moq;
using PropostaService.Application.Common;
using PropostaService.Application.DTOs;
using PropostaService.Application.Ports;
using PropostaService.Application.UseCases;
using PropostaService.Domain.Entities;

namespace PropostaService.Tests.UseCases;

public class AlterarStatusPropostaUseCaseTests
{
    private readonly Mock<IPropostaRepository> _repositoryMock = new();

    [Fact]
    public async Task Deve_retornar_notfound_quando_proposta_nao_existir()
    {
        _repositoryMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Proposta?)null);

        var useCase = new AlterarStatusPropostaUseCase(_repositoryMock.Object);

        var result = await useCase.ExecuteAsync(Guid.NewGuid(), new UpdateStatusRequest(PropostaStatus.Aprovada), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.Status.Should().Be(ResultStatus.NotFound);
    }

    [Fact]
    public async Task Deve_alterar_status_quando_proposta_existir()
    {
        var proposta = new Proposta(Guid.NewGuid(), "12345678900", 1200m);
        _repositoryMock.Setup(r => r.GetByIdAsync(proposta.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(proposta);
        _repositoryMock.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var useCase = new AlterarStatusPropostaUseCase(_repositoryMock.Object);

        var result = await useCase.ExecuteAsync(proposta.Id, new UpdateStatusRequest(PropostaStatus.Aprovada), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Status.Should().Be(PropostaStatus.Aprovada);
        _repositoryMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
