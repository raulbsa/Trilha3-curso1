using Alura.Adopet.Console.Modelos;
using Alura.Adopet.Console.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alura.Adopet.Testes
{
    public class PetAPartirDoCsvTest
    {
        [Fact]
        public void QuandoStringForValidaDeveRetornarUmPet()
        {
            // Arrange
            string linha = "456b24f4-19e2-4423-845d-4a80e8854a41;Lima Limão;1";
            
            // Act
            Pet pet = linha.ConverteDoTexto();
            // Assert
            Assert.NotNull(pet);
        }

        [Fact]
        public void QuandoStringNulaDeveLancarArgumentNullExcepcion()
        {
            // arrange
            string? linha = null;

            // act + assert
            Assert.Throws<ArgumentNullException>(() => linha.ConverteDoTexto());
        }

        [Fact]
        public void QuandoStringVaziaDeveLancarArgumentNullExcepcion()
        {
            // arrange 
            string? linha = string.Empty;

            // act + assert
            Assert.Throws<ArgumentNullException>(() => linha.ConverteDoTexto());
        }

        [Fact]
        public void QuandoCamposInsuficienteDeveLancarArgumentExcepcion()
        {
            // arrange 
            string? linha = "456b24f4-19e2-4423-845d-4a80e8854a41;Lima Limão";

            // act + assert
            Assert.Throws<ArgumentNullException>(() => linha.ConverteDoTexto());
        }

        [Fact]
        public void QuandoGuidInvalidoDeveLancarArgumentExcepcion()
        {
            // arrange
            string? linha = "adkajhd;Lima Limão;1";

            // act + assert
            Assert.Throws<ArgumentException>(() => linha.ConverteDoTexto());
        }

        [Fact]
        public void QuandoTipoInvalidoDeveLancarArgumentExcepcion()
        {
            // arrange
            string? linha = "456b24f4-19e2-4423-845d-4a80e8854a41;Lima Limão;2";

            // act + assert
            Assert.Throws<ArgumentException>(() => linha.ConverteDoTexto());
        }
    }
}
