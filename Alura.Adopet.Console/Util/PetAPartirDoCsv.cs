using Alura.Adopet.Console.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alura.Adopet.Console.Util
{
    public static class PetAPartirDoCsv
    {
        // o primeiro argumento do método estático precisa ser marcado com a palavra reservada this
        public static Pet ConverteDoTexto(this string? linha)
        {
            //if (linha is null) throw new ArgumentNullException("Texto não pode ser nulo");
            // separa linha usando ponto e vírgula
            string[]? propriedades = linha?.Split(';') ?? throw new ArgumentNullException("Texto não pode ser nulo!");

            if (string.IsNullOrEmpty(linha)) throw new ArgumentNullException("Texto não pode ser vazio!");

            if (propriedades.Length != 3) throw new ArgumentNullException("Texto inválido!");

            bool sucesso = Guid.TryParse(propriedades[0], out Guid petId); // converte um texto para um objeto do tipo Guid
            if (!sucesso) throw new ArgumentException("Guid inválido!");

            sucesso = int.TryParse(propriedades[2], out int tipoPet);
            if (!sucesso) throw new ArgumentException("Tipo de Pet inválido!");

            if (tipoPet != 0 && tipoPet != 1) throw new ArgumentException("Tipo de Pet inválido!");

            // cria objeto Pet a partir da separação
            return new Pet(petId, propriedades[1], tipoPet == 0 ? TipoPet.Gato : TipoPet.Cachorro);
        }
    }
}
