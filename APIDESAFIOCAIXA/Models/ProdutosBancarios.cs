namespace APIDESAFIOCAIXA.Models
{
    public class ProdutosBancarios
    {
        public int Id { get; set; }
        public string? Nome { get; set; }
        public double TaxaJurosAnual {  get; set; }
        public int PrazoMaximoMeses { get; set; }
    }
}
