using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Alura.Adopet.Console.Comandos;
using Alura.Adopet.Console.Util;

namespace Alura.Adopet.Testes
{
    public class GeraDocumentacaoTest
    {
        [Fact]
        public void QuandoExistemComandosDeveRetornarDicionarioNaoVazio()
        {
            // Arrange
            Assembly AssemblyComOTipoDocComando = Assembly.GetAssembly(typeof(DocComando))!;

            // Act
            Dictionary<string, DocComando> dicionario = DocumentacaoDoSistema.ToDictionary(AssemblyComOTipoDocComando);

            // Assert
            Assert.NotNull(dicionario);
            Assert.NotEmpty(dicionario);
            Assert.Equal(4, dicionario.Count); // testa a quantidade de tipos do dicionário
        }
    }
}
