using Alura.Adopet.Console.Servicos;

namespace Alura.Adopet.Testes
{
    // Nesta aula criamos um teste no xUnit para testar a função de listagem da API do Alura.Adopet 
    public class HttpClientPetTest
    {
        [Fact] // Fact => atributo
        public async Task ListaPetsDeveRetornarUmaListaNaoVazia() // o void foi substítuido por async Task por utilizar método assíncrono em Act
        {
            //AAA (Arrange, Act, Assert) - padrão de escrita de testes
            // Arrange
            var clientePet = new HttpClientPet();

            // Act
            var lista = await clientePet.ListPetsAsync();  // lista de pets 

            // Assert (testa para verificar o resultado obtido)
            Assert.NotNull(lista); // verifica se não é nulo 
            Assert.NotEmpty(lista); // verifica se não está vazio
        }

        // teste para verificar se a API está fora do ar
        [Fact]
        public async Task QuandoAPIForaDeveRetornarUmaExcecao()
        {
            // Arrange
            // Os testes precisam ser independentes de fatores externos
            // a uri deve ser passada no construtor
            var clientePet = new HttpClientPet(uri: "http://localhost:1111"); // string que define um caminho que não está no ar/não existe

            // Act e Assert juntos
            await Assert.ThrowsAnyAsync<Exception>(()=>clientePet.ListPetsAsync());
        }
    }
}