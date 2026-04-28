using System.Collections.Generic;

namespace mf_backend.Models
{
    public class RelatorioVeiculoViewModel
    {
        public Veiculo Veiculo { get; set; }
        public List<Consumo> Consumos { get; set; } = new List<Consumo>();
        public decimal Total { get; set; }
    }
}
