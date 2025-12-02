using FluentAssertions;
using Moq;
using ContratacaoService.Application.Common;
using ContratacaoService.Application.DTOs;
using ContratacaoService.Application.Ports;
using ContratacaoService.Application.UseCases;
using ContratacaoService.Domain.Entities;

namespace ContratacaoService.Tests.UseCases;

public class ContratarPropostaUseCaseTests
{
    private readonly Mock<IContratacaoRepository> _repositoryMock = new();
    private readonly Mock<IPropostaGateway> _gatewayMock = new();

    [Fact]
    public async Task Deve_criar_contratacao_quando_proposta_aprovada()
    {
        var propostaId = Guid.NewGuid();
        _repositoryMock.Setup(r => r.GetByPropostaIdAsync(propostaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Contratacao?)null);
        _gatewayMock.Setup(g => g.ObterStatusAsync(propostaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<PropostaStatusResponse>.Ok(new PropostaStatusResponse(propostaId, "Aprovada")));
        _repositoryMock.Setup(r => r.AddAsync(It.IsAny<Contratacao>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _repositoryMock.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var useCase = new ContratarPropostaUseCase(_repositoryMock.Object, _gatewayMock.Object);

        var result = await useCase.ExecuteAsync(new CreateContratacaoRequest(propostaId), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value!.PropostaId.Should().Be(propostaId);
        _repositoryMock.Verify(r => r.AddAsync(It.IsAny<Contratacao>(), It.IsAny<CancellationToken>()), Times.Once);
        _repositoryMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Deve_retornar_erro_quando_proposta_nao_aprovada()
    {
        var propostaId = Guid.NewGuid();
        _repositoryMock.Setup(r => r.GetByPropostaIdAsync(propostaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Contratacao?)null);
        _gatewayMock.Setup(g => g.ObterStatusAsync(propostaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<PropostaStatusResponse>.Ok(new PropostaStatusResponse(propostaId, "Rejeitada")));

        var useCase = new ContratarPropostaUseCase(_repositoryMock.Object, _gatewayMock.Object);

        var result = await useCase.ExecuteAsync(new CreateContratacaoRequest(propostaId), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.Status.Should().Be(ResultStatus.Invalid);
        _repositoryMock.Verify(r => r.AddAsync(It.IsAny<Contratacao>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Deve_ser_idempotente_para_mesma_proposta()
    {
        var propostaId = Guid.NewGuid();
        var existente = new Contratacao(propostaId);
        _repositoryMock.Setup(r => r.GetByPropostaIdAsync(propostaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existente);

        var useCase = new ContratarPropostaUseCase(_repositoryMock.Object, _gatewayMock.Object);

        var result = await useCase.ExecuteAsync(new CreateContratacaoRequest(propostaId), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Id.Should().Be(existente.Id);
        _gatewayMock.Verify(g => g.ObterStatusAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
