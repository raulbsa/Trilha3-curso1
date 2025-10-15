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
        public static Pet ConverteDoTexto(this string linha)
        {
            // separa linha usando ponto e vírgula
            string[]? propriedades = linha.Split(';');
            // cria objeto Pet a partir da separação
            return new Pet(Guid.Parse(propriedades[0]),
            propriedades[1],
            int.Parse(propriedades[2]) == 1 ? TipoPet.Gato : TipoPet.Cachorro
            );
        }
    }
}
