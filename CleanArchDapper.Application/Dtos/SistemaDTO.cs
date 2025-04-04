using CleanArchDapper.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchDapper.Application.Dtos
{
    public class SistemaDTO : Product
    {

        public int IdSistema { get; set; }
        public string NomeSistema { get; set; }
        public string CodigoSistema { get; set; }
        public string PlataformaSistema { get; set; }
        public int IdCobranca { get; set; }

    }
}
