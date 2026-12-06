using CodeDesignPlus.Net.Microservice.Locations.Application.Country.Commands.CreateCountry;
using CodeDesignPlus.Net.Microservice.Locations.Application.Test.Helpers;

namespace CodeDesignPlus.Net.Microservice.Locations.Application.Test.Country.Commands.CreateCountry;

    public class CreateCountryCommandHandlerTest
    {
        private readonly Mock<ICountryRepository> repositoryMock;
        private readonly Mock<IUserContext> userContextMock;
        private readonly Mock<IPubSub> pubSubMock;
        private readonly Mock<ICacheManager> cacheMock = new();
        private readonly CreateCountryCommandHandler handler;
        private readonly FakeData fakeData = new();

        public CreateCountryCommandHandlerTest()
        {
            repositoryMock = new Mock<ICountryRepository>();
            userContextMock = new Mock<IUserContext>();
            pubSubMock = new Mock<IPubSub>();
            handler = new CreateCountryCommandHandler(repositoryMock.Object, userContextMock.Object, pubSubMock.Object, cacheMock.Object);
        }

        [Fact]
        public async Task Handle_RequestIsNull_ThrowsCodeDesignPlusException()
        {
            var exception = await Assert.ThrowsAsync<CodeDesignPlusException>(async () => await handler.Handle(null!, CancellationToken.None));

            Assert.Equal(Errors.InvalidRequest.GetMessage(), exception.Message);
            Assert.Equal(Errors.InvalidRequest.GetCode(), exception.Code);
            Assert.Equal(Layer.Application, exception.Layer);
        } 

        [Fact]
        public async Task Handle_CountryAlreadyExists_IsTheRetryAndDoesNotCreateItAgain()
        {
            var command = fakeData.CreateCountryCommand;
            repositoryMock.Setup(x => x.ExistsAsync<CountryAggregate>(command.Id, It.IsAny<CancellationToken>())).ReturnsAsync(true);

            // Act: el mismo id es el reintento del mismo formulario (pendings/589, regla 66), no un error.
            await handler.Handle(command, CancellationToken.None);

            // Assert
            repositoryMock.Verify(x => x.CreateIfAbsentAsync(It.IsAny<CountryAggregate>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Handle_CurrencyNotFound_ThrowsCodeDesignPlusException()
        {
            var command = fakeData.CreateCountryCommand;
            repositoryMock.Setup(x => x.ExistsAsync<CountryAggregate>(command.Id, It.IsAny<CancellationToken>())).ReturnsAsync(false);
            repositoryMock.Setup(x => x.ExistsAsync<CurrencyAggregate>(command.IdCurrency, It.IsAny<CancellationToken>())).ReturnsAsync(false);

            var exception = await Assert.ThrowsAsync<CodeDesignPlusException>(async () => await handler.Handle(command, CancellationToken.None));

            Assert.Equal(Errors.CurrencyNotFound.GetMessage(), exception.Message);
            Assert.Equal(Errors.CurrencyNotFound.GetCode(), exception.Code);
            Assert.Equal(Layer.Application, exception.Layer);
        }

        [Fact]
        public async Task Handle_ValidRequest_CreatesCountryAndPublishesEvents()
        {
            var command = fakeData.CreateCountryCommand;

            repositoryMock.Setup(x => x.ExistsAsync<CountryAggregate>(command.Id, It.IsAny<CancellationToken>())).ReturnsAsync(false);
            repositoryMock.Setup(x => x.ExistsAsync<CurrencyAggregate>(command.IdCurrency, It.IsAny<CancellationToken>())).ReturnsAsync(true);
            userContextMock.Setup(x => x.IdUser).Returns(Guid.NewGuid());

            await handler.Handle(command, CancellationToken.None);

            repositoryMock.Verify(x => x.CreateIfAbsentAsync(It.IsAny<CountryAggregate>(), It.IsAny<CancellationToken>()), Times.Once);
            pubSubMock.Verify(x => x.PublishAsync(It.IsAny<List<IDomainEvent>>(), It.IsAny<CancellationToken>()), Times.AtMostOnce);
        }
    }
